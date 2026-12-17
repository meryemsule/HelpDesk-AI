# Güvenlik ve gizlilik

- API anahtarlarını, JWT imzalama anahtarını, SMTP parolasını ve kişisel bağlantı dizelerini Git dışında tut. Geliştirme için .NET User Secrets, sunucu için kuruluşunun gizli bilgi yöneticisini kullan.
- Angular paketine giren değerleri tarayıcı kullanıcıları görebilir. Anahtarları yalnızca backend üzerinde tanımla.
- Yerel demoda gerçek kişisel veri kullanma. Sohbetler SQL Server'da, JWT ise tarayıcının localStorage alanında saklanır. Paylaşılan cihazda oturumu kapat.
- AI ve Qdrant isteğe bağlıdır. İndekslemeden önce içeriklerin dış hizmetlere gönderilmesine izin verildiğini kontrol et. Pasif kayıtlar arama sonuçlarından çıkarılır ancak eski vektörler otomatik silinmez.
- Bu proje geliştirme örneğidir. Canlıya almadan önce HTTPS, desteklenen çalışma zamanı sürümleri, erişim sınırları, veri saklama süreleri ve bağımlılık güvenliğini gözden geçir.
- Commit öncesinde git add ile hazırladığın dosyaları gözden geçir ve node tests/check-secrets.mjs çalıştır. Bu kontrol bazı yaygın anahtar biçimlerini ve dolu gizli ayarları yakalar. Manuel inceleme de gerekir.

## Güvenlik bildirimi

Bir anahtar açığa çıktıysa önce ilgili sağlayıcıda iptal edip yenisini oluştur. Gerçek anahtarları, kişisel bilgileri veya ham günlükleri herkese açık issue ve pull request içeriklerine ekleme. GitHub üzerinde özel güvenlik bildirimi açıksa Security sekmesini kullan.
