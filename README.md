# HelpDesk AI

Angular ve ASP.NET Core ile geliştirilmiş Türkçe destek asistanı. Kullanıcılar kategori seçerek soru sorabilir, önceki konuşmalarına dönebilir ve sohbetlerini silebilir. Yöneticiler kullanıcı hesaplarını yönetebilir, API isteklerini inceleyebilir ve sık sorulan soruları (SSS) Qdrant'a indeksleyebilir.

**API anahtarı olmadan deneyebilirsin.** Yerel modda uygulama, soruyu seçilen kategorideki SSS kayıtlarıyla karşılaştırır. AI bağlantısı kurulduğunda model, yanıt hazırlarken aynı kategorinin kayıtlarını ve konuşmanın son 10 mesajını kullanır.

## Sohbet kaynakları ve öneriler

- GET /api/chat/suggestions/{category} oturum açan kullanıcıya seçili kategoriden en fazla üç etkin soru döndürür. Boş kategoride öneriler gizlenir.
- Yerel modda SQL Server Türkçe büyük/küçük harf eşleştirmesi yapar. Model açıkken vektör araması sonuç vermezse tam eşleşme öncelikli en çok sekiz etkin kayıt kullanılır. Bu seçim bir benzerlik puanı değildir.
- İlgili SSS kayıtları yanıt hazırlanırken seçilen bağlamı gösterir. Modelin her bir kaydı kullandığını garanti etmez. Başlıklar ve varsa puanlar gönderim anındaki hâliyle saklanır.
- Yerel demoda başlangıçta eski ChatMessages tablosuna eksikse ReplyJson alanı eklenir ve eksik örnek sorular tamamlanır. Önceki sohbetlere geriye dönük kaynak eklenmez. Özel SQL kurulumunda yedek aldıktan sonra AppDbContext için AddReplyMetadata geçişini uygula. EnsureCreated ile oluşturulmuş eski demo veritabanında EF migration çalıştırma.

## Yönetim paneli

Aşağıdaki kurulumdan sonra proje klasöründe yönetici demosunu başlatmak için PowerShell'de `.\Baslat.cmd admin` çalıştır. İlk açılışta `admin@example.test` hesabı için en az 12 karakterli bir parola seç. Parolayı iki kez gir ve her girişten sonra Enter tuşuna bas. Konsolu açık tut. [Giriş sayfası](http://localhost:5092/login) sunucu hazır olduğunda otomatik açılır.

Yönetici girişi seni `/admin` sayfasına yönlendirir. Standart kullanıcıları arayabilir, ekleyebilir, düzenleyebilir ve sohbetleriyle birlikte silebilirsin. İşlem kayıtlarında son 200 API isteğinin zamanı, yolu, durum kodu ve süresi görünür. Bu kayıtlar sunucu kapanınca silinir. Yönetici demosu, normal demodan ayrı `_Admin` son ekli LocalDB veritabanları kullanır.

## Hızlı başlangıç

Windows üzerinde SQL Server Express LocalDB (`MSSQLLocalDB`), .NET SDK (hedef `net9.0`), Node.js 24 ve npm 11 gerekir. Yerel deneme için harici SQL sunucusu, SMTP veya Qdrant gerekmez.

```powershell
git clone https://github.com/meryemsule/HelpDesk-AI.git
cd HelpDesk-AI
.\Baslat.cmd
```

