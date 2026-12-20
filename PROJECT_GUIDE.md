# BUG HUNTER – Proje Rehberi (`PROJECT_GUIDE.md`)

Bu doküman, **BUG HUNTER – C# Coding & Debugging Challenge** masaüstü uygulamasının mimarisini, dosyalarını, veritabanı yapısını ve değerlendirme/savunma sürecinde gelebilecek soruları açıklamak amacıyla hazırlanmıştır.

---

## 1. Proje Klasör Yapısı

```text
BugHunter/
├── BugHunter.sln                 # Visual Studio 2022 çözüm dosyası
├── BugHunter.csproj              # .NET Framework 4.8 WinForms proje dosyası
├── App.config                    # Hedef çalışma zamanı (v4.8) yapılandırması
├── Program.cs                    # Uygulamanın başlangıç noktası (Main)
├── README.md                     # Kurulum ve çalıştırma talimatları
├── PROJECT_GUIDE.md              # Bu rehber doküman
├── Properties/
│   └── AssemblyInfo.cs           # Uygulama sürüm ve kimlik bilgileri
├── Database/
│   ├── schema.sql                # 7 tabloluk SQLite veritabanı şeması
│   ├── DatabaseManager.cs        # Bağlantı, otomatik tablo oluşturma ve seed
│   └── QuestionSeedData.cs       # 4 seviye × 12 soru (48 soru) + 6 başarım
├── Models/                       # Veri taşıma (entity / DTO) sınıfları
│   ├── User.cs
│   ├── UserSession.cs
│   ├── Question.cs
│   ├── GameResult.cs
│   ├── UserProgress.cs
│   ├── Achievement.cs
│   ├── LevelInfo.cs
│   ├── LevelResultSummary.cs
│   ├── LeaderboardEntry.cs
│   ├── IncorrectAnswerItem.cs
│   ├── UserStatistics.cs
│   └── GameResultExportItem.cs
├── Services/                     # İş mantığı ve veritabanı erişim katmanı
│   ├── AuthenticationService.cs  # Kayıt, giriş, PBKDF2 hash ve salt
│   ├── ScoreManager.cs           # XP, bonus, BestScore ve rütbe hesabı
│   ├── AchievementManager.cs     # Rozet değerlendirme ve SQLite kaydı
│   ├── GameService.cs            # Seviye kilidi, soru getirme ve oturum sonu
│   ├── StatisticsService.cs      # Liderlik, Hata Defterim, grafik & CSV sorguları
│   └── FileManager.cs            # SaveFileDialog ile CSV dışa aktarma
├── UI/                           # Görsel tema ve özel WinForms kontrolleri
│   ├── ThemeManager.cs           # Koyu lacivert/mor/neon mavi renk ve stil yönetimi
│   ├── RoundedPanel.cs           # Köşeleri yumuşatılmış modern kart paneli
│   └── BrandLogoControl.cs       # BUG HUNTER altıgen amblem ve başlık kontrolü
└── Forms/                        # 10 adet Windows Form (.cs + .Designer.cs)
    ├── LoginForm
    ├── RegisterForm
    ├── MainMenuForm
    ├── LevelSelectionForm
    ├── GameForm
    ├── ResultForm
    ├── LeaderboardForm
    ├── IncorrectAnswersForm
    ├── StatisticsForm
    └── ProfileForm
```

---

## 2. Önemli C# Sınıflarının Görevleri

