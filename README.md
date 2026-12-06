# Coding Portfolio & Task Tracker API

Backend Web API لتتبع مشاريع المطورين ومهامهم اليومية، مبني بـ ASP.NET Core Web API + Entity Framework Core + SQL Server + JWT.

## المتطلبات
- .NET 10 SDK
- SQL Server
- أداة `dotnet-ef`:
  ```bash
  dotnet tool install --global dotnet-ef
  ```

## الإعداد والتشغيل

1. **ضبط مفتاح JWT** (سري، مش بيتحفظ في Git):
   ```bash
   dotnet user-secrets set "Jwt:Key" "<random-key-at-least-32-chars>"
   ```

2. **ضبط قاعدة البيانات**: عدّل `ConnectionStrings:DefaultConnection` في `appsettings.json`
   أو الأفضل حطها في User Secrets:
   ```bash
   dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=CodingPortfolioDb;Trusted_Connection=True;TrustServerCertificate=True"
   ```

3. **تطبيق الـ Migrations**:
   ```bash
   dotnet ef database update
   ```

4. **تشغيل المشروع**:
   ```bash
   dotnet run
   ```

5. افتح Swagger: `http://localhost:5240/swagger`

## المصادقة
1. سجّل عبر `POST /api/developers/register`.
2. سجّل الدخول عبر `POST /api/developers/login` وخذ الـ `token`.
3. في Swagger اضغط **Authorize** والصق التوكن (بدون كلمة Bearer).
4. في الطلبات العادية أضف الهيدر:
   ```
   Authorization: Bearer <token>
   ```

## نقاط النهاية (Endpoints)

| Method | Endpoint | Auth | الوصف |
|---|---|---|---|
| POST | `/api/developers/register` | لا | تسجيل مطور جديد |
| POST | `/api/developers/login` | لا | تسجيل الدخول وإرجاع JWT |
| GET | `/api/developers/profile` | نعم | بيانات الملف الشخصي |
| PUT | `/api/developers/profile` | نعم | تحديث الاسم/Bio/GitHub |
| GET | `/api/projects` | نعم | كل مشاريع المطور |
| GET | `/api/projects/{id}` | نعم | تفاصيل مشروع |
| POST | `/api/projects` | نعم | إضافة مشروع |
| PUT | `/api/projects/{id}` | نعم | تحديث مشروع |
| DELETE | `/api/projects/{id}` | نعم | حذف مشروع (ومهامه) |
| GET | `/api/projects/{projectId}/tasks` | نعم | مهام المشروع |
| POST | `/api/projects/{projectId}/tasks` | نعم | إضافة مهمة |
| PUT | `/api/tasks/{id}` | نعم | تعديل مهمة |
| PUT | `/api/tasks/{id}/toggle` | نعم | تبديل حالة الإنجاز |
| DELETE | `/api/tasks/{id}` | نعم | حذف مهمة |
| GET | `/api/portfolio/summary` | نعم | إحصائيات المشاريع والمهام |

> كل البيانات معزولة حسب المطور صاحب التوكن.

## هيكل المشروع
```
Controllers/   طبقة HTTP
Services/      منطق العمل
DTOs/          عقود الطلبات والاستجابات
Models/        كيانات قاعدة البيانات
Data/          DbContext
Migrations/    ترحيلات EF Core
frontend/      الفرونت (HTML/CSS/JS) — بيتقدّم من نفس السيرفر
Dockerfile     صورة النشر
render.yaml    إعداد نشر تلقائي على Render (خطة مجانية)
```

## النشر على سيرفر مجاني (Render)

الريبو جاهز للنشر بـ Blueprint:

1. ادخل [render.com](https://render.com) وسجّل بحساب GitHub.
2. **New → Blueprint** واختار ريبو `keroaziz12/CodingPortfolio`.
3. Render هيقرأ `render.yaml` وينشئ الخدمة. اضغط **Apply**.
4. بعد أول build هتاخد رابط زي `https://coding-portfolio.onrender.com`.

إعدادات النشر موجودة في `render.yaml`:
- `Database__Provider=Sqlite` + `Data Source=/tmp/codingportfolio.db`
  (الخطة المجانية مفيش فيها SQL Server، فالتطبيق بيستخدم SQLite ويتعمل schema تلقائياً بـ `EnsureCreated`).
- `Jwt__Key` بيتولّد تلقائياً على السيرفر، والباقي Issuer/Audience/Expires.

### ملاحظات الخطة المجانية
- الخدمة بتنام بعد ~15 دقيقة بدون استخدام، وأول طلب بعدها بياخد وقت للصحوة.
- ملف SQLite في `/tmp` **مؤقت**: أي Redeploy أو Restart بيمسح البيانات. لو محتاج بيانات ثابتة استخدم قاعدة مُدارة (Neon Postgres مثلاً) أو خطة مدفوعة.

### تشغيل بصورة Docker محلياً
```bash
docker build -t coding-portfolio .
docker run -p 8080:8080 \
  -e Database__Provider=Sqlite \
  -e ConnectionStrings__DefaultConnection="Data Source=/data/app.db" \
  -e Jwt__Key="<random-key-at-least-32-chars>" \
  coding-portfolio
```
ثم افتح `http://localhost:8080`.
