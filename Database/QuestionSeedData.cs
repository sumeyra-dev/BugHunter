using System.Collections.Generic;
using BugHunter.Models;

namespace BugHunter.Database
{
    /// <summary>
    /// Uygulama ilk kez calistiginda veritabanina eklenecek hazir C# soru havuzunu ve basarimlari saglar.
    /// Her seviye icin 12 soru olmak uzere toplam 48 soru icerir.
    /// </summary>
    public static class QuestionSeedData
    {
        public static List<Question> GetInitialQuestions()
        {
            var list = new List<Question>();

            // ============================================================
            // LEVEL 1 - BEGINNER BUG HUNTER (12 Soru)
            // Konular: Degiskenler, Veri Tipleri, Console.WriteLine(),
            //          Temel Operatorler, Basit if-else ifadeleri
            // ============================================================

            list.Add(new Question
            {
                LevelId = 1,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki C# kodunun konsol çıktısı nedir?",
                CodeSnippet = "int a = 7;\r\nint b = 2;\r\nConsole.WriteLine(a / b);",
                OptionA = "3.5",
                OptionB = "3",
                OptionC = "4",
                OptionD = "3,5",
                CorrectAnswer = "B",
                Explanation = "C# dilinde iki int (tam sayı) değeri bölündüğünde tam sayı bölmesi yapılır ve ondalık kısım atılır. 7 / 2 sonucu 3 olur.",
                Difficulty = "Kolay",
                Category = "Temel Operatörler"
            });

            list.Add(new Question
            {
                LevelId = 1,
                QuestionType = "Çoktan Seçmeli",
                QuestionText = "Aşağıdaki değişken tanımlamalarından hangisi HATALIDIR?",
                CodeSnippet = "",
                OptionA = "int yas = 20;",
                OptionB = "double oran = 3.14;",
                OptionC = "int 2sayi = 10;",
                OptionD = "string ad = \"Ahmet\";",
                CorrectAnswer = "C",
                Explanation = "C# dilinde değişken isimleri rakam ile başlayamaz. '2sayi' geçersiz bir tanımlayıcıdır.",
                Difficulty = "Kolay",
                Category = "Değişkenler"
            });

            list.Add(new Question
            {
                LevelId = 1,
                QuestionType = "Hata Bul",
                QuestionText = "Aşağıdaki kod parçasındaki sözdizimi (syntax) hatasını bulun:",
                CodeSnippet = "1: string mesaj = \"Merhaba\";\r\n2: int sayi = 15\r\n3: Console.WriteLine(mesaj + \" \" + sayi);",
                OptionA = "1. satırda çift tırnak yerine tek tırnak kullanılmalıdır.",
                OptionB = "2. satırın sonunda noktalı virgül (;) eksiktir.",
                OptionC = "3. satırda string ile int birleştirilemez.",
                OptionD = "Kodda herhangi bir hata yoktur.",
                CorrectAnswer = "B",
                Explanation = "C# ifadeleri noktalı virgül (;) ile sonlandırılmalıdır. 'int sayi = 15' satırında ';' unutulmuştur.",
                Difficulty = "Kolay",
                Category = "Sözdizimi"
            });

            list.Add(new Question
            {
                LevelId = 1,
                QuestionType = "Kod Tamamlama",
                QuestionText = "Ekrana 'Bug Hunter' yazdırmak için boşluğu hangisi ile doldurmalıyız?",
                CodeSnippet = "string oyun = \"Bug Hunter\";\r\n______(oyun);",
                OptionA = "Console.ReadLine",
                OptionB = "Console.Print",
                OptionC = "Console.WriteLine",
                OptionD = "System.Write",
                CorrectAnswer = "C",
                Explanation = "C# konsol uygulamalarında ekrana bir satır yazmak için Console.WriteLine() metodu kullanılır.",
                Difficulty = "Kolay",
                Category = "Console.WriteLine"
            });

            list.Add(new Question
            {
                LevelId = 1,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki if-else bloğu çalıştırıldığında ekrana ne yazdırılır?",
                CodeSnippet = "int puan = 75;\r\nif (puan >= 80)\r\n    Console.WriteLine(\"A\");\r\nelse if (puan >= 60)\r\n    Console.WriteLine(\"B\");\r\nelse\r\n    Console.WriteLine(\"C\");",
                OptionA = "A",
                OptionB = "B",
                OptionC = "C",
                OptionD = "B ve C",
                CorrectAnswer = "B",
                Explanation = "puan 75 olduğu için ilk koşul (75 >= 80) yanlıştır. İkinci koşul (75 >= 60) doğru olduğu için ekrana sadece 'B' yazdırılır.",
                Difficulty = "Kolay",
                Category = "if-else"
            });

            list.Add(new Question
            {
                LevelId = 1,
                QuestionType = "Hata Bul",
                QuestionText = "Aşağıdaki koşul ifadesindeki hata nedir?",
                CodeSnippet = "1: int x = 5;\r\n2: if (x = 10)\r\n3: {\r\n4:     Console.WriteLine(\"On\");\r\n5: }",
                OptionA = "1. satırda int yerine double yazılmalıdır.",
                OptionB = "2. satırda karşılaştırma için '=' yerine '==' kullanılmalıdır.",
                OptionC = "4. satırda süslü parantezler gereksizdir.",
                OptionD = "5. satırdan sonra noktalı virgül gerekir.",
                CorrectAnswer = "B",
                Explanation = "C# dilinde '=' atama operatörüdür, '==' ise eşitlik karşılaştırma operatörüdür. if koşulu bool değer bekler.",
                Difficulty = "Kolay",
                Category = "if-else"
            });

            list.Add(new Question
            {
                LevelId = 1,
                QuestionType = "Çoktan Seçmeli",
                QuestionText = "C# dilinde tek bir karakter saklamak için hangi veri tipi kullanılır?",
                CodeSnippet = "____ harf = 'A';",
                OptionA = "string",
                OptionB = "char",
                OptionC = "byte",
                OptionD = "text",
                CorrectAnswer = "B",
                Explanation = "Tek bir Unicode karakteri tutmak için char veri tipi kullanılır ve değer tek tırnak ('A') içine yazılır.",
                Difficulty = "Kolay",
                Category = "Veri Tipleri"
            });

            list.Add(new Question
            {
                LevelId = 1,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki kodun çıktısı nedir?",
                CodeSnippet = "int sayi = 17;\r\nint kalan = sayi % 5;\r\nConsole.WriteLine(kalan);",
                OptionA = "3",
                OptionB = "5",
                OptionC = "2",
                OptionD = "3.4",
                CorrectAnswer = "C",
                Explanation = "'%' (mod) operatörü bölme işleminden kalanı verir. 17'nin 5'e bölümünden kalan 2'dir.",
                Difficulty = "Kolay",
                Category = "Temel Operatörler"
            });

            list.Add(new Question
            {
                LevelId = 1,
                QuestionType = "Kod Tamamlama",
                QuestionText = "Bir float değişkenini hatasız tanımlamak için boşluğa ne yazılmalıdır?",
                CodeSnippet = "float sicaklik = 36.5____;",
                OptionA = "d",
                OptionB = "m",
                OptionC = "f",
                OptionD = "l",
                CorrectAnswer = "C",
                Explanation = "C# dilinde ondalıklı sayılar varsayılan olarak double tipindedir. float için sayının sonuna 'f' veya 'F' eklenmelidir.",
                Difficulty = "Kolay",
                Category = "Veri Tipleri"
            });

            list.Add(new Question
            {
                LevelId = 1,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki kod çalıştığında ekranda ne görünür?",
                CodeSnippet = "int x = 5;\r\nx += 3;\r\nConsole.WriteLine(x * 2);",
                OptionA = "11",
                OptionB = "16",
                OptionC = "10",
                OptionD = "13",
                CorrectAnswer = "B",
                Explanation = "x += 3 ifadesi x değerini 5 + 3 = 8 yapar. Ardından 8 * 2 = 16 ekrana yazdırılır.",
                Difficulty = "Kolay",
                Category = "Temel Operatörler"
            });

            list.Add(new Question
            {
                LevelId = 1,
                QuestionType = "Hata Bul",
                QuestionText = "Aşağıdaki veri tipi atamasındaki hata hangi satırdadır?",
                CodeSnippet = "1: bool aktif = true;\r\n2: int kod = \"123\";\r\n3: Console.WriteLine(aktif);",
                OptionA = "1. satır (bool sadece 0 veya 1 alır)",
                OptionB = "2. satır (int değişkene string atanmış)",
                OptionC = "3. satır (bool ekrana yazılamaz)",
                OptionD = "Hata yoktur",
                CorrectAnswer = "B",
                Explanation = "Çift tırnak içindeki \"123\" bir string değeridir. int türündeki 'kod' değişkenine doğrudan atanamaz.",
                Difficulty = "Kolay",
                Category = "Veri Tipleri"
            });

            list.Add(new Question
            {
                LevelId = 1,
                QuestionType = "Kod Tamamlama",
                QuestionText = "Sayının çift olup olmadığını kontrol etmek için koşul nasıl tamamlanmalıdır?",
                CodeSnippet = "int n = 12;\r\nif (________)\r\n    Console.WriteLine(\"Çift\");",
                OptionA = "n / 2 == 0",
                OptionB = "n % 2 == 0",
                OptionC = "n % 2 == 1",
                OptionD = "n * 2 == 0",
                CorrectAnswer = "B",
                Explanation = "Bir sayının 2'ye bölümünden kalan 0 ise (n % 2 == 0) o sayı çifttir.",
                Difficulty = "Kolay",
                Category = "if-else"
            });

            // ============================================================
            // LEVEL 2 - JUNIOR BUG HUNTER (12 Soru)
            // Konular: for ve while donguleri, Diziler, Stringler,
            //          Metotlar, Temel mantiksal islemler
            // ============================================================

            list.Add(new Question
            {
                LevelId = 2,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki for döngüsü ekrana ne yazdırır?",
                CodeSnippet = "int toplam = 0;\r\nfor (int i = 1; i <= 4; i++)\r\n{\r\n    toplam += i;\r\n}\r\nConsole.WriteLine(toplam);",
                OptionA = "6",
                OptionB = "10",
                OptionC = "15",
                OptionD = "4",
                CorrectAnswer = "B",
                Explanation = "i değeri sırasıyla 1, 2, 3, 4 olur. Toplam: 1 + 2 + 3 + 4 = 10 sonucunu verir.",
                Difficulty = "Orta",
                Category = "Döngüler"
            });

            list.Add(new Question
            {
                LevelId = 2,
                QuestionType = "Hata Bul",
                QuestionText = "Aşağıdaki dizi kullanımında hangi çalışma zamanı hatası oluşur?",
                CodeSnippet = "1: int[] sayilar = { 10, 20, 30 };\r\n2: for (int i = 0; i <= sayilar.Length; i++)\r\n3: {\r\n4:     Console.WriteLine(sayilar[i]);\r\n5: }",
                OptionA = "DivideByZeroException",
                OptionB = "IndexOutOfRangeException",
                OptionC = "NullReferenceException",
                OptionD = "FormatException",
                CorrectAnswer = "B",
                Explanation = "3 elemanlı dizinin indeksleri 0, 1 ve 2'dir. 'i <= sayilar.Length' nedeniyle i = 3 olduğunda dizi sınırı aşılır.",
                Difficulty = "Orta",
                Category = "Diziler"
            });

            list.Add(new Question
            {
                LevelId = 2,
                QuestionType = "Hata Bul",
                QuestionText = "Aşağıdaki while döngüsünde hangi sorun vardır?",
                CodeSnippet = "1: int sayac = 5;\r\n2: while (sayac > 0)\r\n3: {\r\n4:     Console.WriteLine(sayac);\r\n5:     sayac++;\r\n6: }",
                OptionA = "Döngü hiç çalışmaz.",
                OptionB = "Sonsuz döngüye girer (sayaç azalmak yerine artıyor).",
                OptionC = "Derleme hatası verir.",
                OptionD = "Sadece 5 yazdırıp durur.",
                CorrectAnswer = "B",
                Explanation = "Koşul sayac > 0 iken sayac++ ile değer sürekli arttırıldığı için döngü sonlanmaz (taşıncaya kadar çalışır). sayac-- kullanılmalıdır.",
                Difficulty = "Orta",
                Category = "Döngüler"
            });

            list.Add(new Question
            {
                LevelId = 2,
                QuestionType = "Kod Tamamlama",
                QuestionText = "İki sayıyı toplayıp döndüren metot tanımındaki eksik ifade nedir?",
                CodeSnippet = "static ____ Topla(int a, int b)\r\n{\r\n    return a + b;\r\n}",
                OptionA = "void",
                OptionB = "int",
                OptionC = "string",
                OptionD = "bool",
                CorrectAnswer = "B",
                Explanation = "Metot iki int değeri toplayıp döndürdüğü için dönüş tipi 'int' olmalıdır. void değer döndürmez.",
                Difficulty = "Orta",
                Category = "Metotlar"
            });

            list.Add(new Question
            {
                LevelId = 2,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki string işleminin çıktısı nedir?",
                CodeSnippet = "string kelime = \"BugHunter\";\r\nConsole.WriteLine(kelime.Substring(3, 6));",
                OptionA = "BugHun",
                OptionB = "Hunter",
                OptionC = "gHunte",
                OptionD = "nter",
                CorrectAnswer = "B",
                Explanation = "İndeksler 0'dan başlar: 0='B', 1='u', 2='g', 3='H'. 3. indeksten itibaren 6 karakter 'Hunter' kelimesidir.",
                Difficulty = "Orta",
                Category = "Stringler"
            });

            list.Add(new Question
            {
                LevelId = 2,
                QuestionType = "Çoktan Seçmeli",
                QuestionText = "Aşağıdaki mantıksal ifadelerden hangisi TRUE sonucunu verir?",
                CodeSnippet = "bool a = true;\r\nbool b = false;",
                OptionA = "a && b",
                OptionB = "!a",
                OptionC = "a || b",
                OptionD = "!(a || !b)",
                CorrectAnswer = "C",
                Explanation = "VEYA (||) operatöründe ifadelerden en az biri true ise sonuç true olur. 'true || false' sonucu true'dur.",
                Difficulty = "Orta",
                Category = "Mantıksal İşlemler"
            });

            list.Add(new Question
            {
                LevelId = 2,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki kod parçasının çıktısı nedir?",
                CodeSnippet = "string[] diller = { \"C#\", \"Java\", \"Python\" };\r\nConsole.WriteLine(diller[diller.Length - 2]);",
                OptionA = "C#",
                OptionB = "Java",
                OptionC = "Python",
                OptionD = "Hata verir",
                CorrectAnswer = "B",
                Explanation = "diller.Length değeri 3'tür. 3 - 2 = 1 olduğundan diller[1] elemanı olan \"Java\" yazdırılır.",
                Difficulty = "Orta",
                Category = "Diziler"
            });

            list.Add(new Question
            {
                LevelId = 2,
                QuestionType = "Kod Tamamlama",
                QuestionText = "Bir metni tamamen büyük harfe çevirmek için hangi metot çağrılmalıdır?",
                CodeSnippet = "string metin = \"kodlama\";\r\nstring buyuk = metin.________;",
                OptionA = "ToUpperCase()",
                OptionB = "Upper()",
                OptionC = "ToUpper()",
                OptionD = "Capitalize()",
                CorrectAnswer = "C",
                Explanation = "C# string sınıfında büyük harfe dönüştürme metodu ToUpper() şeklindedir.",
                Difficulty = "Orta",
                Category = "Stringler"
            });

            list.Add(new Question
            {
                LevelId = 2,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki döngüde 'break' çalıştığında konsola ne yazılır?",
                CodeSnippet = "for (int i = 0; i < 5; i++)\r\n{\r\n    if (i == 3) break;\r\n    Console.Write(i);\r\n}",
                OptionA = "0123",
                OptionB = "012",
                OptionC = "0124",
                OptionD = "123",
                CorrectAnswer = "B",
                Explanation = "i = 0, 1, 2 için değerler yazdırılır. i == 3 olduğunda break döngüyü tamamen sonlandırır.",
                Difficulty = "Orta",
                Category = "Döngüler"
            });

            list.Add(new Question
            {
                LevelId = 2,
                QuestionType = "Hata Bul",
                QuestionText = "Aşağıdaki metottaki mantık/derleme hatasını bulun:",
                CodeSnippet = "1: static int KareAl(int x)\r\n2: {\r\n3:     int sonuc = x * x;\r\n4:     Console.WriteLine(sonuc);\r\n5: }",
                OptionA = "x * x işlemi geçersizdir.",
                OptionB = "Metot int döndüreceğini belirtiyor ancak return ifadesi yok.",
                OptionC = "Console.WriteLine metot içinde kullanılamaz.",
                OptionD = "Parametre tipi int olamaz.",
                CorrectAnswer = "B",
                Explanation = "Dönüş tipi void olmayan her metot, tüm kod yollarında uygun tipte bir değer döndürmelidir (return sonuc;).",
                Difficulty = "Orta",
                Category = "Metotlar"
            });

            list.Add(new Question
            {
                LevelId = 2,
                QuestionType = "Çoktan Seçmeli",
                QuestionText = "Aşağıdaki ifadelerden hangisi 's' string değişkeninin boş veya null olduğunu kontrol eder?",
                CodeSnippet = "string s = \"\";",
                OptionA = "s.IsEmpty()",
                OptionB = "string.IsNullOrEmpty(s)",
                OptionC = "s == void",
                OptionD = "s.Length < 0",
                CorrectAnswer = "B",
                Explanation = "C# dilinde string.IsNullOrEmpty(s) metodu bir stringin hem null hem de \"\" olup olmadığını güvenli şekilde kontrol eder.",
                Difficulty = "Orta",
                Category = "Stringler"
            });

            list.Add(new Question
            {
                LevelId = 2,
                QuestionType = "Kod Tamamlama",
                QuestionText = "Sadece tek sayıları yazdırmak için if bloğundaki boşluğa ne gelmelidir?",
                CodeSnippet = "for (int i = 1; i <= 5; i++)\r\n{\r\n    if (i % 2 == 0) ______;\r\n    Console.Write(i);\r\n}",
                OptionA = "break",
                OptionB = "return",
                OptionC = "continue",
                OptionD = "exit",
                CorrectAnswer = "C",
                Explanation = "continue ifadesi döngünün o adımını atlayarak bir sonraki adıma geçmesini sağlar.",
                Difficulty = "Orta",
                Category = "Döngüler"
            });

            // ============================================================
            // LEVEL 3 - SENIOR BUG HUNTER (12 Soru)
            // Konular: Siniflar ve Nesneler, Yapici Metotlar (Constructor),
            //          Kalitim (Inheritance), Kapsulleme (Encapsulation),
            //          Cok Bicimlilik (Polymorphism)
            // ============================================================

            list.Add(new Question
            {
                LevelId = 3,
                QuestionType = "Hata Bul",
                QuestionText = "Aşağıdaki constructor (yapıcı metot) tanımındaki hata nedir?",
                CodeSnippet = "1: class Oyuncu\r\n2: {\r\n3:     public string Ad;\r\n4:     public void Oyuncu(string ad)\r\n5:     {\r\n6:         Ad = ad;\r\n7:     }\r\n8: }",
                OptionA = "Constructor sınıf ile aynı isimde olamaz.",
                OptionB = "Constructor'ların dönüş tipi (void dahil) olmaz.",
                OptionC = "Alanlar public olarak tanımlanamaz.",
                OptionD = "Ad = ad ataması hatalıdır.",
                CorrectAnswer = "B",
                Explanation = "Yapıcı metotlar (constructor) sınıf adıyla aynı isme sahiptir ve void dahil hiçbir dönüş tipi belirtilmez.",
                Difficulty = "Zor",
                Category = "Constructors"
            });

            list.Add(new Question
            {
                LevelId = 3,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki kalıtım ve çok biçimlilik kodunun çıktısı nedir?",
                CodeSnippet = "class Hayvan {\r\n    public virtual void Ses() { Console.WriteLine(\"...\"); }\r\n}\r\nclass Kedi : Hayvan {\r\n    public override void Ses() { Console.WriteLine(\"Miyav\"); }\r\n}\r\n// Main:\r\nHayvan h = new Kedi();\r\nh.Ses();",
                OptionA = "...",
                OptionB = "Miyav",
                OptionC = "Hayvan",
                OptionD = "Derleme hatası",
                CorrectAnswer = "B",
                Explanation = "Ses() metodu virtual ve override ile ezildiği için referans tipi Hayvan olsa bile çalışma zamanında Kedi sınıfının metodu çalışır.",
                Difficulty = "Zor",
                Category = "Polimorfizm"
            });

            list.Add(new Question
            {
                LevelId = 3,
                QuestionType = "Kod Tamamlama",
                QuestionText = "Kedi sınıfının Hayvan sınıfından kalıtım alması için hangi sembol kullanılmalıdır?",
                CodeSnippet = "class Hayvan { }\r\nclass Kedi ____ Hayvan { }",
                OptionA = "extends",
                OptionB = "inherits",
                OptionC = ":",
                OptionD = "->",
                CorrectAnswer = "C",
                Explanation = "C# dilinde kalıtım ve arayüz (interface) uygulaması iki nokta üst üste (:) sembolü ile belirtilir.",
                Difficulty = "Zor",
                Category = "Kalıtım"
            });

            list.Add(new Question
            {
                LevelId = 3,
                QuestionType = "Çoktan Seçmeli",
                QuestionText = "Kapsülleme (Encapsulation) prensibi için aşağıdaki ifadelerden hangisi doğrudur?",
                CodeSnippet = "",
                OptionA = "Tüm alanlar (field) mutlaka public yapılmalıdır.",
                OptionB = "Sınıf içi veriler private tutulup kontrollü erişim property/metotlarla sağlanır.",
                OptionC = "Kapsülleme sadece static sınıflarda çalışır.",
                OptionD = "Bir sınıf başka bir sınıftan miras alamaz.",
                CorrectAnswer = "B",
                Explanation = "Kapsülleme, sınıfın iç verilerini koruyarak geçersiz değer atanmasını önlemek için private field ve public property/metot kullanımını esas alır.",
                Difficulty = "Zor",
                Category = "Kapsülleme"
            });

            list.Add(new Question
            {
                LevelId = 3,
                QuestionType = "Hata Bul",
                QuestionText = "Aşağıdaki OOP kodunda neden derleme hatası oluşur?",
                CodeSnippet = "1: class Arac {\r\n2:     private int hiz = 100;\r\n3: }\r\n4: class Araba : Arac {\r\n5:     public void Yazdir() {\r\n6:         Console.WriteLine(hiz);\r\n7:     }\r\n8: }",
                OptionA = "Arac sınıfında constructor eksiktir.",
                OptionB = "private üyelere türetilmiş sınıftan doğrudan erişilemez.",
                OptionC = "Console.WriteLine kalıtılan sınıfta çalışmaz.",
                OptionD = "Yazdir metodu static olmalıdır.",
                CorrectAnswer = "B",
                Explanation = "private erişim belirleyicisi sadece tanımlandığı sınıf içinden erişime izin verir. Alt sınıf erişimi için protected kullanılmalıdır.",
                Difficulty = "Zor",
                Category = "Kapsülleme"
            });

            list.Add(new Question
            {
                LevelId = 3,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki kodda alt sınıf nesnesi oluşturulduğunda çıktı ne olur?",
                CodeSnippet = "class A {\r\n    public A() { Console.Write(\"A\"); }\r\n}\r\nclass B : A {\r\n    public B() { Console.Write(\"B\"); }\r\n}\r\n// Main:\r\nB nesne = new B();",
                OptionA = "B",
                OptionB = "BA",
                OptionC = "AB",
                OptionD = "A",
                CorrectAnswer = "C",
                Explanation = "Türetilmiş bir sınıfın nesnesi oluşturulurken önce temel (base) sınıfın yapıcı metodu çalışır, ardından alt sınıfın yapıcı metodu çalışır.",
                Difficulty = "Zor",
                Category = "Constructors"
            });

            list.Add(new Question
            {
                LevelId = 3,
                QuestionType = "Kod Tamamlama",
                QuestionText = "Alt sınıfta bir metodun override edilebilmesi için üst sınıfta hangi anahtar kelime kullanılmalıdır?",
                CodeSnippet = "class Sekil {\r\n    public ________ double AlanHesapla() { return 0; }\r\n}",
                OptionA = "sealed",
                OptionB = "virtual",
                OptionC = "static",
                OptionD = "readonly",
                CorrectAnswer = "B",
                Explanation = "Bir metodun alt sınıflar tarafından ezilebilmesi (override) için temel sınıfta 'virtual' veya 'abstract' olarak tanımlanmalıdır.",
                Difficulty = "Zor",
                Category = "Polimorfizm"
            });

            list.Add(new Question
            {
                LevelId = 3,
                QuestionType = "Hata Bul",
                QuestionText = "Aşağıdaki soyut sınıf kullanımındaki hata nedir?",
                CodeSnippet = "1: abstract class Cihaz {\r\n2:     public abstract void Ac();\r\n3: }\r\n4: // Main:\r\n5: Cihaz c = new Cihaz();",
                OptionA = "abstract metotların gövdesi olmak zorundadır.",
                OptionB = "abstract sınıflardan doğrudan 'new' ile nesne oluşturulamaz.",
                OptionC = "Cihaz sınıfı public olmalıdır.",
                OptionD = "Hata yoktur.",
                CorrectAnswer = "B",
                Explanation = "Soyut (abstract) sınıflar yalnızca kalıtım için şablon oluşturur; doğrudan örneklenemezler (new Cihaz() hatalıdır).",
                Difficulty = "Zor",
                Category = "Kalıtım"
            });

            list.Add(new Question
            {
                LevelId = 3,
                QuestionType = "Çoktan Seçmeli",
                QuestionText = "C# dilinde bir sınıf aynı anda kaç sınıftan doğrudan kalıtım alabilir?",
                CodeSnippet = "",
                OptionA = "Sınırsız sayıda sınıftan",
                OptionB = "En fazla iki sınıftan",
                OptionC = "Yalnızca bir sınıftan (çoklu interface desteklenir)",
                OptionD = "Hiçbir sınıftan kalıtım alamaz",
                CorrectAnswer = "C",
                Explanation = "C# çoklu sınıf kalıtımını desteklemez; bir sınıf yalnızca tek bir base sınıftan miras alabilir ancak birden fazla interface uygulayabilir.",
                Difficulty = "Zor",
                Category = "Kalıtım"
            });

            list.Add(new Question
            {
                LevelId = 3,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki kapsüllenmiş sınıf çalıştığında ekrana ne yazılır?",
                CodeSnippet = "class Hesap {\r\n    private int _bakiye;\r\n    public int Bakiye {\r\n        get { return _bakiye; }\r\n        set { if (value >= 0) _bakiye = value; }\r\n    }\r\n}\r\n// Main:\r\nHesap h = new Hesap();\r\nh.Bakiye = 100;\r\nh.Bakiye = -50;\r\nConsole.WriteLine(h.Bakiye);",
                OptionA = "-50",
                OptionB = "0",
                OptionC = "100",
                OptionD = "50",
                CorrectAnswer = "C",
                Explanation = "setter içindeki koşul negatif değerleri reddeder. İlk atama 100 geçerli olur, -50 yok sayılır ve sonuç 100 kalır.",
                Difficulty = "Zor",
                Category = "Kapsülleme"
            });

            list.Add(new Question
            {
                LevelId = 3,
                QuestionType = "Kod Tamamlama",
                QuestionText = "Alt sınıf constructor'ından üst sınıf constructor'ını çağırmak için hangi anahtar kelime kullanılır?",
                CodeSnippet = "class Kisi { public Kisi(string ad) { } }\r\nclass Ogrenci : Kisi {\r\n    public Ogrenci(string ad) : ______(ad) { }\r\n}",
                OptionA = "super",
                OptionB = "this",
                OptionC = "base",
                OptionD = "parent",
                CorrectAnswer = "C",
                Explanation = "C# dilinde temel sınıfın yapıcı metoduna veya üyelerine erişmek için 'base' anahtar kelimesi kullanılır.",
                Difficulty = "Zor",
                Category = "Constructors"
            });

            list.Add(new Question
            {
                LevelId = 3,
                QuestionType = "Hata Bul",
                QuestionText = "Aşağıdaki property tanımında hangi hata vardır?",
                CodeSnippet = "1: class Urun {\r\n2:     public int Fiyat {\r\n3:         get { return Fiyat; }\r\n4:         set { Fiyat = value; }\r\n5:     }\r\n6: }",
                OptionA = "value anahtar kelimesi geçersizdir.",
                OptionB = "Property kendi kendini çağırarak StackOverflowException oluşturur.",
                OptionC = "Fiyat tipi decimal olmalıdır.",
                OptionD = "get bloğunda return kullanılamaz.",
                CorrectAnswer = "B",
                Explanation = "get ve set bloklarında backing field (_fiyat) yerine property'nin kendisi (Fiyat) kullanıldığı için sonsuz özyineleme (StackOverflowException) oluşur.",
                Difficulty = "Zor",
                Category = "Kapsülleme"
            });

            // ============================================================
            // LEVEL 4 - MASTER BUG HUNTER (12 Soru)
            // Konular: Debugging, Algoritma Mantigi, Coklu Hatalar,
            //          Kosul ve Dongu Kombinasyonlari, Genel C# Cozumu
            // ============================================================

            list.Add(new Question
            {
                LevelId = 4,
                QuestionType = "Hata Bul",
                QuestionText = "Bir dizideki en büyük sayıyı bulan aşağıdaki algoritmadaki mantık hatası nedir?",
                CodeSnippet = "int[] dizi = { -10, -5, -2, -20 };\r\nint max = 0;\r\nforeach (int s in dizi) {\r\n    if (s > max) max = s;\r\n}\r\nConsole.WriteLine(max);",
                OptionA = "foreach yerine for kullanılmalıdır.",
                OptionB = "max değeri 0 yerine dizi[0] ile başlatılmalıdır.",
                OptionC = "Koşul s < max olmalıdır.",
                OptionD = "Hata yoktur, çıktı -2 olur.",
                CorrectAnswer = "B",
                Explanation = "Tüm elemanlar negatif olduğunda max = 0 başlangıcı yanlış sonuç (0) üretir. Doğru yöntem int max = dizi[0]; kullanmaktır.",
                Difficulty = "Uzman",
                Category = "Algoritma Mantığı"
            });

            list.Add(new Question
            {
                LevelId = 4,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki iç içe döngü ve koşul kombinasyonunun çıktısı nedir?",
                CodeSnippet = "int sayac = 0;\r\nfor (int i = 1; i <= 3; i++) {\r\n    for (int j = i; j <= 3; j++) {\r\n        if ((i + j) % 2 == 0) sayac++;\r\n    }\r\n}\r\nConsole.WriteLine(sayac);",
                OptionA = "2",
                OptionB = "3",
                OptionC = "4",
                OptionD = "5",
                CorrectAnswer = "C",
                Explanation = "Çiftler: (1,1)=2 ✓, (1,2)=3, (1,3)=4 ✓, (2,2)=4 ✓, (2,3)=5, (3,3)=6 ✓. Toplam 4 çift için (i+j) çifttir.",
                Difficulty = "Uzman",
                Category = "Döngü Kombinasyonu"
            });

            list.Add(new Question
            {
                LevelId = 4,
                QuestionType = "Hata Bul",
                QuestionText = "İki değişkenin değerini takas (swap) eden kodda hangi hata vardır?",
                CodeSnippet = "int a = 5, b = 9;\r\na = b;\r\nb = a;\r\nConsole.WriteLine(a + \",\" + b);",
                OptionA = "Console.WriteLine virgül yazdıramaz.",
                OptionB = "a'nın ilk değeri kaybolur; geçici bir temp değişkeni kullanılmalıdır.",
                OptionC = "a ve b aynı satırda tanımlanamaz.",
                OptionD = "Çıktı doğru şekilde 9,5 olur.",
                CorrectAnswer = "B",
                Explanation = "a = b satırında a'nın eski değeri (5) üzerine 9 yazılır. Çıktı 9,9 olur. Geçici değişken (int temp = a; a = b; b = temp;) gerekir.",
                Difficulty = "Uzman",
                Category = "Debugging"
            });

            list.Add(new Question
            {
                LevelId = 4,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki özyinelemeli (recursive) metodun çıktısı nedir?",
                CodeSnippet = "static int Gizem(int n) {\r\n    if (n <= 1) return 1;\r\n    return n + Gizem(n - 2);\r\n}\r\n// Main:\r\nConsole.WriteLine(Gizem(6));",
                OptionA = "12",
                OptionB = "13",
                OptionC = "9",
                OptionD = "15",
                CorrectAnswer = "B",
                Explanation = "Gizem(6) = 6 + Gizem(4) = 6 + 4 + Gizem(2) = 6 + 4 + 2 + Gizem(0) = 6 + 4 + 2 + 1 = 13.",
                Difficulty = "Uzman",
                Category = "Algoritma Mantığı"
            });

            list.Add(new Question
            {
                LevelId = 4,
                QuestionType = "Çoktan Seçmeli",
                QuestionText = "Aşağıdaki kod parçasında toplam KAÇ hata vardır?",
                CodeSnippet = "1: int ort = (10 + 20) / 0;\r\n2: string s = null;\r\n3: Console.WriteLine(s.Length);\r\n4: int x = \"5\";",
                OptionA = "1",
                OptionB = "2",
                OptionC = "3",
                OptionD = "4",
                CorrectAnswer = "C",
                Explanation = "3 hata vardır: (1) sıfıra bölme hatası, (3) null referans hatası, (4) int değişkene string atanması (tip uyuşmazlığı).",
                Difficulty = "Uzman",
                Category = "Çoklu Hatalar"
            });

            list.Add(new Question
            {
                LevelId = 4,
                QuestionType = "Kod Tamamlama",
                QuestionText = "Asal sayı kontrolünde performansı artırmak için döngü sınırı hangisi olmalıdır?",
                CodeSnippet = "bool asal = n > 1;\r\nfor (int i = 2; ________; i++) {\r\n    if (n % i == 0) { asal = false; break; }\r\n}",
                OptionA = "i < 1",
                OptionB = "i * i <= n",
                OptionC = "i <= n * 2",
                OptionD = "i < n / n",
                CorrectAnswer = "B",
                Explanation = "Bir sayının √n değerinden büyük bir böleni varsa, √n değerinden küçük bir eşi de mutlaka vardır. i * i <= n optimaldir.",
                Difficulty = "Uzman",
                Category = "Algoritma Mantığı"
            });

            list.Add(new Question
            {
                LevelId = 4,
                QuestionType = "Hata Bul",
                QuestionText = "Bir List<int> üzerinden döngüyle eleman silen koddaki çalışma zamanı hatası nedir?",
                CodeSnippet = "List<int> list = new List<int> { 1, 2, 3, 4 };\r\nforeach (int x in list) {\r\n    if (x % 2 == 0) list.Remove(x);\r\n}",
                OptionA = "Remove metodu int almaz.",
                OptionB = "InvalidOperationException: Koleksiyon gezilirken değiştirilemez.",
                OptionC = "x % 2 == 0 koşulu hatalıdır.",
                OptionD = "Hata oluşmaz.",
                CorrectAnswer = "B",
                Explanation = "foreach ile dolaşılan bir koleksiyon döngü içinde değiştirilirse InvalidOperationException fırlatılır. Tersten for döngüsü veya RemoveAll() kullanılmalıdır.",
                Difficulty = "Uzman",
                Category = "Debugging"
            });

            list.Add(new Question
            {
                LevelId = 4,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki string/döngü algoritmasının çıktısı nedir?",
                CodeSnippet = "string s = \"ab1c2d3\";\r\nint t = 0;\r\nforeach (char c in s) {\r\n    if (char.IsDigit(c))\r\n        t += (c - '0');\r\n}\r\nConsole.WriteLine(t);",
                OptionA = "123",
                OptionB = "6",
                OptionC = "150",
                OptionD = "3",
                CorrectAnswer = "B",
                Explanation = "c - '0' ifadesi rakam karakterini sayısal değerine çevirir. 1 + 2 + 3 = 6 sonucunu verir.",
                Difficulty = "Uzman",
                Category = "Problem Çözme"
            });

            list.Add(new Question
            {
                LevelId = 4,
                QuestionType = "Hata Bul",
                QuestionText = "Aşağıdaki not ortalama hesabındaki hata neden yanlış sonuç verir?",
                CodeSnippet = "int vize = 70, final = 80;\r\ndouble ort = (vize + final) / 2;\r\nint n1 = 3, n2 = 4;\r\ndouble gercekOrt = (n1 + n2) / 2;",
                OptionA = "double değişkenine int atanamaz.",
                OptionB = "(n1 + n2) / 2 tam sayı bölmesi yapar; 3.5 yerine 3.0 üretir.",
                OptionC = "Parantezler gereksizdir.",
                OptionD = "final değeri önce yazılmalıdır.",
                CorrectAnswer = "B",
                Explanation = "n1, n2 ve 2 hepsi int olduğu için sonuç double'a atanmadan önce tam sayı bölmesi yapılır. 2.0'a bölünmelidir.",
                Difficulty = "Uzman",
                Category = "Debugging"
            });

            list.Add(new Question
            {
                LevelId = 4,
                QuestionType = "Çoktan Seçmeli",
                QuestionText = "Bir C# programında NullReferenceException hatasını önlemek için en güvenli yaklaşım hangisidir?",
                CodeSnippet = "string ad = GetKullaniciAdi(); // null donebilir\r\nint uzunluk = ad.Length;",
                OptionA = "try bloğu olmadan devam etmek",
                OptionB = "if (ad != null) kontrolü veya null-conditional operatör (ad?.Length ?? 0)",
                OptionC = "ad değişkenini int yapmak",
                OptionD = "Length yerine ToString() çağırmak",
                CorrectAnswer = "B",
                Explanation = "Nesne null olabiliyorsa null kontrolü veya ad?.Length ?? 0 kullanmak çalışma zamanı çökmesini önler.",
                Difficulty = "Uzman",
                Category = "Debugging"
            });

            list.Add(new Question
            {
                LevelId = 4,
                QuestionType = "Çıktı Tahmini",
                QuestionText = "Aşağıdaki try-catch-finally bloğunun çıktısı nedir?",
                CodeSnippet = "try {\r\n    int a = 0;\r\n    int b = 5 / a;\r\n    Console.Write(\"A\");\r\n} catch (DivideByZeroException) {\r\n    Console.Write(\"B\");\r\n} finally {\r\n    Console.Write(\"C\");\r\n}",
                OptionA = "A",
                OptionB = "AB",
                OptionC = "BC",
                OptionD = "ABC",
                CorrectAnswer = "C",
                Explanation = "5 / 0 hatası oluştuğunda A yazdırılmadan catch bloğuna geçilir (B yazılır), ardından finally bloğu her durumda çalışır (C yazılır).",
                Difficulty = "Uzman",
                Category = "Hata Yönetimi"
            });

            list.Add(new Question
            {
                LevelId = 4,
                QuestionType = "Kod Tamamlama",
                QuestionText = "Bir dizinin palindrom (baştan ve sondan aynı) olup olmadığını kontrol eden döngüdeki eksik ifade hangisidir?",
                CodeSnippet = "bool pal = true;\r\nfor (int i = 0; i < d.Length / 2; i++) {\r\n    if (d[i] != d[____________]) {\r\n        pal = false; break;\r\n    }\r\n}",
                OptionA = "d.Length - i",
                OptionB = "d.Length - 1 - i",
                OptionC = "d.Length + i",
                OptionD = "i - 1",
                CorrectAnswer = "B",
                Explanation = "0. eleman ile son eleman (Length - 1), 1. eleman ile sondan ikinci eleman (Length - 2) karşılaştırılmalıdır: d.Length - 1 - i.",
                Difficulty = "Uzman",
                Category = "Algoritma Mantığı"
            });

            return list;
        }

        public static List<Achievement> GetInitialAchievements()
        {
            return new List<Achievement>
            {
                new Achievement
                {
                    Name = "First Hunt",
                    Description = "İlk seviyeyi (Level 1) başarıyla tamamla."
                },
                new Achievement
                {
                    Name = "Bug Finder",
                    Description = "Toplam 10 soruyu doğru yanıtla."
                },
                new Achievement
                {
                    Name = "Perfect Hunter",
                    Description = "Bir seviyeyi hiç yanlış yapmadan tamamla."
                },
                new Achievement
                {
                    Name = "Fast Coder",
                    Description = "Süreli modda en az 1 soruyu doğru yanıtla."
                },
                new Achievement
                {
                    Name = "Master Hunter",
                    Description = "Dört seviyenin tamamını bitir."
                },
                new Achievement
                {
                    Name = "Bug Debugger",
                    Description = "'Hata Bul' türünde en az 5 soruyu doğru yanıtla."
                }
            };
        }
    }
}