| Sınıf | Dosya | Görevi |
|---|---|---|
| `Program` | `Program.cs` | Uygulama açılışında `DatabaseManager.InitializeDatabase()` çağırır, servis nesnelerini oluşturur ve `LoginForm`'u başlatır. |
| `DatabaseManager` | `Database/DatabaseManager.cs` | `BugHunter.db` bağlantısını açar, `PRAGMA foreign_keys = ON` ayarını etkinleştirir, tabloları otomatik oluşturur ve soru/başarım verilerini ilk çalışmada ekler. |
| `QuestionSeedData` | `Database/QuestionSeedData.cs` | 4 seviyeye dağılmış toplam **48 C# sorusu** (her seviyede 12 soru) ve **6 başarım** tanımını barındırır. |
| `AuthenticationService` | `Services/AuthenticationService.cs` | Kayıt validasyonu, kullanıcı adı/e-posta tekrarı kontrolü, PBKDF2 + salt parola hashleme, sabit zamanlı (`FixedTimeEquals`) doğrulama ve giriş işlemlerini yapar. |
| `ScoreManager` | `Services/ScoreManager.cs` | Doğru cevaba `+10 XP`, yanlışa `0 XP`, ilk seviye tamamlamaya `+50 bonus XP` verir. Cevapları `GameResults` ve gerekirse `IncorrectAnswers` tablosuna transaction içinde yazar. |
| `AchievementManager` | `Services/AchievementManager.cs` | `First Hunt`, `Bug Finder`, `Perfect Hunter`, `Fast Coder`, `Master Hunter` ve `Bug Debugger` rozetlerinin koşullarını kontrol eder ve `INSERT OR IGNORE` ile tekrar kaydı önler. |
| `GameService` | `Services/GameService.cs` | Seviye bilgilerini, kilit durumlarını (%50 geçme barajı), seviyeye ait soruları getirir ve oyun oturumu sonunda `ScoreManager` ile `AchievementManager`'ı koordine eder. |
| `StatisticsService` | `Services/StatisticsService.cs` | Liderlik tablosu, kullanıcıya özel `Hata Defterim`, genel/seviye bazlı istatistikler ve CSV dışa aktarma verilerini SQLite'tan çeker. |
| `FileManager` | `Services/FileManager.cs` | `SaveFileDialog` ile kullanıcının seçtiği konuma UTF-8 BOM destekli (Excel uyumlu) CSV dosyası yazar ve dosya hatalarını yakalar. |
| `ThemeManager` | `UI/ThemeManager.cs` | Tüm formlarda ortak koyu lacivert arka plan, mor ve neon mavi vurgu renkleri, buton/textbox/DataGridView/kod kutusu stillerini uygular. |
| `UserSession` | `Models/UserSession.cs` | Oturum açmış kullanıcı bilgisini temsil eden yardımcı modeldir (mevcut formlar ek açıklık için `userId` ve `username` değerlerini doğrudan yapıcı metotla da taşır). |

---

## 3. Her Formun Görevi

1. **`LoginForm`:** Kullanıcı adı veya e-posta ve şifre ile giriş yapılmasını sağlar, şifre göster/gizle desteği sunar ve `RegisterForm` ekranına yönlendirir.
2. **`RegisterForm`:** Yeni kullanıcı kaydı alır; tüm alanları doğrular, mükerrer kullanıcı adı/e-posta engeller ve Türkçe hata mesajları gösterir.
3. **`MainMenuForm`:** Giriş yapan kullanıcının toplam XP, mevcut seviye, tamamlanan seviye (`X/4`), ilerleme çubuğu ve en yüksek skorunu gösterir; 7 ana menü butonunu barındırır.
4. **`LevelSelectionForm`:** 4 seviyeyi kart halinde listeler, kilit/açık/tamamlandı durumlarını ve en iyi skoru gösterir. Oyun modu seçimi (`Süresiz Mod` / `Süreli Mod - 30 sn`) bu ekrandan yapılır.
5. **`GameForm`:** Soruyu, soru türü/kategori/zorluk rozetlerini, `Consolas` kod kutusunu, 4 şıkkı (A–D) ve süreli mod geri sayım çubuğunu gösterir. Cevaptan sonra açıklamayı açar ve `A–D` / `1–4` / `Enter` kısayollarını destekler.
6. **`ResultForm`:** Seviye sonunda doğru/yanlış sayısı, skor, kazanılan XP (+bonus), güncel toplam XP ve bu oturumda kazanılan rozetleri gösterir; `Ana Menüye Dön`, `Tekrar Oyna` ve `Sonraki Seviye` butonlarını sunar.
7. **`LeaderboardForm`:** SQLite'taki gerçek kullanıcı verilerini toplam XP'ye göre azalan sırada listeler ve aktif oyuncunun satırını vurgular.
8. **`IncorrectAnswersForm` (Hata Defterim):** Yalnızca giriş yapan kullanıcının yanlış cevapladığı soruları seviye filtresiyle listeler; seçilen kaydın tam sorusunu, kodunu, yanlış/doğru cevabını ve açıklamasını gösterir.
9. **`StatisticsForm`:** 6 özet kartı, `Doğru / Yanlış Dağılımı` (Doughnut) ve `Seviye Bazlı Performans` (Column) grafiklerini Windows Forms `Chart` kontrolüyle çizer ve CSV dışa aktarma butonu içerir.
10. **`ProfileForm`:** Kullanıcının e-posta, kayıt tarihi, rütbe, XP ve seviye ilerlemesini gösterir; 6 rozeti kart galerisi olarak listeler ve CSV indirme kısayolu sunar.

---

