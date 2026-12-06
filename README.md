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
frontend/      الفرونت (HTML/CSS/JS) — بيتقدّم من نفس السيرفر أيضاً
Dockerfile     صورة Docker اختيارية
appsettings.Production.json  إعدادات النشر (SQLite + بدون أسرار)
```

## النشر المجاني: API على MonsterASP.NET + الفرونت على Vercel

### أ) الـ API — MonsterASP.NET (مجاني وبدون كارت)

1. سجّل من [monsterasp.net](https://www.monsterasp.net) واختار خطة **Free**.
2. من الـ Control Panel: **Websites → Create Website** واختار subdomain مجاني
   (مثلاً `yourname.runasp.net`) مع runtime **.NET 10**.
3. من صفحة الموقع → **GitHub Deploy**:
   - Repository: `https://github.com/keroaziz12/CodingPortfolio`
   - Branch: `master`
   - Build type: **.NET**
   - Project: `CodingPortfolio.csproj`
4. **Pull latest** ثم **Build & Publish**.

مش محتاج تضبط أي أسرار:
- في Production التطبيق بيقرأ `appsettings.Production.json` (SQLite في `App_Data`).
- أول تشغيل بينشئ قاعدة البيانات ومفتاح JWT تلقائياً في `App_Data`.
- الـ deploy مش بيلمس `App_Data`، فالبيانات بتفضل موجودة.

اختبر الـ API: `https://yourname.runasp.net/swagger`

### ب) الفرونت — Vercel (مجاني)

1. سجّل في [vercel.com](https://vercel.com) بحساب GitHub.
2. **Add New → Project** واستورد ريبو `CodingPortfolio`.
3. الإعدادات:
   - **Root Directory:** `frontend`
   - **Framework Preset:** Other
   - **Build Command:** سيبها فاضية
   - **Output Directory:** `.`
4. عدّل `frontend/config.js` وحط رابط الـ API:
   ```js
   window.APP_CONFIG = { apiBase: "https://yourname.runasp.net" };
   ```
5. **Deploy** → هيطلع رابط زي `https://coding-portfolio.vercel.app`.

> أي push جديد على `master` بيعمل Redeploy تلقائي على Vercel.

### ملاحظات
- CORS مفتوح حالياً (`AllowAnyOrigin`) عشان أي دومين Vercel يشتغل. لو حبيت تأمّنه، حدّده على دومين الفرونت.
- خطة Monster المجانية: موقع واحد، 256MB RAM، 5GB مساحة، بدون دومين مخصص (subdomain مجاني فقط).
- لو حبيت تشغّل الباك إند في Docker محلياً:
  ```bash
  docker build -t coding-portfolio .
  docker run -p 8080:8080 \
    -e Database__Provider=Sqlite \
    -e ConnectionStrings__DefaultConnection="Data Source=/data/app.db" \
    coding-portfolio
  ```