1. [Kayıt sayfasından](http://localhost:5091/register) deneme hesabı oluştur.
2. **Teknik** kategorisini seçip **Şifremi nasıl yenilerim?** sorusunu gönder.
3. Yerel SSS yanıtını kontrol et. Sayfayı yenileyip sohbeti geçmişten tekrar aç.

İlk çalıştırmada bağımlılıklar indirilir ve iki ayrı LocalDB veritabanı oluşturulur. `ChatBotDemo_HelpDeskAI` kullanıcıları ve sohbetleri, `HelpDeskDemo_HelpDeskAI` kategorileri ve SSS kayıtlarını saklar. Otomatik oluşturulan geliştirme JWT anahtarı yeniden başlatmada değişir. Bu durumda yeniden giriş yap.

## Yanıt nasıl hazırlanıyor?

```mermaid
flowchart LR
    UI[Angular] --> API[ASP.NET Core API]
    API -->|JWT ve sohbet sahipliği| DB[(SQL Server)]
    API --> A[AssistantService]
    A --> F[(HelpDesk SSS)]
    A -->|İsteğe bağlı| V[Embedding ve Qdrant]
    A -->|Seçilen kayıtlar| L[AI servisi]
    A -->|Anahtarsız| S[Yerel SSS eşleşmesi]
```

| Yanıt modu | Davranış |
| --- | --- |
| `faq` | AI kapalıyken soru metni eşleşirse kayıtlı cevap gösterilir. |
| `offline` | AI kapalı ve uygun kayıt yok. |
| `ai` | Model, kategoriden en fazla sekiz kayıtla yanıt üretir. |
| `rag` | Qdrant benzerlik aramasıyla seçilen en fazla dört etkin kayıt modele iletilir. |

`sources` alanı bağlam için seçilen kayıtları gösterir. Vektör araması sonuç vermezse kategori kayıtları kullanılır. Kullanıcı mesajı ve asistan yanıtı birlikte kaydedilir.

## Yapılandırma

Sürüm kontrolündeki JSON dosyaları yalnızca boş veya örnek değerler içerir. Yerel geliştirmede Visual Studio'da **Kullanıcı Gizli Dizilerini Yönet** seçeneğini kullan. Ortam değişkenlerinde iç içe alanlar çift alt çizgiyle ayrılır.

| Ayar | Amaç |
| --- | --- |
| `AiApi__BaseUrl`, `AiApi__ApiKey`, `AiApi__ChatModel` | OpenAI uyumlu servis. Temel adrese `/chat/completions` eklenir. |
| `AiApi__EmbeddingModel` | Aynı sağlayıcının `/embeddings` uç noktası için model. |
| `Qdrant__Enabled`, `Qdrant__Url`, `Qdrant__ApiKey`, `Qdrant__CollectionName` | İsteğe bağlı vektör araması. Varsayılan gRPC portu 6334. |
| `Qdrant__IndexOnStartup` | Başlangıçta indekslemeyi açar. Varsayılan olarak kapalıdır. |
| `SeedAdmin__Email`, `SeedAdmin__Password` | İlk yönetici hesabını oluşturur. En az 12 karakterlik parola kullan. İlk başlatmadan sonra iki ayarı kaldır. Mevcut hesapların rolü değişmez. |
| `EmailSettings` | Parola sıfırlama için SmtpServer, Port, Username, Password, From ve FrontendUrl alanları gerekir. |
| `LocalDemo`, `ConnectionStrings__DefaultConnection`, `ConnectionStrings__HelpDeskConnection` | Kendi SQL Server ortamın için LocalDemo değerini false yap ve her iki şemayı önceden hazırla. |
| `HelpDeskCategories__Teknik`, `HelpDeskCategories__Genel`, `HelpDeskCategories__IK` | Uygulama kategorilerini HelpDesk veritabanı kimliklerine bağlar. |
| `Jwt__Key` | Geliştirme dışındaki ortamlarda güçlü, rastgele ve kalıcı bir imzalama anahtarı gerekir. |

## API

Geliştirme ortamında [OpenAPI JSON](http://localhost:5091/openapi/v1.json) tüm istek ve yanıt modellerini listeler. Girişten dönen JWT korumalı isteklerde `Authorization: Bearer <token>` başlığıyla gönderilir.

| Yöntem | Yol | Erişim |
| --- | --- | --- |
| POST | `/api/auth/register`, `/api/auth/login` | Herkes |
| POST | `/api/auth/forgot-password`, `/api/auth/reset-password` | SMTP ile parola yenileme |
| GET | `/api/user/me` | Kendi profili |
| GET, POST | `/api/chat/history` | Kendi sohbetleri |
| GET, DELETE | `/api/chat/message/{id}` (GET), `/api/chat/history/{id}` (DELETE) | Sohbet sahibi |
| POST | `/api/chat/message` | Sohbet sahibi |
| GET, POST | `/api/ai/status` (GET), `/api/ai/ask` (POST) | Üye |
| POST | `/api/ai/embedding` | Yönetici |
| GET, PUT | `/api/qdrant/status` (GET), `/api/qdrant/collection` (PUT) | Yönetici |
| POST | `/api/qdrant/index`, `/api/qdrant/search` | Yönetici |
| PUT | `/api/qdrant/index/{faqId}` | Yönetici |

Geçmişe kaydetmeden soru sormak için `POST /api/ai/ask` gövdesi

```json
{"category": 2, "message": "Şifremi nasıl yenilerim?"}
```

Kategori kodları 1 Genel, 2 Teknik ve 3 İnsan Kaynakları. Demo verisi yalnızca Teknik kategorisinde bulunur.

## Geliştirme ve test

```powershell
npm ci
npm run build
npm test -- --watch=false
dotnet build ChatBotApi.csproj -c Release
node tests/backend.mjs
```

Testler 5197 portunda geçici API açar, ayrı _Tests LocalDB veritabanlarında geçici kullanıcılar oluşturur ve tamamlandığında siler. JWT, yetki ayrımı, sohbet sahipliği, yerel SSS, mesaj sırası ve konuşma bağlamını sınar. AI ve embedding çağrıları yerel bir HTTP sunucusuna gider. Canlı Qdrant ve SMTP bu testlere dahil değildir.

Arayüzü değiştirirken API açıkken ayrı terminalde `npm start` çalıştırıp [Angular geliştirme sunucusuna](http://localhost:4200) bağlanabilirsin. Tek portlu sürümü güncellemek için `npm run build` çalıştır.

## Veri gizliliği

Demo yerel geliştirme içindir. AI açıldığında mesajlar ve seçilen SSS içerikleri yapılandırılan sağlayıcıya gönderilir. İndeksleme etkin SSS içeriklerini embedding servisine, vektörler ile kategori kimliklerini Qdrant'a iletir. Kullanım öncesinde [güvenlik notlarını](SECURITY.md) incele.
