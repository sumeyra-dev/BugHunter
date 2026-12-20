# BUG HUNTER – C# Coding & Debugging Challenge

> **FIND THE BUG. FIX THE CODE. LEVEL UP.**

**BUG HUNTER**, yazılım mühendisliği dersi için geliştirilmiş, koyu lacivert/mor/neon mavi temalı, Türkçe arayüzlü eğitici bir **C# Windows Forms** masaüstü oyunudur.

---

## Özellikler

- **Güvenli Kimlik Doğrulama:** Kayıt olma ve giriş yapma ekranları. Parolalar **PBKDF2 (`Rfc2898DeriveBytes`, 100.000 iterasyon)** ve kullanıcıya özel 16-byte rastgele **salt** ile hashlenerek saklanır.
- **4 Aşamalı Seviye Sistemi:** Önceki seviye tamamlanmadan sonraki seviye açılmaz (geçiş barajı: %50 doğru).
  - **Level 1 – Beginner Bug Hunter:** Değişkenler, veri tipleri, `Console.WriteLine()`, temel operatörler, `if-else` (12 soru)
  - **Level 2 – Junior Bug Hunter:** `for`/`while` döngüleri, diziler, stringler, metotlar, mantıksal işlemler (12 soru)
  - **Level 3 – Senior Bug Hunter:** Sınıflar, constructor, kalıtım, kapsülleme, polimorfizm (12 soru)
  - **Level 4 – Master Bug Hunter:** Debugging, algoritma mantığı, çoklu hatalar, döngü-koşul kombinasyonu (12 soru)
- **4 Farklı Soru Türü:** Çoktan Seçmeli, Çıktı Tahmini, Hata Bul, Kod Tamamlama (toplam **48 soru**).
- **2 Oyun Modu:** Süresiz Mod ve Süreli Mod (her soru için 30 saniye geri sayım; süre dolduğunda otomatik yanlış sayılır).
- **Puanlama ve İlerleme:** Doğru cevap **+10 XP**, yanlış cevap **0 XP**, ilk seviye tamamlama bonusu **+50 XP** (tekrar verilen bonus engellenir).
- **Başarım / Rozet Sistemi:** First Hunt, Bug Finder, Perfect Hunter, Fast Coder, Master Hunter, Bug Debugger.
- **Liderlik Tablosu:** SQLite üzerinden gerçek verilerle toplam XP'ye göre sıralama.
- **Hata Defterim:** Yalnızca giriş yapmış kullanıcının yanlış cevapladığı sorular, kod parçaları, doğru cevaplar ve açıklamaları.
- **İstatistikler ve Grafikler:** Windows Forms `Chart` kontrolü ile Doğru/Yanlış dağılımı (Doughnut) ve seviye bazlı performans (Column) grafikleri.
- **CSV Dışa Aktarma:** `SaveFileDialog` ile UTF-8 BOM destekli (Excel uyumlu) rapor dışa aktarımı.

---

## Gereksinimler

- **Visual Studio 2022** (`.NET masaüstü geliştirme` iş yükü ile)
- **.NET Framework 4.8 Developer Pack**
- **NuGet Paketleri:** `System.Data.SQLite.Core` (`1.0.119`) — Visual Studio çözümü açtığında/derlediğinde otomatik geri yüklenir.
- Harici sunucu, internet API veya veritabanı kurulumu gerektirmez.

---

## Kurulum ve Çalıştırma

1. `BugHunter\BugHunter.sln` dosyasını **Visual Studio 2022** ile açın.
2. NuGet paketlerinin geri yüklenmesini bekleyin (gerekirse *Çözüme sağ tık → NuGet Paketlerini Geri Yükle*).
3. `Debug` / `Any CPU` yapılandırmasında **F5** (veya **Ctrl+Shift+B** ile derleme) ile çalıştırın.
4. Uygulama ilk açılışta `BugHunter.db` SQLite veritabanını, tüm tabloları, 48 örnek soruyu ve 6 başarımı otomatik olarak oluşturur.

---

## Proje Yapısı

```text
BugHunter/
├── BugHunter.sln
├── BugHunter.csproj
├── App.config
├── Program.cs
├── README.md
├── Database/
│   ├── schema.sql                # SQLite tablo oluşturma betiği
│   ├── DatabaseManager.cs        # Bağlantı, otomatik tablo oluşturma ve seed
│   └── QuestionSeedData.cs       # 4 seviye × 12 soru (48 soru) ve 6 başarım
├── Models/                       # User, Question, GameResult, LevelInfo, vb.
├── Services/
│   ├── AuthenticationService.cs  # PBKDF2 + salt kayıt ve giriş doğrulama
│   ├── ScoreManager.cs           # XP, seviye ilerlemesi ve bonus kontrolü
│   ├── AchievementManager.cs     # Rozet değerlendirme ve duplicate engeli
│   ├── GameService.cs            # Soru/seviye yönetimi ve oyun oturumu
│   ├── StatisticsService.cs      # Liderlik, Hata Defterim, istatistik sorguları
│   └── FileManager.cs            # SaveFileDialog ile CSV dışa aktarma
├── UI/
│   ├── ThemeManager.cs           # Koyu lacivert / mor / neon mavi tema
│   ├── RoundedPanel.cs           # Modern kart panel kontrolü
│   └── BrandLogoControl.cs       # BUG HUNTER logosu
└── Forms/
    ├── LoginForm                 # Giriş ekranı
    ├── RegisterForm              # Kayıt ekranı
    ├── MainMenuForm              # Ana menü ve özet göstergeler
    ├── LevelSelectionForm        # Seviye ve oyun modu seçimi
    ├── GameForm                  # Soru, kod alanı, şıklar, sayaç ve açıklama
    ├── ResultForm                # Seviye sonuçları ve yeni rozetler
    ├── LeaderboardForm           # Liderlik tablosu
    ├── IncorrectAnswersForm      # Hata Defterim
    ├── StatisticsForm            # Grafikler ve CSV dışa aktarma
    └── ProfileForm               # Kullanıcı profili ve rozet galerisi
```

---

## Veritabanı Tabloları (`BugHunter.db`)

- `Users` (`UserId`, `Username`, `Email`, `PasswordHash`, `PasswordSalt`, `TotalXP`, `RegistrationDate`)
- `Questions` (`QuestionId`, `LevelId`, `QuestionType`, `QuestionText`, `CodeSnippet`, `OptionA..D`, `CorrectAnswer`, `Explanation`, `Difficulty`, `Category`)
- `GameResults` (`ResultId`, `UserId`, `QuestionId`, `SelectedAnswer`, `IsCorrect`, `XP`, `AnswerDate`, `GameMode`)
- `UserProgress` (`ProgressId`, `UserId`, `LevelId`, `IsCompleted`, `CompletionDate`, `BestScore`)
- `Achievements` (`AchievementId`, `Name`, `Description`)
- `UserAchievements` (`UserAchievementId`, `UserId`, `AchievementId`, `UnlockDate`)
- `IncorrectAnswers` (`IncorrectAnswerId`, `UserId`, `QuestionId`, `SelectedAnswer`, `Date`)

Tüm sorgular **parametreli SQL** ile çalıştırılır (SQL Injection koruması) ve yabancı anahtar kısıtlamaları (`PRAGMA foreign_keys = ON`) etkindir.

---

## Klavye Kısayolları (Oyun Ekranı)

- `A / B / C / D` veya `1 / 2 / 3 / 4`: Şık seçimi
- `Enter` veya `Space`: Açıklamadan sonra sonraki soruya geçiş