## 4. SQLite Nasıl Kullanılır?

- NuGet paketi olarak **`System.Data.SQLite.Core` (`1.0.119`)** kullanılmıştır; derleme sırasında `x64\SQLite.Interop.dll` ve `x86\SQLite.Interop.dll` otomatik olarak çıktı klasörüne kopyalanır.
- Veritabanı dosyası (`BugHunter.db`), çalıştırılabilir dosyanın yanında (`AppDomain.CurrentDomain.BaseDirectory`) otomatik oluşturulur.
- `DatabaseManager.CreateConnection()` her bağlantıda `Foreign Keys=True` ve `PRAGMA foreign_keys = ON;` çalıştırarak ilişkisel bütünlüğü korur.
- Tüm tablolar (`Users`, `Questions`, `GameResults`, `UserProgress`, `Achievements`, `UserAchievements`, `IncorrectAnswers`) birincil anahtar, yabancı anahtar (`ON DELETE CASCADE`) ve `UNIQUE`/`CHECK` kısıtlamalarına sahiptir.
- **SQL Injection koruması:** Projedeki tüm SQL sorguları parametreli (`cmd.Parameters.AddWithValue("@Param", value)`) olarak yazılmıştır; kullanıcı girdileri asla string birleştirme ile SQL içine eklenmez.

---

## 5. Giriş ve Kayıt Sistemi Nasıl Çalışır?

1. **Kayıt (`Register`):**
   - Kullanıcı adı (3–30 karakter), geçerli e-posta, şifre (en az 6 karakter) ve şifre tekrarı kontrol edilir.
   - `Users` tablosunda büyük/küçük harf duyarsız (`COLLATE NOCASE`) mükerrer kullanıcı adı ve e-posta kontrolü yapılır.
   - `RNGCryptoServiceProvider` ile kullanıcıya özel **16-byte rastgele salt** üretilir.
   - `Rfc2898DeriveBytes` (**PBKDF2**, `100.000` iterasyon) ile 32-byte özet (hash) oluşturulur.
   - Yalnızca Base64 kodlu `PasswordHash` ve `PasswordSalt` veritabanına kaydedilir; düz metin şifre **asla** saklanmaz.
2. **Giriş (`Login`):**
   - Kullanıcı adı **veya** e-posta ile `Users` tablosundan kayıt bulunur.
   - Kullanıcının girdiği parola, veritabanındaki salt ile yeniden PBKDF2 işleminden geçirilir ve sabit zamanlı (`FixedTimeEquals`) karşılaştırılır.
   - Doğrulama başarılıysa `userId` ve `username` bilgisi `MainMenuForm` ve diğer tüm formlara aktarılır.

---

## 6. Puanlama ve Seviye İlerlemesi Nasıl Çalışır?

- Her doğru cevap: **`+10 XP`** (anında `Users.TotalXP` alanına eklenir ve `GameResults` tablosuna kaydedilir).
- Her yanlış cevap veya süre dolması (`TIMEOUT`): **`0 XP`** (`GameResults` ve `IncorrectAnswers` tablolarına kaydedilir).
- **Geçme Barajı:** Bir seviyedeki soruların en az **`%50`**'si doğru yanıtlandığında (`Math.Ceiling(total * 0.50)`) seviye tamamlanmış sayılır.
- **Tek Seferlik Bonus:** Seviye ilk kez tamamlandığında `UserProgress.IsCompleted` değeri `0 → 1` yapılır ve **`+50 bonus XP`** eklenir. Aynı seviye tekrar oynandığında bonus tekrar verilmez.
- **Kilit Sistemi:** `Level 1` her zaman açıktır; `Level N` ise yalnızca `Level N-1` tamamlandığında (`IsCompleted = 1`) açılır.
- Tüm ilerleme SQLite'a (`UserProgress`) yazıldığı için uygulama kapatılıp yeniden açıldığında korunan veriler aynen yüklenir.
- Oyuncu rütbesi `TotalXP` değerine göre hesaplanır: `0–99 Çaylak`, `100–249 Junior`, `250–449 Senior`, `450–649 Master`, `650+ Efsane Avcı`.

---

## 7. Grafikler (Chart) Nasıl Oluşturulur?

