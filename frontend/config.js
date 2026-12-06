// إعدادات الفرونت
// لو الفرونت متستضاف على Vercel: بيكلم الـ API المنشور تلقائياً.
// محليًا: بيفضل يستخدم نفس السيرفر (dotnet run) أو localhost:5240.
const isLocalHost = ["localhost", "127.0.0.1", ""].includes(window.location.hostname);

window.APP_CONFIG = {
  apiBase: isLocalHost ? "" : "https://code-profile.runasp.net",
};
