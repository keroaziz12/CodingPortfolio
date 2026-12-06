# Coding Portfolio — Frontend

فرونت بـ HTML / CSS / JavaScript فقط، بدون أي framework أو build tools.
الفرونت متقدّم من **نفس سيرفر الـ API** (مجلد `frontend`)، فمفيش CORS ولا إعدادات إضافية.

## التشغيل محلياً

```bash
cd D:\CodingPortfolio
dotnet run
```

بعدها افتح: `http://localhost:5240`

السيرفر بيقدّم `frontend/index.html` + `app.js` + `styles.css` + `config.js`، والـ API على نفس الأصل (`/api/...`).

### تشغيل الفرونت لوحده (اختياري)

لو حابب تشغله على سيرفر static منفصل:

```bash
cd D:\CodingPortfolio\frontend
python -m http.server 5500
```

في الحالة دي لازم تظبط `apiBase` في `config.js`:

```js
window.APP_CONFIG = { apiBase: "http://localhost:5240" };
```

## مكان التوكن
- بيتحفظ في `localStorage` تحت الاسم: `codingPortfolioToken`.
- F12 → Application → Local Storage.
- كل طلب بيتبعت بالهيدر: `Authorization: Bearer <token>`.

## إعدادات الـ API
الملف `config.js` هو الوحيد اللي بيتغيّر:
- `apiBase: ""` → نفس سيرفر الـ API (الوضع الافتراضي).
- `apiBase: "https://api.example.com"` → لو الفرونت مستضاف منفصل.

## النشر على Vercel
1. استورد الريبو في Vercel وحدد **Root Directory = `frontend`**.
2. Framework Preset: **Other** و Build Command فاضية.
3. حط رابط الـ API في `config.js`:
   ```js
   window.APP_CONFIG = { apiBase: "https://your-api.runasp.net" };
   ```
4. Deploy.