`StatisticsForm`, `.NET Framework`'ün yerleşik **`System.Windows.Forms.DataVisualization.Charting.Chart`** kontrolünü kullanır:
- **`chartAccuracy` (Doughnut Grafiği):** `GameResults` tablosundaki toplam doğru ve yanlış sayılarını gösterir. Henüz veri yoksa boş bir gri halka ve `0` etiketi gösterir.
- **`chartByLevel` (Column Grafiği):** `GameResults` ve `Questions` tabloları `INNER JOIN` ile birleştirilerek her seviye (`Level 1`–`Level 4`) için doğru ve yanlış sayıları yan yana sütunlar halinde çizilir. Küçük sayılarda Y ekseninde ondalıklı değer oluşmaması için tam sayı aralığı (`Interval = 1`, `Format = "0"`) uygulanır.

---

## 8. CSV Dışa Aktarma Nasıl Çalışır?

- `StatisticsForm` ve `ProfileForm` üzerindeki **CSV Dışa Aktar** butonları, `StatisticsService.GetExportableResults(userId)` metodunu çağırarak aktif kullanıcının tüm oyun geçmişini alır.
- `FileManager.ExportResultsWithDialog()` bir `SaveFileDialog` açar ve kullanıcının seçtiği dosya yoluna `ExportResultsToCsv()` ile dosyayı yazar.
- Türkçe karakterlerin Microsoft Excel'de bozulmaması için **`new UTF8Encoding(true)` (UTF-8 BOM)** kullanılır.
- İçinde virgül, tırnak veya noktalı virgül geçen soru/cevap metinleri RFC 4180 kuralına göre çift tırnak içine alınır.
- İzin hatası (`UnauthorizedAccessException`) ve dosya açık olma hatası (`IOException`) `try-catch` ile yakalanarak anlaşılır Türkçe mesaj gösterilir.

---

## 9. Öğretim Görevlisinin Sorabileceği 20 Soru ve Cevapları

### 1. Bu proje neden katmanlı/sınıflara ayrılmış bir yapıda geliştirildi?
Tüm SQL sorgularını ve oyun mantığını tek bir formun içine yazmak kodun okunmasını ve bakımını zorlaştırır. Bu yüzden veri modelleri (`Models`), veritabanı erişimi (`Database`), iş mantığı (`Services`), arayüz teması (`UI`) ve ekranlar (`Forms`) ayrı klasörlere ve sınıflara ayrıldı.

### 2. Neden `BugHunter.db` için SQLite tercih edildi?
SQLite dosya tabanlı bir veritabanıdır. Ekstra sunucu kurulumu veya bağlantı ayarı gerektirmez; proje herhangi bir bilgisayarda Visual Studio ile açılıp hemen çalıştırılabilir.

### 3. Parolaları neden düz metin olarak saklamadınız?
Veritabanı dosyası ele geçirilse bile kullanıcı şifrelerinin okunamaması gerekir. Bu nedenle her kullanıcı için rastgele bir salt üretip PBKDF2 algoritmasıyla (`100.000` iterasyon) tek yönlü hash oluşturduk.

### 4. Salt (tuz) kullanmanın faydası nedir?
İki kullanıcı aynı şifreyi seçse bile farklı rastgele salt'lara sahip oldukları için veritabanındaki hash değerleri tamamen farklı olur. Bu da hazır sözlük/rainbow table saldırılarını engeller.

### 5. `FixedTimeEquals` metodu neden kullanıldı?
Normal `==` karşılaştırması ilk farklı baytta durduğu için süre farkından bilgi sızdırabilir (timing attack). `FixedTimeEquals`, tüm baytları XOR ile dolaşarak karşılaştırma süresini sabit tutar.

### 6. SQL Injection saldırılarına karşı projeyi nasıl korudunuz?
Kullanıcı girdilerini hiçbir zaman SQL metnine `+` ile eklemedik. Tüm sorgularda `@Username`, `@Email`, `@UserId` gibi **parametreli sorgular** (`cmd.Parameters.AddWithValue`) kullandık.

### 7. Bir oyuncu aynı seviyeyi tekrar oynarsa `+50 bonus XP` tekrar alabilir mi?
Hayır. `ScoreManager.FinalizeLevel` metodu `UserProgress` tablosundaki `IsCompleted` alanını kontrol eder. Bonus yalnızca seviye ilk kez geçildiğinde (`!alreadyCompleted`) bir defa verilir.

### 8. Veritabanında yabancı anahtarlar (`Foreign Keys`) gerçekten çalışıyor mu?
Evet. SQLite'ta yabancı anahtarlar varsayılan olarak kapalıdır; bu yüzden `DatabaseManager.CreateConnection()` her bağlantıyı açtığında `PRAGMA foreign_keys = ON;` komutunu çalıştırır ve bağlantı dizesinde `Foreign Keys=True` belirtilmiştir.

