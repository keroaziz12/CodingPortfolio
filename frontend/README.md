# Coding Portfolio — Frontend (منفصل)

فرونت مستقل تماماً بـ HTML / CSS / JavaScript، بدون أي framework أو build tools.

## التشغيل

لازم الباك إند يكون شغال أولاً:
```bash
cd D:\CodingPortfolio
dotnet run
```

بعدها شغّل الفرونت من مجلد `D:\CodingPortfolioFrontend` بواحدة من الطرق:

**VS Code Live Server**
- كليك يمين على `index.html` → Open with Live Server.

**أو عبر Terminal**
```bash
npx serve .
```
أو
```bash
python -m http.server 5500
```

## مكان التوكن
- بيتحفظ في `localStorage` تحت الاسم: `codingPortfolioToken`.
- تلاقيه في المتصفح: F12 → Application → Local Storage.
- بعد الدخول بيتضاف تلقائياً لكل طلب في الهيدر:
  ```
  Authorization: Bearer <token>
  ```

## ملاحظة
- رابط الـ API موجود في أول `app.js`:
  ```js
  const API_BASE = "http://localhost:5240";
  ```
- غيّره فقط عند نشر الباك إند على سيرفر.
