using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json.Serialization;
using CodingPortfolio.Data;
using CodingPortfolio.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.FileProviders;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;

namespace CodingPortfolio
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // منصات الاستضافة المجانية بتحدد البورت في متغير PORT.
            var port = Environment.GetEnvironmentVariable("PORT");
            if (!string.IsNullOrWhiteSpace(port))
            {
                builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
            }

            // محلياً: SQL Server. عند النشر المجاني: SQLite (بدون سيرفر قاعدة بيانات).
            var databaseProvider =
                builder.Configuration["Database:Provider"] ?? "SqlServer";

            if (databaseProvider.Equals("Sqlite", StringComparison.OrdinalIgnoreCase))
            {
                // لو المسار نسبي (زي App_Data/codingportfolio.db) نثبّته على مجلد الموقع.
                var rawConnectionString =
                    builder.Configuration.GetConnectionString("DefaultConnection")
                    ?? "Data Source=App_Data/codingportfolio.db";

                var sqliteBuilder = new SqliteConnectionStringBuilder(rawConnectionString);

                if (!Path.IsPathRooted(sqliteBuilder.DataSource))
                {
                    sqliteBuilder.DataSource = Path.Combine(
                        builder.Environment.ContentRootPath,
                        sqliteBuilder.DataSource);
                }

                var sqliteDirectory = Path.GetDirectoryName(sqliteBuilder.DataSource);
                if (!string.IsNullOrWhiteSpace(sqliteDirectory))
                {
                    Directory.CreateDirectory(sqliteDirectory);
                }

                var sqliteConnectionString = sqliteBuilder.ToString();

                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlite(sqliteConnectionString));
            }
            else
            {
                builder.Services.AddDbContext<ApplicationDbContext>(options =>
                    options.UseSqlServer(
                        builder.Configuration.GetConnectionString("DefaultConnection")));
            }

            builder.Services.Configure<JwtSettings>(
                builder.Configuration.GetSection(JwtSettings.SectionName));

            builder.Services.AddScoped<ITaskService, TaskService>();
            builder.Services.AddScoped<ISummaryService, SummaryService>();
            builder.Services.AddScoped<ITokenService, TokenService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IProjectService, ProjectService>();

            var jwtSettings = builder.Configuration
                .GetSection(JwtSettings.SectionName)
                .Get<JwtSettings>()
                ?? throw new InvalidOperationException("Missing \"jwt\" section in configuration.");

            // على الاستضافة المجانية مفيش user-secrets: لو المفتاح مش متظبط
            // بنولّد مفتاح قوي وبنحفظه في App_Data عشان يفضل ثابت بعد الـ Restart.
            if (string.IsNullOrWhiteSpace(jwtSettings.Key))
            {
                jwtSettings.Key = LoadOrCreateJwtKey(builder.Environment.ContentRootPath);
                builder.Configuration[$"{JwtSettings.SectionName}:Key"] = jwtSettings.Key;
            }

            if (Encoding.UTF8.GetByteCount(jwtSettings.Key) < 32)
            {
                throw new InvalidOperationException(
                    "Jwt:Key must be at least 32 characters (256 bits) for HmacSha256.");
            }

            builder.Services
                .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
                .AddJwtBearer(options =>
                {
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuer = true,
                        ValidateAudience = true,
                        ValidateLifetime = true,
                        ValidateIssuerSigningKey = true,
                        ValidIssuer = jwtSettings.Issuer,
                        ValidAudience = jwtSettings.Audience,
                        IssuerSigningKey = new SymmetricSecurityKey(
                            Encoding.UTF8.GetBytes(jwtSettings.Key))
                    };

                    options.Events = new JwtBearerEvents
                    {
                        OnTokenValidated = async context =>
                        {
                            var db = context.HttpContext.RequestServices
                                .GetRequiredService<ApplicationDbContext>();

                            var idValue = context.Principal?
                                .FindFirstValue(ClaimTypes.NameIdentifier);

                            if (!int.TryParse(idValue, out var developerId) ||
                                !await db.Developers.AnyAsync(d => d.DeveloperId == developerId))
                            {
                                context.Fail("This account no longer exists.");
                            }
                        }
                    };
                });

            builder.Services.AddAuthorization();

            builder.Services.AddControllers()
                .AddJsonOptions(options =>
                    options.JsonSerializerOptions.Converters
                        .Add(new JsonStringEnumConverter()));

            builder.Services.AddProblemDetails();

            // يسمح لواجهة React / تطبيق الموبايل بالاتصال بالـ API.
            builder.Services.AddCors(options =>
                options.AddPolicy("Frontend", policy =>
                    policy.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod()));

            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Coding Portfolio & Task Tracker API",
                    Version = "v1",
                    Description = "Backend API لإدارة مشاريع المطورين ومهامهم."
                });

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "اكتب التوكن هنا مباشرة (بدون كلمة Bearer)."
                });

                options.AddSecurityRequirement(document =>
                    new OpenApiSecurityRequirement
                    {
                        [new OpenApiSecuritySchemeReference("Bearer", document)] =
                            new List<string>()
                    });
            });

            var app = builder.Build();

            // قاعدة SQLite في النشر المجاني بتتعمل تلقائياً من غير Migrations.
            using (var scope = app.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                if (db.Database.IsSqlite())
                {
                    db.Database.EnsureCreated();
                }
            }

            app.UseExceptionHandler();
            app.UseStatusCodePages();

            // تقديم الفرونت من نفس السيرفر (مجلد frontend).
            var frontendPath = Path.Combine(app.Environment.ContentRootPath, "frontend");
            if (Directory.Exists(frontendPath))
            {
                app.UseDefaultFiles(new DefaultFilesOptions
                {
                    FileProvider = new PhysicalFileProvider(frontendPath)
                });
                app.UseStaticFiles(new StaticFileOptions
                {
                    FileProvider = new PhysicalFileProvider(frontendPath)
                });
            }

            app.UseSwagger();
            app.UseSwaggerUI(options =>
            {
                options.SwaggerEndpoint("/swagger/v1/swagger.json", "Coding Portfolio API v1");
                options.RoutePrefix = "swagger";
            });

            // ملاحظة: مفيش UseHttpsRedirection هنا. الاستضافة (IIS / Proxy)
            // هي اللي بتفرض HTTPS، وتفعيله جوه التطبيق ممكن يعمل Redirect loop.

            app.UseCors("Frontend");
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            app.Run();
        }

        private static string LoadOrCreateJwtKey(string contentRootPath)
        {
            var dataDirectory = Path.Combine(contentRootPath, "App_Data");
            Directory.CreateDirectory(dataDirectory);

            var keyPath = Path.Combine(dataDirectory, "jwt.key");

            if (File.Exists(keyPath))
            {
                var existingKey = File.ReadAllText(keyPath).Trim();
                if (Encoding.UTF8.GetByteCount(existingKey) >= 32)
                {
                    return existingKey;
                }
            }

            var generatedKey = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
            File.WriteAllText(keyPath, generatedKey);
            return generatedKey;
        }
    }
}