### 9. Uygulama kapatılıp tekrar açıldığında kullanıcı ilerlemesi nasıl korunuyor?
Tüm kullanıcılar, cevaplar, XP, seviye kilitleri, en iyi skorlar, kazanılan rozetler ve yanlış cevaplar `BugHunter.db` dosyasında saklanır. Tekrar giriş yapıldığında formlar veriyi doğrudan SQLite'tan okur.

### 10. `Hata Defterim` ekranında başka bir kullanıcının yanlışları görünebilir mi?
Hayır. `StatisticsService.GetIncorrectAnswers(userId)` sorgusunun `WHERE ia.UserId = @UserId` koşulu vardır; dolayısıyla yalnızca oturum açmış kullanıcının kayıtları döner.

### 11. `LeaderBoard` (Liderlik Tablosu) verileri sabit mi yoksa dinamik mi?
Tamamen dinamiktir. `Users` ve `UserProgress` tabloları `LEFT JOIN` ile birleştirilip `ORDER BY u.TotalXP DESC` ile sıralanır.

### 12. Süreli modda kullanıcı zamanında cevap vermezse ne olur?
`GameForm` içindeki `Timer` her saniye geri sayar. Süre `0`'a düştüğünde `ProcessAnswer("TIMEOUT")` çağrılır; soru otomatik olarak yanlış işaretlenir (`0 XP`), açıklama gösterilir ve `IncorrectAnswers` tablosuna eklenir.

### 13. `Transaction` neden `ScoreManager` içinde kullanıldı?
Cevap kaydı (`GameResults`), XP güncellemesi (`Users`) ve yanlışsa `IncorrectAnswers` ekleme işlemlerinin ya hep beraber başarılı olmasını ya da hata halinde geri alınmasını sağlamak için transaction kullanıldı.

### 14. Başarım (Achievement) kayıtlarının çift eklenmesini nasıl önlediniz?
Hem veritabanında `UNIQUE (UserId, AchievementId)` kısıtlaması hem de `AchievementManager` içinde `INSERT OR IGNORE` komutu kullanıldı. Sadece yeni eklenen satır sayısı `affected > 0` ise rozet yeni kazanılmış kabul edilir.

### 15. `Form`lar arasında veri aktarımı nasıl yapılıyor?
`LoginForm` doğrulanan kullanıcının `UserId` ve `Username` değerlerini `MainMenuForm` yapıcı metoduna geçirir. `MainMenuForm` da açtığı her alt forma bu bilgileri ve gerekli servis nesnelerini aktarır.

### 16. `StatisticsForm`'daki grafikler neden `Chart` kontrolü ile yapıldı?
Ödev gereksinimlerinde Windows Forms `Chart` kontrolü istendiği için `System.Windows.Forms.DataVisualization` referansı eklendi ve SQLite'tan gelen gerçek veriler `Series.Points.AddXY()` ile çizildi.

### 17. CSV dışa aktarma dosyasında Türkçe karakterler neden bozulmuyor?
Dosya yazılırken `new UTF8Encoding(true)` (UTF-8 BOM) kullanıldı. BOM imzası sayesinde Microsoft Excel dosyayı Türkçe karakterleriyle doğru şekilde açar.

### 18. Bir soru metninde virgül veya tırnak işareti varsa CSV bozulur mu?
Hayır. `FileManager.EscapeCsvField` metodu virgül, tırnak veya noktalı virgül içeren alanları çift tırnak içine alır ve içerideki tırnakları `""` şeklinde kaçırır.

### 19. `Designer.cs` dosyalarını neden ayrı tuttunuz?
Visual Studio Windows Forms Designer, arayüz bileşenlerini `InitializeComponent()` içinde `*.Designer.cs` dosyasında yönetir; iş mantığı ise `*.cs` dosyasında kalır (`partial class`). Bu ayrım sayesinde formlar Visual Studio 2022 tasarımcısında sorunsuz açılır.

### 20. Projeye yeni bir soru veya yeni bir seviye eklemek isteseydiniz ne yapardınız?
Yeni soru eklemek için `QuestionSeedData.cs` içindeki listeye yeni bir `Question` nesnesi eklemek yeterlidir (mevcut bir DB varsa `Questions` tablosuna SQL `INSERT` ile de eklenebilir). Yeni bir seviye için ise `schema.sql` dosyasındaki `CHECK (LevelId BETWEEN 1 AND 4)` sınırı güncellenir ve `GameService.GetLevelsForUser` listesine ekleme yapılır.
