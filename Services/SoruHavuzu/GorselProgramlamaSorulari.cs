using System;
using System.Collections.Generic;
using KademeliEgitimPlatformu.Models;

namespace KademeliEgitimPlatformu.Services.SoruHavuzu
{
    public static class KolaySorular
    {
        public static List<HavuzSoruKaydi> TumSorulariGetir()
        {
            return new List<HavuzSoruKaydi>
            {
                new HavuzSoruKaydi
                {
                    SoruNo = 1,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde tam sayı (negatif ve pozitif) değerleri tutmak için kullanılan temel veri tipi hangisidir?",
                    SikA = "string",
                    SikB = "int",
                    SikC = "bool",
                    SikD = "char",
                    Secenekler = new[] { "A) string", "B) int", "C) bool", "D) char" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (string): string metinsel karakter dizilerini saklamak için kullanılır, sayısal aritmetik işlemlere uygun değildir.", "Yanlış Seçenek Açıklaması (bool): bool yalnızca true veya false mantıksal değerlerini tutar.", "Yanlış Seçenek Açıklaması (char): char tek bir Unicode karakteri saklamak içindir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 2,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Windows Forms uygulamasında bir TextBox kontrolünün içindeki yazıyı kod tarafında okumak veya değiştirmek için hangi özellik kullanılır?",
                    SikA = "Name",
                    SikB = "Text",
                    SikC = "Visible",
                    SikD = "BackColor",
                    Secenekler = new[] { "A) Name", "B) Text", "C) Visible", "D) BackColor" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Name): Name kontrolün kod içerisindeki değişken adını belirler, kullanıcıya görünen içeriği değil.", "Yanlış Seçenek Açıklaması (Visible): Visible kontrolün ekranda görünüp görünmeyeceğini belirler.", "Yanlış Seçenek Açıklaması (BackColor): BackColor kontrolün arka plan rengini ayarlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 3,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde mantıksal \"VE\" (her iki koşulun da doğru olması) operatörü aşağıdakilerden hangisidir?",
                    SikA = "||",
                    SikB = "&&",
                    SikC = "!=",
                    SikD = "==",
                    Secenekler = new[] { "A) ||", "B) &&", "C) !=", "D) ==" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (||): Çift dik çizgi mantıksal VEYA operatörüdür; koşullardan en az birinin doğru olması yeterlidir.", "Yanlış Seçenek Açıklaması (!=): Eşit değildir karşılaştırma operatörüdür.", "Yanlış Seçenek Açıklaması (==): Eşittir karşılaştırma operatörüdür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 4,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir sınıftan bellekte yeni bir nesne örneği (instance) oluşturmak için kullanılan C# anahtar sözcüğü hangisidir?",
                    SikA = "void",
                    SikB = "new",
                    SikC = "return",
                    SikD = "using",
                    Secenekler = new[] { "A) void", "B) new", "C) return", "D) using" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (void): void geriye değer döndürmeyen metotları tanımlamak için kullanılır.", "Yanlış Seçenek Açıklaması (return): return bir metottan değer döndürerek çıkış yapmak için kullanılır.", "Yanlış Seçenek Açıklaması (using): using ad alanlarını (namespace) dahil etmek veya kaynakları serbest bırakmak içindir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 5,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Ekrana kullanıcıya bilgi veya uyarı veren açılır pencere göstermek için Windows Forms'ta hangi sınıf metodu çağrılır?",
                    SikA = "Console.WriteLine()",
                    SikB = "MessageBox.Show()",
                    SikC = "Form.Close()",
                    SikD = "Application.Exit()",
                    Secenekler = new[] { "A) Console.WriteLine()", "B) MessageBox.Show()", "C) Form.Close()", "D) Application.Exit()" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Console.WriteLine): Konsol penceresine metin yazar, masaüstü iletişim kutusu açmaz.", "Yanlış Seçenek Açıklaması (Form.Close): Aktif formu kapatmak için kullanılır.", "Yanlış Seçenek Açıklaması (Application.Exit): Tüm uygulamayı sonlandırır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 6,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir Button kontrolüne kullanıcı tıkladığında tetiklenen varsayılan olay (Event) hangisidir?",
                    SikA = "TextChanged",
                    SikB = "Click",
                    SikC = "Load",
                    SikD = "KeyDown",
                    Secenekler = new[] { "A) TextChanged", "B) Click", "C) Load", "D) KeyDown" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (TextChanged): Metin kutusu içeriği değiştiğinde çalışan olaydır.", "Yanlış Seçenek Açıklaması (Load): Form ilk kez belleğe yüklenip açılırken tetiklenen olaydır.", "Yanlış Seçenek Açıklaması (KeyDown): Klavyeden bir tuşa basıldığında tetiklenir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 7,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Dinamik boyutlu bir nesne koleksiyonu oluşturmak için C# dilinde en yaygın kullanılan jenerik liste yapısı hangisidir?",
                    SikA = "int[]",
                    SikB = "List<T>",
                    SikC = "string",
                    SikD = "bool",
                    Secenekler = new[] { "A) int[]", "B) List<T>", "C) string", "D) bool" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (int[]): Standart diziler sabit boyutludur, oluşturulduktan sonra kapasiteleri otomatik büyümez.", "Yanlış Seçenek Açıklaması (string): Tek bir karakter dizisini temsil eder, nesne koleksiyonu değildir.", "Yanlış Seçenek Açıklaması (bool): Mantıksal doğru/yanlış veri tipidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 8,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir List<string> koleksiyonunun sonuna yeni bir eleman eklemek için hangi metot kullanılır?",
                    SikA = "Clear()",
                    SikB = "Add()",
                    SikC = "RemoveAt()",
                    SikD = "Count()",
                    Secenekler = new[] { "A) Clear()", "B) Add()", "C) RemoveAt()", "D) Count()" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Clear): Listedeki tüm elemanları siler.", "Yanlış Seçenek Açıklaması (RemoveAt): Belirtilen indeks numarasına sahip elemanı listeden çıkarır.", "Yanlış Seçenek Açıklaması (Count): Eleman eklemez, listedeki eleman sayısını verir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 9,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir List<Etkinlik> içinde kaç adet kayıt bulunduğunu öğrenmek için hangi özellik okunur?",
                    SikA = "Length",
                    SikB = "Count",
                    SikC = "Size",
                    SikD = "Index",
                    Secenekler = new[] { "A) Length", "B) Count", "C) Size", "D) Index" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Length): Length sabit boyutlu dizilerde (Array) kullanılır, List<T> sınıfında Count kullanılır.", "Yanlış Seçenek Açıklaması (Size): Size görsel kontrollerin genişlik ve yükseklik boyutunu ifade eder.", "Yanlış Seçenek Açıklaması (Index): List<T> sınıfında toplam eleman sayısını veren Index adlı bir özellik yoktur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 10,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir kontrolün (örneğin \"Sil\" düğmesinin) form üzerinde görünmeye devam etmesini ama tıklanamaz (pasif) olmasını sağlayan özellik hangisidir?",
                    SikA = "Visible = false",
                    SikB = "Enabled = false",
                    SikC = "ReadOnly = true",
                    SikD = "Text = \"\"",
                    Secenekler = new[] { "A) Visible = false", "B) Enabled = false", "C) ReadOnly = true", "D) Text = \"\"" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Visible = false): Kontrolü ekrandan tamamen gizler.", "Yanlış Seçenek Açıklaması (ReadOnly = true): Metin kutularında yazı düzenlemeyi kapatır, düğmelerde pasifleştirme özelliği değildir.", "Yanlış Seçenek Açıklaması (Text = \"\"): Yalnızca düğme üzerindeki yazıyı siler, tıklanabilirliği kapatmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 11,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir sınıf üyesinin (özellik veya metot) projenin her yerinden ve diğer sınıflardan erişilebilir olmasını sağlayan erişim belirleyici hangisidir?",
                    SikA = "private",
                    SikB = "public",
                    SikC = "protected",
                    SikD = "readonly",
                    Secenekler = new[] { "A) private", "B) public", "C) protected", "D) readonly" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (private): Yalnızca tanımlandığı sınıf içerisinden erişime izin verir.", "Yanlış Seçenek Açıklaması (protected): Yalnızca tanımlandığı sınıf ve ondan kalıtım alan alt sınıflardan erişilebilir.", "Yanlış Seçenek Açıklaması (readonly): Erişim belirleyici değildir, alanın yalnızca tanımlanırken veya yapıcı metotta atanabilmesini sağlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 12,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde geriye hiçbir değer döndürmeyen bir metot tanımlanırken dönüş tipi olarak ne yazılır?",
                    SikA = "int",
                    SikB = "void",
                    SikC = "null",
                    SikD = "string",
                    Secenekler = new[] { "A) int", "B) void", "C) null", "D) string" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (int): Metodun mutlaka tam sayı bir değer döndürmesini zorunlu kılar.", "Yanlış Seçenek Açıklaması (null): null bir veri tipi değil, boş referans değeridir.", "Yanlış Seçenek Açıklaması (string): Metodun metin döndürmesini gerektirir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 13,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir CheckBox kontrolünün kullanıcı tarafından işaretlenip işaretlenmediğini kontrol eden bool özellik hangisidir?",
                    SikA = "Text",
                    SikB = "Checked",
                    SikC = "SelectedIndex",
                    SikD = "Value",
                    Secenekler = new[] { "A) Text", "B) Checked", "C) SelectedIndex", "D) Value" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Text): Onay kutusunun yanında yazan açıklama metnini tutar.", "Yanlış Seçenek Açıklaması (SelectedIndex): ComboBox ve ListBox gibi liste kontrollerinde seçili sıra numarasını verir.", "Yanlış Seçenek Açıklaması (Value): NumericUpDown veya DateTimePicker gibi kontrollerde kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 14,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde tarih ve saat bilgisini bir arada tutan yapı (struct) aşağıdakilerden hangisidir?",
                    SikA = "TimeSpan",
                    SikB = "DateTime",
                    SikC = "decimal",
                    SikD = "object",
                    Secenekler = new[] { "A) TimeSpan", "B) DateTime", "C) decimal", "D) object" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (TimeSpan): Belirli bir takvim tarihini değil, iki zaman arasındaki süreyi temsil eder.", "Yanlış Seçenek Açıklaması (decimal): Yüksek hassasiyetli ondalıklı sayıları tutar.", "Yanlış Seçenek Açıklaması (object): C# tip sistemindeki tüm tiplerin türediği en temel üst sınıftır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 15,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir metnin başındaki ve sonundaki boşluk karakterlerini temizlemek için kullanılan string metodu hangisidir?",
                    SikA = "ToUpper()",
                    SikB = "Trim()",
                    SikC = "Substring()",
                    SikD = "Contains()",
                    Secenekler = new[] { "A) ToUpper()", "B) Trim()", "C) Substring()", "D) Contains()" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ToUpper): Metindeki tüm harfleri büyük harfe çevirir.", "Yanlış Seçenek Açıklaması (Substring): Metnin belirli bir indeksinden itibaren parça keser.", "Yanlış Seçenek Açıklaması (Contains): Metin içinde aranan alt ifadenin geçip geçmediğini kontrol eder." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 16,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "İkincil bir formu kullanıcı kapatana kadar arka plandaki ana forma tıklanmasını engelleyecek (modal) şekilde açmak için hangi metot kullanılır?",
                    SikA = "Show()",
                    SikB = "ShowDialog()",
                    SikC = "Hide()",
                    SikD = "Refresh()",
                    Secenekler = new[] { "A) Show()", "B) ShowDialog()", "C) Hide()", "D) Refresh()" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Show): Formu modsuz (modeless) açar, kullanıcı aynı anda ana forma da tıklayabilir.", "Yanlış Seçenek Açıklaması (Hide): Formu açmaz, açık olan formu gizler.", "Yanlış Seçenek Açıklaması (Refresh): Kontrolün görsel çizimini yeniler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 17,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView kontrolündeki tüm satırları görsel olarak temizlemek için hangi komut çağrılır?",
                    SikA = "dgv.Columns.Clear();",
                    SikB = "dgv.Rows.Clear();",
                    SikC = "dgv.Dispose();",
                    SikD = "dgv.Hide();",
                    Secenekler = new[] { "A) dgv.Columns.Clear();", "B) dgv.Rows.Clear();", "C) dgv.Dispose();", "D) dgv.Hide();" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Columns.Clear): Satırları değil tablo sütun başlıklarını tamamen siler.", "Yanlış Seçenek Açıklaması (Dispose): Kontrolü bellekten tamamen yok eder.", "Yanlış Seçenek Açıklaması (Hide): Tabloyu temizlemez, yalnızca görünmez yapar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 18,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir metin kutusunun boş olup olmadığını veya yalnızca boşluk karakterlerinden oluşup oluşmadığını kontrol eden en güvenli yöntem hangisidir?",
                    SikA = "metin.Length > 0",
                    SikB = "string.IsNullOrWhiteSpace(metin)",
                    SikC = "metin == \"0\"",
                    SikD = "metin.ToLower() == \"\"",
                    Secenekler = new[] { "A) metin.Length > 0", "B) string.IsNullOrWhiteSpace(metin)", "C) metin == \"0\"", "D) metin.ToLower() == \"\"" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Length > 0): Kullanıcı üç kez boşluk tuşuna bastığında uzunluk 3 çıkar ve boş girişi yakalayamaz.", "Yanlış Seçenek Açıklaması (metin == \"0\"): Yalnızca sıfır karakterini kontrol eder.", "Yanlış Seçenek Açıklaması (ToLower): Değişken null ise NullReferenceException hatasına yol açar ve boşlukları temizlemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 19,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde tek satırlık yorum (açıklama) satırı hangi karakterlerle başlar?",
                    SikA = "--",
                    SikB = "//",
                    SikC = "#",
                    SikD = "<!--",
                    Secenekler = new[] { "A) --", "B) //", "C) #", "D) <!--" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (--): Çift tire SQL dilinde yorum satırı başlatır, C#'ta azaltma operatörüdür.", "Yanlış Seçenek Açıklaması (#): Python veya Bash gibi dillerde yorum başlatır, C#'ta önişlemci yönergesidir.", "Yanlış Seçenek Açıklaması (<!--): HTML ve XML belgelerinde yorum açmak için kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 20,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir sınıfla aynı ada sahip olan ve o sınıftan new ile nesne üretildiği anda otomatik çalışan özel metot hangisidir?",
                    SikA = "Yıkıcı Metot (Destructor)",
                    SikB = "Yapıcı Metot (Constructor)",
                    SikC = "Statik Metot",
                    SikD = "Olay Dinleyici (Event Handler)",
                    Secenekler = new[] { "A) Yıkıcı Metot (Destructor)", "B) Yapıcı Metot (Constructor)", "C) Statik Metot", "D) Olay Dinleyici (Event Handler)" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Destructor): Nesne bellekten temizlenirken çöp toplayıcı tarafından çağrılır.", "Yanlış Seçenek Açıklaması (Statik Metot): Nesne oluşturulmadan doğrudan sınıf adı üzerinden manuel çağrılır.", "Yanlış Seçenek Açıklaması (Event Handler): Kullanıcı tıklaması veya sistem olayı gerçekleştiğinde tetiklenir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 21,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde dizilerin ve List<T> koleksiyonlarının ilk elemanının indeks numarası kaçtır?",
                    SikA = "1",
                    SikB = "0",
                    SikC = "-1",
                    SikD = "10",
                    Secenekler = new[] { "A) 1", "B) 0", "C) -1", "D) 10" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (1): 1 numaralı indeks koleksiyonun ikinci elemanını gösterir.", "Yanlış Seçenek Açıklaması (-1): -1 geçerli bir dizi indeksi değildir, genellikle arama sonuçlarında \"bulunamadı\" anlamında kullanılır.", "Yanlış Seçenek Açıklaması (10): 10 numaralı indeks on birinci elemanı ifade eder." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 22,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir koleksiyonun (örneğin List<Etkinlik>) tüm elemanlarını indeks numarası kullanmadan baştan sona okumak için en uygun döngü yapısı hangisidir?",
                    SikA = "switch",
                    SikB = "foreach",
                    SikC = "if - else",
                    SikD = "try - catch",
                    Secenekler = new[] { "A) switch", "B) foreach", "C) if - else", "D) try - catch" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (switch): Döngü değil, çoklu karar dallanma yapısıdır.", "Yanlış Seçenek Açıklaması (if - else): Tek seferlik koşul kontrolü yapar, tekrarlı yineleme sağlamaz.", "Yanlış Seçenek Açıklaması (try - catch): Çalışma zamanı istisnalarını yakalamak için kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 23,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "ComboBox kontrolünde seçili olan öğenin metnini almak için aşağıdaki özelliklerden hangisi kullanılır?",
                    SikA = "Checked",
                    SikB = "Text (veya SelectedItem?.ToString())",
                    SikC = "Interval",
                    SikD = "Maximum",
                    Secenekler = new[] { "A) Checked", "B) Text (veya SelectedItem?.ToString())", "C) Interval", "D) Maximum" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Checked): CheckBox ve RadioButton kontrollerine ait bir özelliktir.", "Yanlış Seçenek Açıklaması (Interval): Timer bileşeninin milisaniye cinsinden çalışma aralığını belirler.", "Yanlış Seçenek Açıklaması (Maximum): NumericUpDown veya ProgressBar kontrollerinin üst sınırını belirler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 24,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "NumericUpDown kontrolünün sayısal değerini okumak için hangi özelliği kullanılır?",
                    SikA = "SelectedText",
                    SikB = "Value",
                    SikC = "Checked",
                    SikD = "Rows",
                    Secenekler = new[] { "A) SelectedText", "B) Value", "C) Checked", "D) Rows" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (SelectedText): Metin kutusunda fareyle seçili olan metin parçasını verir.", "Yanlış Seçenek Açıklaması (Checked): Onay kutularının işaret durumunu gösterir.", "Yanlış Seçenek Açıklaması (Rows): DataGridView satır koleksiyonudur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 25,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "DateTimePicker kontrolünde kullanıcının takvimden seçtiği tarihi DateTime tipinde almak için hangi özellik kullanılır?",
                    SikA = "Value",
                    SikB = "Items",
                    SikC = "Columns",
                    SikD = "Tag",
                    Secenekler = new[] { "A) Value", "B) Items", "C) Columns", "D) Tag" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Items): ComboBox ve ListBox öğelerini tutan koleksiyondur.", "Yanlış Seçenek Açıklaması (Columns): DataGridView sütun koleksiyonudur.", "Yanlış Seçenek Açıklaması (Tag): Kontrole özel ek nesne bağlamak için kullanılan genel amaçlı alandır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 26,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde iki değişkenin birbirine eşit olmadığını kontrol eden karşılaştırma operatörü hangisidir?",
                    SikA = "==",
                    SikB = "!=",
                    SikC = "=",
                    SikD = "<=",
                    Secenekler = new[] { "A) ==", "B) !=", "C) =", "D) <=" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (==): İki değerin birbirine eşit olup olmadığını denetler.", "Yanlış Seçenek Açıklaması (=): Karşılaştırma değil değer atama operatörüdür.", "Yanlış Seçenek Açıklaması (<=): Küçük veya eşit olma durumunu denetler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 27,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Aşağıdaki veri tiplerinden hangisi yalnızca true (doğru) veya false (yanlış) değerlerini saklar?",
                    SikA = "double",
                    SikB = "bool",
                    SikC = "byte",
                    SikD = "long",
                    Secenekler = new[] { "A) double", "B) bool", "C) byte", "D) long" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (double): Ondalıklı kayan noktalı sayıları tutar.", "Yanlış Seçenek Açıklaması (byte): 0 ile 255 arasındaki işaretsiz tam sayıları saklar.", "Yanlış Seçenek Açıklaması (long): 64 bitlik büyük tam sayılar içindir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 28,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir metni tamamen küçük harflere dönüştürmek için kullanılan string metodu hangisidir?",
                    SikA = "ToUpper()",
                    SikB = "ToLower()",
                    SikC = "TrimEnd()",
                    SikD = "Insert()",
                    Secenekler = new[] { "A) ToUpper()", "B) ToLower()", "C) TrimEnd()", "D) Insert()" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ToUpper): Metni küçük harfe değil büyük harfe çevirir.", "Yanlış Seçenek Açıklaması (TrimEnd): Yalnızca metnin sonundaki boşlukları temizler.", "Yanlış Seçenek Açıklaması (Insert): Belirtilen indekse yeni metin ekler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 29,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Windows Forms projesinde açık olan bir ikincil formu kod ile kapatmak için hangi metot çağrılır?",
                    SikA = "this.Open();",
                    SikB = "this.Close();",
                    SikC = "this.Focus();",
                    SikD = "this.Select();",
                    Secenekler = new[] { "A) this.Open();", "B) this.Close();", "C) this.Focus();", "D) this.Select();" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Open): Form sınıfında Open adında bir metot yoktur.", "Yanlış Seçenek Açıklaması (Focus): Forma giriş odağı verir, formu kapatmaz.", "Yanlış Seçenek Açıklaması (Select): Kontrolü etkinleştirir, pencereyi kapatmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 30,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde bir metnin içinde belirli bir kelimenin veya alt metnin geçip geçmediğini bool olarak kontrol eden metot hangisidir?",
                    SikA = "Contains()",
                    SikB = "Split()",
                    SikC = "Join()",
                    SikD = "PadLeft()",
                    Secenekler = new[] { "A) Contains()", "B) Split()", "C) Join()", "D) PadLeft()" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Split): Metni ayırıcı karaktere göre parçalayıp dizi döndürür.", "Yanlış Seçenek Açıklaması (Join): Dizi elemanlarını tek bir metinde birleştirir.", "Yanlış Seçenek Açıklaması (PadLeft): Metnin soluna dolgu karakteri ekler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 31,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir Label kontrolünün kullanıcıya gösterdiği yazıyı değiştirmek için hangi özellik güncellenir?",
                    SikA = "Text",
                    SikB = "Tag",
                    SikC = "TabIndex",
                    SikD = "Cursor",
                    Secenekler = new[] { "A) Text", "B) Tag", "C) TabIndex", "D) Cursor" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tag): Ekranda görünmeyen nesne verisi saklamak içindir.", "Yanlış Seçenek Açıklaması (TabIndex): Tab tuşuna basıldığında odaklanma sırasını belirler.", "Yanlış Seçenek Açıklaması (Cursor): Fare imleci şeklini ayarlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 32,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde değişken tanımlarken derleyicinin sağ taraftaki ifadeye bakarak değişken tipini otomatik belirlemesini sağlayan anahtar sözcük hangisidir?",
                    SikA = "var",
                    SikB = "void",
                    SikC = "goto",
                    SikD = "break",
                    Secenekler = new[] { "A) var", "B) void", "C) goto", "D) break" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (void): Metot dönüş tipi için kullanılır, değişken tanımlayamaz.", "Yanlış Seçenek Açıklaması (goto): Kod akışını etiketli bir satıra atlatan deyimdir.", "Yanlış Seçenek Açıklaması (break): Döngü veya switch bloğunu sonlandırır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 33,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Aşağıdaki C# ifadelerinden hangisi bir tam sayıyı metne (string) dönüştürür?",
                    SikA = "sayi.ToString()",
                    SikB = "int.Parse(sayi)",
                    SikC = "sayi.Clear()",
                    SikD = "sayi.Trim()",
                    Secenekler = new[] { "A) sayi.ToString()", "B) int.Parse(sayi)", "C) sayi.Clear()", "D) sayi.Trim()" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (int.Parse): Metni tam sayıya çevirir, tam sayıyı metne değil.", "Yanlış Seçenek Açıklaması (Clear): Tam sayı tipinde Clear metodu bulunmaz.", "Yanlış Seçenek Açıklaması (Trim): Yalnızca metinsel (string) ifadelerde kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 34,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir döngünün (örneğin for veya foreach) geri kalan adımlarını beklemeden döngüden hemen çıkmak için hangi komut kullanılır?",
                    SikA = "continue",
                    SikB = "break",
                    SikC = "else",
                    SikD = "case",
                    Secenekler = new[] { "A) continue", "B) break", "C) else", "D) case" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (continue): Döngüyü tamamen bitirmez, yalnızca o adımı atlayıp bir sonraki adıma geçer.", "Yanlış Seçenek Açıklaması (else): Koşul bloğunun alternatif dalıdır.", "Yanlış Seçenek Açıklaması (case): switch bloğunda durum etiketi tanımlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 35,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Windows Forms uygulamasında formun en üst başlık çubuğunda görünen pencere adını değiştirmek için formun hangi özelliği kullanılır?",
                    SikA = "Text",
                    SikB = "Icon",
                    SikC = "Opacity",
                    SikD = "Padding",
                    Secenekler = new[] { "A) Text", "B) Icon", "C) Opacity", "D) Padding" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Icon): Başlık çubuğunun sol köşesindeki küçük simgeyi belirler.", "Yanlış Seçenek Açıklaması (Opacity): Pencerenin saydamlık düzeyini ayarlar.", "Yanlış Seçenek Açıklaması (Padding): Form kenarları ile iç kontroller arasındaki iç boşluğu ayarlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 36,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView kontrolüne yeni bir satır eklemek için kullanılan metot hangisidir?",
                    SikA = "dgv.Rows.Add(...)",
                    SikB = "dgv.Columns.Add(...)",
                    SikC = "dgv.Cells.Add(...)",
                    SikD = "dgv.Items.Add(...)",
                    Secenekler = new[] { "A) dgv.Rows.Add(...)", "B) dgv.Columns.Add(...)", "C) dgv.Cells.Add(...)", "D) dgv.Items.Add(...)" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Columns.Add): Veri satırı değil yeni bir sütun başlığı ekler.", "Yanlış Seçenek Açıklaması (Cells.Add): DataGridView doğrudan Cells koleksiyonuna sahip değildir, hücreler satırların altındadır.", "Yanlış Seçenek Açıklaması (Items.Add): ListBox ve ComboBox kontrollerinde kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 37,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde bölme işleminden kalanı (mod alma) veren aritmetik operatör hangisidir?",
                    SikA = "/",
                    SikB = "%",
                    SikC = "*",
                    SikD = "+",
                    Secenekler = new[] { "A) /", "B) %", "C) *", "D) +" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (/): Bölüm sonucunu verir, kalanı döndürmez.", "Yanlış Seçenek Açıklaması (*): Çarpma işlemi yapar.", "Yanlış Seçenek Açıklaması (+): Toplama veya metin birleştirme işlemi yapar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 38,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir sınıf içindeki özelliğin (Property) değerinin okunmasını ve dışarıdan yeni değer atanmasını sağlayan iki erişimci blok hangileridir?",
                    SikA = "read ve write",
                    SikB = "get ve set",
                    SikC = "open ve close",
                    SikD = "try ve catch",
                    Secenekler = new[] { "A) read ve write", "B) get ve set", "C) open ve close", "D) try ve catch" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (read/write): C# özellik sözdiziminde read ve write anahtar sözcükleri yoktur.", "Yanlış Seçenek Açıklaması (open/close): Özellik tanımlama anahtar sözcükleri değildir.", "Yanlış Seçenek Açıklaması (try/catch): Hata yakalama bloklarıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 39,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir TextBox kontrolündeki tüm metni tek seferde silmek için hangi metot çağrılabilir?",
                    SikA = "txtAd.Clear();",
                    SikB = "txtAd.Delete();",
                    SikC = "txtAd.Remove();",
                    SikD = "txtAd.Empty();",
                    Secenekler = new[] { "A) txtAd.Clear();", "B) txtAd.Delete();", "C) txtAd.Remove();", "D) txtAd.Empty();" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Delete): TextBox sınıfında Delete adında bir metot yoktur.", "Yanlış Seçenek Açıklaması (Remove): Remove string veya koleksiyonlarda belirli konumu silmek için kullanılır.", "Yanlış Seçenek Açıklaması (Empty): TextBox sınıfında Empty metodu bulunmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 40,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde benzer işlevli sınıfları mantıksal gruplar altında toplamak ve isim çakışmalarını önlemek için kullanılan yapı hangisidir?",
                    SikA = "namespace",
                    SikB = "enum",
                    SikC = "struct",
                    SikD = "interface",
                    Secenekler = new[] { "A) namespace", "B) enum", "C) struct", "D) interface" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (enum): Sabit adlandırılmış sayısal değerler kümesi tanımlar.", "Yanlış Seçenek Açıklaması (struct): Değer tipi veri yapıları oluşturur.", "Yanlış Seçenek Açıklaması (interface): Sınıfların uygulayacağı metot imzası sözleşmelerini tanımlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 41,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir ComboBox kontrolünde hiçbir öğe seçili olmadığında SelectedIndex özelliğinin aldığı değer kaçtır?",
                    SikA = "0",
                    SikB = "-1",
                    SikC = "1",
                    SikD = "100",
                    Secenekler = new[] { "A) 0", "B) -1", "C) 1", "D) 100" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (0): 0 ilk öğenin seçili olduğunu gösterir.", "Yanlış Seçenek Açıklaması (1): 1 ikinci öğenin seçili olduğunu gösterir.", "Yanlış Seçenek Açıklaması (100): Geçerli bir seçim yok göstergesi değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 42,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde metin birleştirme veya değişken değerlerini doğrudan metin içine yerleştirme (string interpolation) hangi karakterle başlatılır?",
                    SikA = "$\"...\"",
                    SikB = "#\"...\"",
                    SikC = "%\"...\"",
                    SikD = "&\"...\"",
                    Secenekler = new[] { "A) $\"...\"", "B) #\"...\"", "C) %\"...\"", "D) &\"...\"" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (#\"...\"): C# sözdiziminde geçersiz bir ön ektir.", "Yanlış Seçenek Açıklaması (%\"...\"): C# dilinde metin enterpolasyonu sağlamaz.", "Yanlış Seçenek Açıklaması (&\"...\"): Geçerli bir string ön eki değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 43,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Visual Studio ortamında projeyi derleyip hata ayıklama (Debug) modunda başlatmak için kullanılan varsayılan kısayol tuşu hangisidir?",
                    SikA = "F5",
                    SikB = "F1",
                    SikC = "Esc",
                    SikD = "Tab",
                    Secenekler = new[] { "A) F5", "B) F1", "C) Esc", "D) Tab" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (F1): Yardım belgelerini açar.", "Yanlış Seçenek Açıklaması (Esc): Açık menü veya iletişim penceresini iptal eder.", "Yanlış Seçenek Açıklaması (Tab): Girinti ekler veya kontroller arası geçiş yapar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 44,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir List<string> içindeki belirli bir değeri adına göre bulup silmek için hangi metot kullanılır?",
                    SikA = "Remove(deger)",
                    SikB = "Add(deger)",
                    SikC = "Sort()",
                    SikD = "Reverse()",
                    Secenekler = new[] { "A) Remove(deger)", "B) Add(deger)", "C) Sort()", "D) Reverse()" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Add): Eleman silmez, listeye yeni eleman ekler.", "Yanlış Seçenek Açıklaması (Sort): Liste elemanlarını sıralar.", "Yanlış Seçenek Açıklaması (Reverse): Listenin sırasını tersine çevirir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 45,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bugünün tarihini saat bilgisi sıfırlanmış (00:00:00) olarak veren DateTime özelliği hangisidir?",
                    SikA = "DateTime.Today",
                    SikB = "DateTime.MaxValue",
                    SikC = "DateTime.MinValue",
                    SikD = "DateTime.IsLeapYear",
                    Secenekler = new[] { "A) DateTime.Today", "B) DateTime.MaxValue", "C) DateTime.MinValue", "D) DateTime.IsLeapYear" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (MaxValue): 31.12.9999 tarihini temsil eden sabit üst sınırdır.", "Yanlış Seçenek Açıklaması (MinValue): 01.01.0001 tarihini temsil eden en küçük değerdir.", "Yanlış Seçenek Açıklaması (IsLeapYear): Bir yılın artık yıl olup olmadığını kontrol eden statik metottur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 46,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Bir sınıf içindeki alanın (field) yalnızca o sınıfın kendi metotları tarafından erişilebilmesi için hangi erişim belirleyici yazılır?",
                    SikA = "private",
                    SikB = "public",
                    SikC = "internal",
                    SikD = "static",
                    Secenekler = new[] { "A) private", "B) public", "C) internal", "D) static" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (public): Tüm dış sınıfların erişimine açar.", "Yanlış Seçenek Açıklaması (internal): Aynı derleme (proje) içindeki tüm sınıfların erişimine izin verir.", "Yanlış Seçenek Açıklaması (static): Erişim kısıtlaması değil, üyenin nesneye değil sınıfa ait olduğunu belirtir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 47,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde bir metnin karakter sayısını (uzunluğunu) tam sayı olarak veren özellik hangisidir?",
                    SikA = "Length",
                    SikB = "Width",
                    SikC = "Height",
                    SikD = "Capacity",
                    Secenekler = new[] { "A) Length", "B) Width", "C) Height", "D) Capacity" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Width): Görsel kontrollerin piksel genişliğini ifade eder.", "Yanlış Seçenek Açıklaması (Height): Görsel kontrollerin piksel yüksekliğini ifade eder.", "Yanlış Seçenek Açıklaması (Capacity): List<T> veya StringBuilder'ın yeniden boyutlanmadan tutabileceği bellek kapasitesidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 48,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "Windows Forms'ta bir form ilk kez açılırken başlangıç ayarlarını yapmak ve tabloyu ilk verilerle doldurmak için en sık kullanılan olay hangisidir?",
                    SikA = "Form_Load",
                    SikB = "Form_FormClosed",
                    SikC = "MouseLeave",
                    SikD = "KeyUp",
                    Secenekler = new[] { "A) Form_Load", "B) Form_FormClosed", "C) MouseLeave", "D) KeyUp" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (FormClosed): Form kapatıldıktan sonra çalışır, başlangıç yüklemesi için uygun değildir.", "Yanlış Seçenek Açıklaması (MouseLeave): Fare imleci kontrol dışına çıktığında tetiklenir.", "Yanlış Seçenek Açıklaması (KeyUp): Klavye tuşu bırakıldığında çalışır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 49,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "C# dilinde bir koşulun tersini almak (mantıksal DEĞİL) için kullanılan operatör hangisidir?",
                    SikA = "!",
                    SikB = "?",
                    SikC = "@",
                    SikD = "~",
                    Secenekler = new[] { "A) !", "B) ?", "C) @", "D) ~" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (?): Nullable tip veya üçlü koşul operatörü (? :) olarak kullanılır.", "Yanlış Seçenek Açıklaması (@): Kaçış karakterlerini yok sayan verbatim string ön ekidir.", "Yanlış Seçenek Açıklaması (~): Bit düzeyinde tümleyen veya yıkıcı metot ön ekidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 50,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Kolay",
                    SoruMetni = "DataGridView kontrolünde seçili olan satır sayısını öğrenmek için hangi özellik okunur?",
                    SikA = "dgv.SelectedRows.Count",
                    SikB = "dgv.Columns.Count",
                    SikC = "dgv.RowCount.Selected",
                    SikD = "dgv.TabIndex",
                    Secenekler = new[] { "A) dgv.SelectedRows.Count", "B) dgv.Columns.Count", "C) dgv.RowCount.Selected", "D) dgv.TabIndex" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Columns.Count): Seçili satırları değil tablodaki toplam sütun sayısını verir.", "Yanlış Seçenek Açıklaması (RowCount.Selected): RowCount bir tam sayıdır ve Selected alt özelliği yoktur.", "Yanlış Seçenek Açıklaması (TabIndex): Kontrolün klavye odak sırasını belirtir." }
                },
            };
        }
    }
}
namespace KademeliEgitimPlatformu.Services.SoruHavuzu
{
    public static class OrtaSorular
    {
        public static List<HavuzSoruKaydi> TumSorulariGetir()
        {
            return new List<HavuzSoruKaydi>
            {
                new HavuzSoruKaydi
                {
                    SoruNo = 1,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Etkinlik sınıfında SalonKoduUygun(string salon) metodunun static tanımlanmasının pratik faydası nedir?",
                    SikA = "Sınıfın yapıcı metodunu devre dışı bırakmak",
                    SikB = "Henüz bir Etkinlik nesnesi oluşturulmadan önce salon kodunu Etkinlik.SalonKoduUygun(...) biçiminde doğrulayabilmek",
                    SikC = "Salon bilgisinin bellekte şifrelenmesini sağlamak",
                    SikD = "Metodun yalnızca form kapandığında çalışmasını sağlamak",
                    Secenekler = new[] { "A) Sınıfın yapıcı metodunu devre dışı bırakmak", "B) Henüz bir Etkinlik nesnesi oluşturulmadan önce salon kodunu Etkinlik.SalonKoduUygun(...) biçiminde doğrulayabilmek", "C) Salon bilgisinin bellekte şifrelenmesini sağlamak", "D) Metodun yalnızca form kapandığında çalışmasını sağlamak" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yapıcı metot): Statik metotlar yapıcı metotları iptal etmez; yalnızca nesne örneği gerektirmeden çağrılır.", "Yanlış Seçenek Açıklaması (Şifreleme): static anahtar sözcüğü veri şifrelemesi yapmaz.", "Yanlış Seçenek Açıklaması (Form kapanışı): Statik metotlar program akışının her noktasında çağrılabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 2,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "public string UcretMetni { get { return Ucretsiz ? \"Ücretsiz\" : \"Ücretli\"; } } şeklinde tanımlanan özelliğin özelliği nedir?",
                    SikA = "Hem okunabilir hem de dışarıdan doğrudan metin atanabilir olması",
                    SikB = "Yalnızca okunabilir (read-only) olması ve değerini anlık olarak Ucretsiz özelliğinden hesaplaması",
                    SikC = "Statik bir sabit alan olması",
                    SikD = "Geriye bool değer döndürmesi",
                    Secenekler = new[] { "A) Hem okunabilir hem de dışarıdan doğrudan metin atanabilir olması", "B) Yalnızca okunabilir (read-only) olması ve değerini anlık olarak Ucretsiz özelliğinden hesaplaması", "C) Statik bir sabit alan olması", "D) Geriye bool değer döndürmesi" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Atanabilirlik): set bloğu yazılmadığı için dışarıdan değer ataması yapılamaz.", "Yanlış Seçenek Açıklaması (Statik sabit): static tanımlanmamıştır, her nesne örneğinin kendi Ucretsiz durumuna göre hesaplanır.", "Yanlış Seçenek Açıklaması (bool dönüş): Dönüş tipi string olarak bildirilmiştir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 3,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "EtkinlikDeposu içinde etkinlik koleksiyonunun private readonly List<Etkinlik> etkinlikler = new List<Etkinlik>(); olarak tanımlanması nesne tabanlı programlamanın hangi ilkesini uygular?",
                    SikA = "Kapsülleme (Encapsulation) — dış sınıfların listeyi kontrolsüzce sıfırlamasını engelleyip tüm erişimi depo metotlarından yönetmek",
                    SikB = "Çok Biçimlilik (Polymorphism)",
                    SikC = "Aşırı Yükleme (Overloading)",
                    SikD = "Soyut Sınıf Türetme",
                    Secenekler = new[] { "A) Kapsülleme (Encapsulation) — dış sınıfların listeyi kontrolsüzce sıfırlamasını engelleyip tüm erişimi depo metotlarından yönetmek", "B) Çok Biçimlilik (Polymorphism)", "C) Aşırı Yükleme (Overloading)", "D) Soyut Sınıf Türetme" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Polymorphism): Çok biçimlilik kalıtım ve virtual/override ile ilgilidir, alan gizleme değildir.", "Yanlış Seçenek Açıklaması (Overloading): Aynı isimli farklı parametreli metot tanımlamayı ifade eder.", "Yanlış Seçenek Açıklaması (Soyut sınıf): abstract anahtar sözcüğü kullanılmamıştır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 4,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Bir DataGridView satırına dgv.Rows[satirNo].Tag = etkinlik; ataması yapıldığında, satır seçildiğinde gerçek Etkinlik nesnesine nasıl ulaşılır?",
                    SikA = "(Etkinlik)dgv.SelectedRows[0].Tag",
                    SikB = "dgv.SelectedRows[0].Cells[0].ToString()",
                    SikC = "new Etkinlik(dgv.Tag)",
                    SikD = "dgv.Columns[0].Tag",
                    Secenekler = new[] { "A) (Etkinlik)dgv.SelectedRows[0].Tag", "B) dgv.SelectedRows[0].Cells[0].ToString()", "C) new Etkinlik(dgv.Tag)", "D) dgv.Columns[0].Tag" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Cells[0]): Hücre yalnızca ekrandaki metin değerini tutar, nesnenin kendisini döndürmez.", "Yanlış Seçenek Açıklaması (new Etkinlik): Yeni boş bir nesne üretir, seçili satırdaki mevcut kaydı getirmez.", "Yanlış Seçenek Açıklaması (Columns[0].Tag): Sütun etiketini okur, satıra bağlanan nesneye erişemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 5,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Arama kutusunda büyük ve küçük harf ayrımı yapmadan (örneğin \"yapay\" yazınca \"YAPAY ZEKA\" kaydını bularak) filtreleme yapmak için hangi yöntem kullanılmalıdır?",
                    SikA = "etkinlik.Ad == aranan",
                    SikB = "etkinlik.Ad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)",
                    SikC = "etkinlik.Ad.StartsWith(\"A\")",
                    SikD = "etkinlik.Ad.Length == aranan.Length",
                    Secenekler = new[] { "A) etkinlik.Ad == aranan", "B) etkinlik.Ad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)", "C) etkinlik.Ad.StartsWith(\"A\")", "D) etkinlik.Ad.Length == aranan.Length" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (==): Tam ve harf duyarlı eşleşme arar, kısmi kelimeleri bulamaz.", "Yanlış Seçenek Açıklaması (StartsWith): Yalnızca sabit bir harfle başlayanları kontrol eder, arama kutusu metnini kullanmaz.", "Yanlış Seçenek Açıklaması (Length): İçerik karşılaştırması yapmaz, yalnızca karakter sayılarını kıyaslar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 6,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "C# dilinde iki DateTime değerinin farkı alındığında (Tarih - DateTime.Today) elde edilen TimeSpan nesnesinden tam gün sayısını almak için hangi özellik kullanılır?",
                    SikA = ".Days",
                    SikB = ".Year",
                    SikC = ".Month",
                    SikD = ".DayOfWeek",
                    Secenekler = new[] { "A) .Days", "B) .Year", "C) .Month", "D) .DayOfWeek" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (.Year): TimeSpan yapısında takvim yılı özelliği bulunmaz.", "Yanlış Seçenek Açıklaması (.Month): Zaman aralığı nesnesinde ay özelliği yoktur.", "Yanlış Seçenek Açıklaması (.DayOfWeek): DateTime yapısına aittir, haftanın gün adını döndürür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 7,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView içindeki \"Kalan Gün\" sütununa tıklandığında değerlerin alfabetik (10, 2, 5) değil sayısal (2, 5, 10) sıralanması için hangi ayar yapılır?",
                    SikA = "colKalanGun.ValueType = typeof(int);",
                    SikB = "colKalanGun.SortMode = DataGridViewColumnSortMode.NotSortable;",
                    SikC = "colKalanGun.ReadOnly = true;",
                    SikD = "colKalanGun.Visible = true;",
                    Secenekler = new[] { "A) colKalanGun.ValueType = typeof(int);", "B) colKalanGun.SortMode = DataGridViewColumnSortMode.NotSortable;", "C) colKalanGun.ReadOnly = true;", "D) colKalanGun.Visible = true;" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (NotSortable): Sütunun sıralanmasını tamamen kapatır.", "Yanlış Seçenek Açıklaması (ReadOnly): Hücre düzenlemeyi kapatır, veri tipini değiştirmez.", "Yanlış Seçenek Açıklaması (Visible): Görünürlüğü kontrol eder, sıralama türünü etkilemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 8,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Kullanıcıdan alınan string girdiyi tam sayıya çevirirken hatalı formatta programın çökmesini engellemek için hangi kalıp kullanılmalıdır?",
                    SikA = "int.Parse(txtSayi.Text)",
                    SikB = "if (int.TryParse(txtSayi.Text, out int sonuc)) { ... }",
                    SikC = "(int)txtSayi.Text",
                    SikD = "Convert.ToInt32(txtSayi.Text)",
                    Secenekler = new[] { "A) int.Parse(txtSayi.Text)", "B) if (int.TryParse(txtSayi.Text, out int sonuc)) { ... }", "C) (int)txtSayi.Text", "D) Convert.ToInt32(txtSayi.Text)" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (int.Parse): Sayı olmayan karakterlerde FormatException fırlatarak uygulamayı durdurur.", "Yanlış Seçenek Açıklaması ((int)): string tipi açık tür dönüşümüyle doğrudan int yapılamaz, derleme hatası verir.", "Yanlış Seçenek Açıklaması (Convert.ToInt32): Geçersiz metin girildiğinde istisna fırlatır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 9,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "İkincil bir diyalog formunu bellek sızıntısı bırakmadan açıp kullanıcının \"Kaydet\" (DialogResult.OK) onayı verip vermediğini kontrol eden en temiz yapı hangisidir?",
                    SikA = "using (FrmEkle frm = new FrmEkle(depo)) { if (frm.ShowDialog(this) == DialogResult.OK) { ... } }",
                    SikB = "new FrmEkle(depo).Show();",
                    SikC = "FrmEkle.ShowDialog();",
                    SikD = "Application.Run(new FrmEkle(depo));",
                    Secenekler = new[] { "A) using (FrmEkle frm = new FrmEkle(depo)) { if (frm.ShowDialog(this) == DialogResult.OK) { ... } }", "B) new FrmEkle(depo).Show();", "C) FrmEkle.ShowDialog();", "D) Application.Run(new FrmEkle(depo));" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Show): Modsuz açar ve kullanıcının formu kapatmasını beklemeden sonraki satıra geçer.", "Yanlış Seçenek Açıklaması (Statik çağrı): ShowDialog örnek metodudur, sınıf adı üzerinden doğrudan çağrılamaz.", "Yanlış Seçenek Açıklaması (Application.Run): Uygulama giriş noktasında ana döngüyü başlatmak için kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 10,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Bir form üzerinde kullanıcı hatalı veri girdiğinde ilgili kontrolün yanında kırmızı uyarı simgesi göstermek için hangi Windows Forms bileşeni kullanılır?",
                    SikA = "ErrorProvider",
                    SikB = "ToolTip",
                    SikC = "StatusStrip",
                    SikD = "Timer",
                    Secenekler = new[] { "A) ErrorProvider", "B) ToolTip", "C) StatusStrip", "D) Timer" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ToolTip): Fare üzerine gelince ipucu metni gösterir, doğrulama hata simgesi üretmez.", "Yanlış Seçenek Açıklaması (StatusStrip): Formun alt kenarındaki durum çubuğudur.", "Yanlış Seçenek Açıklaması (Timer): Zamanlayıcı bileşenidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 11,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "ComboBox kontrolünde kullanıcının yalnızca listedeki seçeneklerden birini seçebilmesini ve klavyeden rastgele metin yazamamasını sağlayan özellik ayarı hangisidir?",
                    SikA = "DropDownStyle = ComboBoxStyle.DropDownList",
                    SikB = "DropDownStyle = ComboBoxStyle.Simple",
                    SikC = "Sorted = true",
                    SikD = "Enabled = false",
                    Secenekler = new[] { "A) DropDownStyle = ComboBoxStyle.DropDownList", "B) DropDownStyle = ComboBoxStyle.Simple", "C) Sorted = true", "D) Enabled = false" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Simple): Liste her zaman açık görünür ve kullanıcı metin kutusuna serbest yazı yazabilir.", "Yanlış Seçenek Açıklaması (Sorted): Öğeleri alfabetik sıralar, metin girişini engellemez.", "Yanlış Seçenek Açıklaması (Enabled = false): Kontrolü tamamen kilitler, kullanıcı listeden seçim bile yapamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 12,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Var olan bir nesneyi düzenleme formunda güncelledikten sonra ana formda neden listeye yeniden Add() yapılmadan tablo güncellenebilir?",
                    SikA = "C# sınıfları referans tipidir; düzenleme formundaki değişken ile depodaki nesne bellekte aynı adresi gösterir.",
                    SikB = "DataGridView nesneleri otomatik kopyalar.",
                    SikC = "List<T> her saniye tüm nesneleri silip yeniden oluşturur.",
                    SikD = "Sınıflar değer tipi (value type) olduğu için otomatik senkronize olur.",
                    Secenekler = new[] { "A) C# sınıfları referans tipidir; düzenleme formundaki değişken ile depodaki nesne bellekte aynı adresi gösterir.", "B) DataGridView nesneleri otomatik kopyalar.", "C) List<T> her saniye tüm nesneleri silip yeniden oluşturur.", "D) Sınıflar değer tipi (value type) olduğu için otomatik senkronize olur." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Otomatik kopyalama): Izgara otomatik güncelleme yapmaz, IzgarayiDoldur() çağrıldığında güncel referansı okur.", "Yanlış Seçenek Açıklaması (Yeniden oluşturma): List<T> nesneleri silip yeniden üretmez.", "Yanlış Seçenek Açıklaması (Değer tipi): Sınıflar değer tipi değil referans tipidir; değer tipi olsaydı asıl nesne değişmezdi." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 13,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Düzenleme formunda kontrollerin TextChanged olayında doğrudan asıl nesnenin özelliklerini değiştirmenin sakıncası nedir?",
                    SikA = "Kullanıcı \"İptal\" düğmesine bassa bile asıl nesnedeki veriler çoktan değişmiş olur ve doğrulama kuralları atlatılır.",
                    SikB = "TextChanged olayı yalnızca form kapanırken çalışır.",
                    SikC = "Derleyici hata vererek projeyi derlemez.",
                    SikD = "Nesne otomatik olarak silinir.",
                    Secenekler = new[] { "A) Kullanıcı \"İptal\" düğmesine bassa bile asıl nesnedeki veriler çoktan değişmiş olur ve doğrulama kuralları atlatılır.", "B) TextChanged olayı yalnızca form kapanırken çalışır.", "C) Derleyici hata vererek projeyi derlemez.", "D) Nesne otomatik olarak silinir." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kapanış): TextChanged metin kutusundaki her karakter değişiminde anında tetiklenir.", "Yanlış Seçenek Açıklaması (Derleyici hatası): Kod derlenir ancak mantıksal veri tutarlılığı bozulur.", "Yanlış Seçenek Açıklaması (Silinme): Özelliğe atama yapmak nesneyi listeden silmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 14,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView kontrolünde satıra çift tıklama olayında (CellDoubleClick) kullanıcının veri satırı yerine sütun başlığına tıkladığını anlayıp işlemi durdurmak için hangi kontrol yazılır?",
                    SikA = "if (e.RowIndex < 0) return;",
                    SikB = "if (e.ColumnIndex == 0) return;",
                    SikC = "if (dgv.Rows.Count == 1) return;",
                    SikD = "if (e == null) return;",
                    Secenekler = new[] { "A) if (e.RowIndex < 0) return;", "B) if (e.ColumnIndex == 0) return;", "C) if (dgv.Rows.Count == 1) return;", "D) if (e == null) return;" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ColumnIndex == 0): İlk veri sütununa tıklamayı engeller, sütun başlığı satırını ayırt etmez.", "Yanlış Seçenek Açıklaması (Rows.Count == 1): Tabloda tek kayıt varken çift tıklamayı bozar.", "Yanlış Seçenek Açıklaması (e == null): Olay argümanı her zaman doludur, başlık satırında RowIndex değeri -1 gelir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 15,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Aynı sınıf içerisinde farklı parametre listelerine sahip birden fazla yapıcı metot (Constructor) tanımlanmasına ne ad verilir?",
                    SikA = "Aşırı Yükleme (Constructor Overloading)",
                    SikB = "Kalıtım (Inheritance)",
                    SikC = "Soyutlama (Abstraction)",
                    SikD = "Geçersiz Kılma (Overriding)",
                    Secenekler = new[] { "A) Aşırı Yükleme (Constructor Overloading)", "B) Kalıtım (Inheritance)", "C) Soyutlama (Abstraction)", "D) Geçersiz Kılma (Overriding)" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Inheritance): Bir sınıfın başka bir üst sınıftan türetilmesidir.", "Yanlış Seçenek Açıklaması (Abstraction): Karmaşık uygulama detaylarını gizleme ilkesidir.", "Yanlış Seçenek Açıklaması (Overriding): Üst sınıftaki virtual metodun alt sınıfta yeniden yazılmasıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 16,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Yapıcı metot içinde parametre adı ile sınıf alanının adı aynı olduğunda sınıf alanını belirtmek için hangi anahtar sözcük kullanılır?",
                    SikA = "this",
                    SikB = "base",
                    SikC = "static",
                    SikD = "out",
                    Secenekler = new[] { "A) this", "B) base", "C) static", "D) out" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (base): Mevcut sınıfı değil kalıtım alınan ata sınıfı temsil eder.", "Yanlış Seçenek Açıklaması (static): Nesne örneğini değil sınıf düzeyini ifade eder.", "Yanlış Seçenek Açıklaması (out): Metot parametrelerinde çıkış değeri döndürmek için kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 17,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Aşağıdaki kod parçasında yaklasan değişkeninin değeri kaç olur? List<int> kalanGunler = new List<int> { -3, 0, 4, 7, 12 }; int yaklasan = 0; foreach (int gun in kalanGunler) if (gun >= 0 && gun <= 7) yaklasan++;",
                    SikA = "3",
                    SikB = "4",
                    SikC = "2",
                    SikD = "5",
                    Secenekler = new[] { "A) 3", "B) 4", "C) 2", "D) 5" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (4): -3 değeri 0'dan küçük olduğu için geçmiş tarihtir ve koşula uymaz (0, 4 ve 7 sayılır).", "Yanlış Seçenek Açıklaması (2): >= 0 ve <= 7 sınırları dahil olduğu için 0 ve 7 de sayaca eklenir.", "Yanlış Seçenek Açıklaması (5): 12 sayısı 7'den büyük olduğu için koşul dışındadır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 18,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Kullanıcıya \"Bu kaydı silmek istiyor musunuz?\" sorusunu Evet/Hayır düğmeleriyle sorup yalnızca Evet yanıtında silme yapan koşul hangisidir?",
                    SikA = "if (MessageBox.Show(\"Silinsin mi?\", \"Onay\", MessageBoxButtons.YesNo) == DialogResult.Yes)",
                    SikB = "if (MessageBox.Show(\"Silinsin mi?\") == DialogResult.Yes)",
                    SikC = "if (MessageBox.Show(\"Silinsin mi?\", \"Onay\", MessageBoxButtons.OKOnly) == DialogResult.Yes)",
                    SikD = "if (DialogResult.Yes == true)",
                    Secenekler = new[] { "A) if (MessageBox.Show(\"Silinsin mi?\", \"Onay\", MessageBoxButtons.YesNo) == DialogResult.Yes)", "B) if (MessageBox.Show(\"Silinsin mi?\") == DialogResult.Yes)", "C) if (MessageBox.Show(\"Silinsin mi?\", \"Onay\", MessageBoxButtons.OKOnly) == DialogResult.Yes)", "D) if (DialogResult.Yes == true)" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tek parametreli Show): Varsayılan olarak yalnızca Tamam (OK) düğmesi gösterir, Yes sonucu dönmez.", "Yanlış Seçenek Açıklaması (OKOnly): Yalnızca OK düğmesi sunduğu için koşul hiçbir zaman sağlanmaz.", "Yanlış Seçenek Açıklaması (DialogResult.Yes == true): Enum değeri bool ile doğrudan karşılaştırılamaz, derleme hatası verir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 19,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Tarih.ToString(\"dd.MM.yyyy\") formatında ay bilgisinin büyük MM ile yazılmasının nedeni nedir?",
                    SikA = "Küçük mm dakika bilgisini, büyük MM ise ay bilgisini temsil ettiği için",
                    SikB = "Küçük harf kullanıldığında derleme hatası verdiği için",
                    SikC = "Yalnızca İngilizce tarihlerde çalıştığı için",
                    SikD = "Haftanın gün adını yazdırmak için",
                    Secenekler = new[] { "A) Küçük mm dakika bilgisini, büyük MM ise ay bilgisini temsil ettiği için", "B) Küçük harf kullanıldığında derleme hatası verdiği için", "C) Yalnızca İngilizce tarihlerde çalıştığı için", "D) Haftanın gün adını yazdırmak için" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Derleme hatası): Derleme hatası vermez ancak ay yerine saatin dakikasını ekrana basar.", "Yanlış Seçenek Açıklaması (İngilizce tarih): Tüm kültür ayarlarında MM ay, mm dakika anlamındadır.", "Yanlış Seçenek Açıklaması (Gün adı): Gün adı için dddd formatı kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 20,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView üzerinde kullanıcı satır seçimini değiştirdiğinde \"Sil\" ve \"Düzenle\" düğmelerini aktif veya pasif hale getiren kod hangi olayda yazılmalıdır?",
                    SikA = "SelectionChanged",
                    SikB = "ColumnAdded",
                    SikC = "Resize",
                    SikD = "Leave",
                    Secenekler = new[] { "A) SelectionChanged", "B) ColumnAdded", "C) Resize", "D) Leave" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ColumnAdded): Yalnızca tabloya yeni sütun eklendiğinde bir kez çalışır.", "Yanlış Seçenek Açıklaması (Resize): Kontrolün pencere boyutu değiştiğinde tetiklenir.", "Yanlış Seçenek Açıklaması (Leave): Kullanıcı odağı tablodan başka kontrole taşıdığında çalışır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 21,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "C# dilinde bir metottan aynı anda birden fazla değer döndürmek veya dönüş değerine ek olarak bir değişkeni doldurmak için hangi parametre belirleyicisi kullanılır?",
                    SikA = "out veya ref",
                    SikB = "const",
                    SikC = "sealed",
                    SikD = "virtual",
                    Secenekler = new[] { "A) out veya ref", "B) const", "C) sealed", "D) virtual" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (const): Derleme zamanı sabitleri tanımlamak için kullanılır.", "Yanlış Seçenek Açıklaması (sealed): Sınıfın kalıtım almasını engeller.", "Yanlış Seçenek Açıklaması (virtual): Metotların alt sınıflarda geçersiz kılınabilmesini sağlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 22,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Nesne tabanlı programlamada bir sınıfın başka bir sınıftan miras alması için C# dilinde hangi operatör kullanılır?",
                    SikA = ": (iki nokta üst üste)",
                    SikB = "extends",
                    SikC = "inherits",
                    SikD = "::",
                    Secenekler = new[] { "A) : (iki nokta üst üste)", "B) extends", "C) inherits", "D) ::" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (extends): Java diline ait kalıtım anahtar sözcüğüdür, C#'ta geçersizdir.", "Yanlış Seçenek Açıklaması (inherits): Visual Basic sözdizimine aittir.", "Yanlış Seçenek Açıklaması (::): Ad alanı takma adı niteleyicisidir, kalıtım belirtmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 23,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Üst sınıfta virtual olarak işaretlenmiş bir metodun alt sınıfta farklı bir davranışla yeniden yazılması için hangi anahtar sözcük kullanılır?",
                    SikA = "override",
                    SikB = "new",
                    SikC = "static",
                    SikD = "readonly",
                    Secenekler = new[] { "A) override", "B) new", "C) static", "D) readonly" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (new): Üst sınıf metodunu geçersiz kılmaz, yalnızca gizler (method hiding) ve çok biçimliliği bozar.", "Yanlış Seçenek Açıklaması (static): Statik metotlar geçersiz kılınamaz.", "Yanlış Seçenek Açıklaması (readonly): Yalnızca alanlara uygulanır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 24,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "List<Etkinlik> koleksiyonunda belirli bir koşula uyan tüm elemanları yeni bir liste olarak döndüren LINQ uzantı metodu hangisidir?",
                    SikA = "Where(...).ToList()",
                    SikB = "Any()",
                    SikC = "Count()",
                    SikD = "Clear()",
                    Secenekler = new[] { "A) Where(...).ToList()", "B) Any()", "C) Count()", "D) Clear()" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Any): Eleman listesi değil, koşula uyan en az bir kayıt olup olmadığını bool olarak döndürür.", "Yanlış Seçenek Açıklaması (Count): Eşleşen kayıtların adedini tam sayı olarak verir.", "Yanlış Seçenek Açıklaması (Clear): Koleksiyonu temizler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 25,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Aşağıdaki kodda sonuc değişkeninin değeri nedir? string kod = \" a-102 \"; string sonuc = kod.Trim().ToUpper();",
                    SikA = "\"A-102\"",
                    SikB = "\" A-102 \"",
                    SikC = "\"a-102\"",
                    SikD = "\"A102\"",
                    Secenekler = new[] { "A) \"A-102\"", "B) \" A-102 \"", "C) \"a-102\"", "D) \"A102\"" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Boşluklu): Trim() metodu baştaki ve sondaki boşlukları temizlemiştir.", "Yanlış Seçenek Açıklaması (Küçük harf): ToUpper() küçük 'a' harfini büyük 'A' harfine dönüştürmüştür.", "Yanlış Seçenek Açıklaması (Tiresiz): Trim ve ToUpper metin ortasındaki tire (-) karakterini silmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 26,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "NumericUpDown kontrolünden alınan nudKontenjan.Value değeri decimal tipindedir. Bunu int tipindeki bir özelliğe atamak için ne yapılmalıdır?",
                    SikA = "(int)nudKontenjan.Value şeklinde açık tür dönüşümü (cast)",
                    SikB = "int.Parse(nudKontenjan.Value)",
                    SikC = "Doğrudan dönüşümsüz atama",
                    SikD = "nudKontenjan.Text.Length",
                    Secenekler = new[] { "A) (int)nudKontenjan.Value şeklinde açık tür dönüşümü (cast)", "B) int.Parse(nudKontenjan.Value)", "C) Doğrudan dönüşümsüz atama", "D) nudKontenjan.Text.Length" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (int.Parse): int.Parse yalnızca string parametre kabul eder, decimal kabul etmez.", "Yanlış Seçenek Açıklaması (Dönüşümsüz): decimal'dan int'e veri kaybı ihtimali nedeniyle örtük dönüşüm yoktur, derleyici hata verir.", "Yanlış Seçenek Açıklaması (Text.Length): Sayısal değeri değil metnin basamak uzunluğunu verir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 27,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Bir sınıfta tanımlanan readonly bir alana değer ne zaman atanabilir?",
                    SikA = "Yalnızca alanın tanımlandığı satırda veya sınıfın yapıcı metodunda (Constructor)",
                    SikB = "Programın çalışma süresi boyunca tüm metotlarda",
                    SikC = "Sadece statik metotların içinde",
                    SikD = "Hiçbir zaman değer atanamaz",
                    Secenekler = new[] { "A) Yalnızca alanın tanımlandığı satırda veya sınıfın yapıcı metodunda (Constructor)", "B) Programın çalışma süresi boyunca tüm metotlarda", "C) Sadece statik metotların içinde", "D) Hiçbir zaman değer atanamaz" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tüm metotlar): Yapıcı metot tamamlandıktan sonra readonly alana yeniden atama yapılamaz.", "Yanlış Seçenek Açıklaması (Statik metot): Örnek (instance) readonly alanlarına statik metot içinden atama yapılamaz.", "Yanlış Seçenek Açıklaması (Hiçbir zaman): İlk değer ataması tanım anında veya yapıcı metotta serbesttir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 28,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "DataGridView kontrolünde kullanıcının hücrelere çift tıklayarak doğrudan metin düzenlemesini kapatmak ve tıklanınca tüm satırın seçilmesini sağlamak için hangi ayarlar kullanılır?",
                    SikA = "ReadOnly = true ve SelectionMode = DataGridViewSelectionMode.FullRowSelect",
                    SikB = "Enabled = false",
                    SikC = "MultiSelect = true",
                    SikD = "AllowUserToAddRows = true",
                    Secenekler = new[] { "A) ReadOnly = true ve SelectionMode = DataGridViewSelectionMode.FullRowSelect", "B) Enabled = false", "C) MultiSelect = true", "D) AllowUserToAddRows = true" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Enabled = false): Tabloyu tamamen dondurur, satır seçimini ve kaydırmayı engeller.", "Yanlış Seçenek Açıklaması (MultiSelect): Birden çok satır seçilmesine izin verir, hücre düzenlemeyi kapatmaz.", "Yanlış Seçenek Açıklaması (AllowUserToAddRows): Tablonun altına yeni boş giriş satırı ekler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 29,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "C# dilinde bir dizinin veya listenin elemanlarını belirli bir kurala göre sıralamak için kendi karşılaştırma mantığımızı geçebileceğimiz metot hangisidir?",
                    SikA = "liste.Sort((a, b) => a.Tarih.CompareTo(b.Tarih))",
                    SikB = "liste.Clear()",
                    SikC = "liste.Contains(a)",
                    SikD = "liste.IndexOf(a)",
                    Secenekler = new[] { "A) liste.Sort((a, b) => a.Tarih.CompareTo(b.Tarih))", "B) liste.Clear()", "C) liste.Contains(a)", "D) liste.IndexOf(a)" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Clear): Sıralama yapmaz, listeyi boşaltır.", "Yanlış Seçenek Açıklaması (Contains): Elemanın listede olup olmadığını arar.", "Yanlış Seçenek Açıklaması (IndexOf): Elemanın indeks numarasını döndürür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 30,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Bir form üzerindeki tüm metin kutularını döngüyle bulup temizlemek için foreach (Control ctrl in this.Controls) içinde hangi tür kontrolü yapılır?",
                    SikA = "if (ctrl is TextBox txt) txt.Clear();",
                    SikB = "if (ctrl == TextBox) ctrl.Clear();",
                    SikC = "if (ctrl.Name == \"TextBox\") ctrl.Hide();",
                    SikD = "if (ctrl is Button) ctrl.Close();",
                    Secenekler = new[] { "A) if (ctrl is TextBox txt) txt.Clear();", "B) if (ctrl == TextBox) ctrl.Clear();", "C) if (ctrl.Name == \"TextBox\") ctrl.Hide();", "D) if (ctrl is Button) ctrl.Close();" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (== TextBox): Sınıf adı doğrudan == operatörüyle nesne örneğiyle karşılaştırılamaz, is operatörü gerekir.", "Yanlış Seçenek Açıklaması (Name == \"TextBox\"): Kontrollerin özel adları farklıdır (txtAd vb.) ve Hide() metni temizlemez.", "Yanlış Seçenek Açıklaması (Button): Düğmeleri hedefler ve Control sınıfında Close() metodu yoktur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 31,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "C# dilinde try - catch - finally yapısında finally bloğu ne zaman çalışır?",
                    SikA = "Hata oluşsa da oluşmasa da her durumda çalışır",
                    SikB = "Yalnızca catch bloğu çalıştığında çalışır",
                    SikC = "Yalnızca hiç hata oluşmadığında çalışır",
                    SikD = "Sadece uygulama kapanırken çalışır",
                    Secenekler = new[] { "A) Hata oluşsa da oluşmasa da her durumda çalışır", "B) Yalnızca catch bloğu çalıştığında çalışır", "C) Yalnızca hiç hata oluşmadığında çalışır", "D) Sadece uygulama kapanırken çalışır" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sadece catch): Hata olmadığında da dosya veya veritabanı bağlantısını kapatmak için çalışır.", "Yanlış Seçenek Açıklaması (Sadece hatasız): İstisna fırlatıldığında bile kaynak temizliği için mutlaka yürütülür.", "Yanlış Seçenek Açıklaması (Uygulama kapanışı): try bloğu tamamlandığı anda çalışır, program sonunu beklemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 32,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Bir formda AcceptButton özelliğine \"Kaydet\" düğmesi, CancelButton özelliğine \"İptal\" düğmesi atandığında kullanıcıya nasıl bir kolaylık sağlanır?",
                    SikA = "Enter tuşuna basıldığında Kaydet, Esc tuşuna basıldığında İptal düğmesinin Click olayı otomatik tetiklenir.",
                    SikB = "Düğmelerin renkleri otomatik olarak yeşil ve kırmızı olur.",
                    SikC = "Form kapatılamaz hale gelir.",
                    SikD = "Düğmeler formun en üstüne taşınır.",
                    Secenekler = new[] { "A) Enter tuşuna basıldığında Kaydet, Esc tuşuna basıldığında İptal düğmesinin Click olayı otomatik tetiklenir.", "B) Düğmelerin renkleri otomatik olarak yeşil ve kırmızı olur.", "C) Form kapatılamaz hale gelir.", "D) Düğmeler formun en üstüne taşınır." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Renk): AcceptButton ve CancelButton görsel arka plan rengini değiştirmez.", "Yanlış Seçenek Açıklaması (Kapatılamaz): Formun kapanmasını engellemez, klavye kısayol erişilebilirliği sağlar.", "Yanlış Seçenek Açıklaması (Konum): Kontrollerin form üzerindeki yerleşim koordinatlarını değiştirmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 33,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "C# dilinde ?. (Null-Conditional) operatörünün (örneğin SeciliEtkinlik()?.Ad) kullanım amacı nedir?",
                    SikA = "Nesne null ise NullReferenceException fırlatmak yerine ifadenin sonucunu güvenli biçimde null döndürmek",
                    SikB = "Nesneyi otomatik olarak new ile oluşturmak",
                    SikC = "Metni büyük harfe çevirmek",
                    SikD = "Döngüyü sonlandırmak",
                    Secenekler = new[] { "A) Nesne null ise NullReferenceException fırlatmak yerine ifadenin sonucunu güvenli biçimde null döndürmek", "B) Nesneyi otomatik olarak new ile oluşturmak", "C) Metni büyük harfe çevirmek", "D) Döngüyü sonlandırmak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (new): Nesne örneği üretmez, null kontrolünü kısaltır.", "Yanlış Seçenek Açıklaması (ToUpper): Metin biçimlendirme operatörü değildir.", "Yanlış Seçenek Açıklaması (Döngü): Döngü kontrol deyimi değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 34,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "List<Etkinlik> içindeki kayıtları belirli bir koşula göre tek satırda silmek için kullanılan metot hangisidir?",
                    SikA = "etkinlikler.RemoveAll(e => e.KalanGun() < 0);",
                    SikB = "etkinlikler.RemoveAt(0);",
                    SikC = "etkinlikler.AddRange(...);",
                    SikD = "etkinlikler.Find(...);",
                    Secenekler = new[] { "A) etkinlikler.RemoveAll(e => e.KalanGun() < 0);", "B) etkinlikler.RemoveAt(0);", "C) etkinlikler.AddRange(...);", "D) etkinlikler.Find(...);" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (RemoveAt): Koşula göre değil yalnızca belirtilen sabit indeksteki tek elemanı siler.", "Yanlış Seçenek Açıklaması (AddRange): Eleman silmez, koleksiyon ekler.", "Yanlış Seçenek Açıklaması (Find): Koşula uyan ilk elemanı bulup döndürür, listeden çıkarmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 35,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Bir TextBox kontrolüne yalnızca rakam ve geri silme (Backspace) tuşlarının girilmesine izin vermek için hangi olayda e.Handled = true; kullanılır?",
                    SikA = "KeyPress",
                    SikB = "MouseClick",
                    SikC = "FormClosed",
                    SikD = "Paint",
                    Secenekler = new[] { "A) KeyPress", "B) MouseClick", "C) FormClosed", "D) Paint" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (MouseClick): Fare tıklamasıyla ilgilidir, karakter tuş vuruşunu filtrelemez.", "Yanlış Seçenek Açıklaması (FormClosed): Pencere kapandıktan sonra çalışır.", "Yanlış Seçenek Açıklaması (Paint): Kontrolün ekrana çizim döngüsüdür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 36,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "C# dilinde const ile readonly sabitleri arasındaki temel fark nedir?",
                    SikA = "const değeri derleme zamanında (compile-time) bilinmelidir; readonly değeri çalışma zamanında yapıcı metot içinde atanabilir.",
                    SikB = "const yalnızca sınıflarda, readonly yalnızca formlarda kullanılır.",
                    SikC = "readonly değeri program boyunca istenildiği kadar değiştirilebilir.",
                    SikD = "Aralarında hiçbir fark yoktur.",
                    Secenekler = new[] { "A) const değeri derleme zamanında (compile-time) bilinmelidir; readonly değeri çalışma zamanında yapıcı metot içinde atanabilir.", "B) const yalnızca sınıflarda, readonly yalnızca formlarda kullanılır.", "C) readonly değeri program boyunca istenildiği kadar değiştirilebilir.", "D) Aralarında hiçbir fark yoktur." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Kullanım yeri): Her ikisi de tüm C# sınıflarında kullanılabilir.", "Yanlış Seçenek Açıklaması (Değiştirilebilirlik): readonly yapıcı metot bittikten sonra değiştirilemez.", "Yanlış Seçenek Açıklaması (Fark yok): const örtük olarak static'tir ve dinamik nesne örneği alamaz, readonly alabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 37,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "İki sınıf arasında \"Sahip Olma (Has-A / Composition)\" ilişkisi kurmak ne anlama gelir?",
                    SikA = "Bir sınıfın başka bir sınıf türünden nesneyi veya listeyi kendi alanı olarak barındırması (örneğin EtkinlikDeposu'nun List<Etkinlik> tutması)",
                    SikB = "İki sınıfın aynı isimde olması",
                    SikC = "Bir sınıfın kendi kendini silmesi",
                    SikD = "Tüm sınıfların static yapılması",
                    Secenekler = new[] { "A) Bir sınıfın başka bir sınıf türünden nesneyi veya listeyi kendi alanı olarak barındırması (örneğin EtkinlikDeposu'nun List<Etkinlik> tutması)", "B) İki sınıfın aynı isimde olması", "C) Bir sınıfın kendi kendini silmesi", "D) Tüm sınıfların static yapılması" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Aynı isim): Aynı ad alanında aynı isimli iki sınıf tanımlanamaz.", "Yanlış Seçenek Açıklaması (Silme): Bileşim (Composition) nesneler arası yapısal sahipliktir.", "Yanlış Seçenek Açıklaması (Static): Static sınıflardan nesne örneği alınamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 38,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "FrmEtkinlikEkle formunda kullanıcı \"Kaydet\" düğmesine bastığında doğrulama başarılı olursa ana forma onay sinyali göndermek için formun hangi özelliğine DialogResult.OK atanır?",
                    SikA = "this.DialogResult = DialogResult.OK;",
                    SikB = "this.Text = \"OK\";",
                    SikC = "this.Tag = true;",
                    SikD = "this.Enabled = false;",
                    Secenekler = new[] { "A) this.DialogResult = DialogResult.OK;", "B) this.Text = \"OK\";", "C) this.Tag = true;", "D) this.Enabled = false;" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Text): Pencere başlığını değiştirir, ShowDialog() dönüş değerini etkilemez.", "Yanlış Seçenek Açıklaması (Tag): ShowDialog() çağrısının döndürdüğü standart DialogResult sonucunu belirlemez.", "Yanlış Seçenek Açıklaması (Enabled): Formu kapatmaz, yalnızca kontrolleri dondurur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 39,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "C# dilinde enum (numaralandırma) veri tipini kullanmanın temel avantajı nedir?",
                    SikA = "Sabit seçenekleri (örneğin Seminer, Atolye, Konferans) yazım hatalarına açık metinler yerine tip güvenli adlandırılmış sabitlerle yönetmek",
                    SikB = "Veritabanı bağlantı hızını artırmak",
                    SikC = "Sınırsız sayıda ondalıklı sayı saklamak",
                    SikD = "Form tasarımını otomatik oluşturmak",
                    Secenekler = new[] { "A) Sabit seçenekleri (örneğin Seminer, Atolye, Konferans) yazım hatalarına açık metinler yerine tip güvenli adlandırılmış sabitlerle yönetmek", "B) Veritabanı bağlantı hızını artırmak", "C) Sınırsız sayıda ondalıklı sayı saklamak", "D) Form tasarımını otomatik oluşturmak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Bağlantı hızı): enum derleme zamanı tip güvenliği sağlar, ağ hızını etkilemez.", "Yanlış Seçenek Açıklaması (Ondalıklı sayı): enum arka planda tam sayı sabitleri tutar.", "Yanlış Seçenek Açıklaması (Form tasarımı): Arayüz bileşeni üretmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 40,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "string.Join(\", \", etiketler) metodunun işlevi nedir?",
                    SikA = "Bir koleksiyon veya dizideki tüm elemanları aralarına virgül ve boşluk koyarak tek bir string haline getirir.",
                    SikB = "Bir metni kelimelerine ayırıp listeye dönüştürür.",
                    SikC = "Listedeki tekrar eden elemanları siler.",
                    SikD = "İki listeyi sayısal olarak toplar.",
                    Secenekler = new[] { "A) Bir koleksiyon veya dizideki tüm elemanları aralarına virgül ve boşluk koyarak tek bir string haline getirir.", "B) Bir metni kelimelerine ayırıp listeye dönüştürür.", "C) Listedeki tekrar eden elemanları siler.", "D) İki listeyi sayısal olarak toplar." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Parçalama): Parçalama işini Join değil Split() metodu yapar.", "Yanlış Seçenek Açıklaması (Tekilleştirme): Tekilleştirme için LINQ Distinct() metodu kullanılır.", "Yanlış Seçenek Açıklaması (Toplama): Aritmetik toplama için Sum() kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 41,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Bir List<Etkinlik> içinde belirli bir şartı sağlayan en az bir elemanın var olup olmadığını koleksiyonun tamamını saymadan en hızlı şekilde kontrol eden LINQ metodu hangisidir?",
                    SikA = "etkinlikler.Any(e => e.Salon == \"A-101\")",
                    SikB = "etkinlikler.Count(e => e.Salon == \"A-101\") > 0",
                    SikC = "etkinlikler.ToList()",
                    SikD = "etkinlikler.Reverse()",
                    Secenekler = new[] { "A) etkinlikler.Any(e => e.Salon == \"A-101\")", "B) etkinlikler.Count(e => e.Salon == \"A-101\") > 0", "C) etkinlikler.ToList()", "D) etkinlikler.Reverse()" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Count > 0): İlk eşleşmeyi bulsa bile listenin sonuna kadar tüm elemanları saymaya devam eder.", "Yanlış Seçenek Açıklaması (ToList): Koşul kontrolü yapmaz, yeni bir liste kopyası oluşturur.", "Yanlış Seçenek Açıklaması (Reverse): Koleksiyonu ters çevirir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 42,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Windows Forms uygulamasında uzun süren veya tekrarlı bir arka plan sayacını arayüzü dondurmadan belirli aralıklarla çalıştırmak için kullanılan bileşen hangisidir?",
                    SikA = "Timer (Tick olayı ile)",
                    SikB = "Thread.Sleep(10000)",
                    SikC = "while (true) { }",
                    SikD = "GroupBox",
                    Secenekler = new[] { "A) Timer (Tick olayı ile)", "B) Thread.Sleep(10000)", "C) while (true) { }", "D) GroupBox" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Thread.Sleep): Ana UI iş parçacığını (UI Thread) uyutarak formun kilitlenmesine yol açar.", "Yanlış Seçenek Açıklaması (while(true)): Sonsuz döngü arayüz mesaj kuyruğunu tıkar ve \"Yanıt Vermiyor\" hatasına neden olur.", "Yanlış Seçenek Açıklaması (GroupBox): Kontrolleri görsel olarak gruplayan kapsayıcı bileşendir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 43,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Bir sınıfta ToString() metodunu public override string ToString() şeklinde geçersiz kılmanın (override) Windows Forms kontrollerindeki faydası nedir?",
                    SikA = "Nesne doğrudan ListBox veya ComboBox içine eklendiğinde sınıf adı yerine anlamlı bir özet metnin görünmesini sağlamak",
                    SikB = "Nesneyi otomatik olarak veritabanına kaydetmek",
                    SikC = "Sınıfın bellekteki boyutunu sıfırlamak",
                    SikD = "Tüm özellikleri private yapmak",
                    Secenekler = new[] { "A) Nesne doğrudan ListBox veya ComboBox içine eklendiğinde sınıf adı yerine anlamlı bir özet metnin görünmesini sağlamak", "B) Nesneyi otomatik olarak veritabanına kaydetmek", "C) Sınıfın bellekteki boyutunu sıfırlamak", "D) Tüm özellikleri private yapmak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Veritabanı): ToString() metin gösterimi içindir, veritabanı işlemi yapmaz.", "Yanlış Seçenek Açıklaması (Bellek): Nesnenin bellek kaplamasını değiştirmez.", "Yanlış Seçenek Açıklaması (Erişim): Erişim belirleyicileri değiştirmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 44,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "C# dilinde ?? (Null-Coalescing) operatörü (örneğin string ad = gelenAd ?? \"İsimsiz\";) ne iş yapar?",
                    SikA = "Sol taraftaki ifade null ise sağ taraftaki varsayılan değeri atar; null değilse sol taraftaki değeri korur.",
                    SikB = "İki metni birbirine ekler.",
                    SikC = "Değişkeni her durumda null yapar.",
                    SikD = "Sayısal bölme işlemi gerçekleştirir.",
                    Secenekler = new[] { "A) Sol taraftaki ifade null ise sağ taraftaki varsayılan değeri atar; null değilse sol taraftaki değeri korur.", "B) İki metni birbirine ekler.", "C) Değişkeni her durumda null yapar.", "D) Sayısal bölme işlemi gerçekleştirir." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Birleştirme): Metin birleştirme + operatörüyle yapılır.", "Yanlış Seçenek Açıklaması (Null yapma): Null olan değere güvenli yedek değer sağlar.", "Yanlış Seçenek Açıklaması (Bölme): Aritmetik bir operatör değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 45,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "System.IO ad alanında bir metin dosyasının diskte var olup olmadığını kontrol eden statik metot hangisidir?",
                    SikA = "File.Exists(dosyaYolu)",
                    SikB = "File.ReadAllText(dosyaYolu)",
                    SikC = "File.Delete(dosyaYolu)",
                    SikD = "Directory.CreateDirectory(dosyaYolu)",
                    Secenekler = new[] { "A) File.Exists(dosyaYolu)", "B) File.ReadAllText(dosyaYolu)", "C) File.Delete(dosyaYolu)", "D) Directory.CreateDirectory(dosyaYolu)" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ReadAllText): Dosya yoksa FileNotFoundException hatası fırlatır, varlık kontrolü yapmaz.", "Yanlış Seçenek Açıklaması (Delete): Dosyayı diskten siler.", "Yanlış Seçenek Açıklaması (CreateDirectory): Dosya kontrolü yapmaz, yeni klasör oluşturur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 46,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Kullanıcıya bilgisayardan dosya seçtirmek için kullanılan standart Windows Forms iletişim bileşeni hangisidir?",
                    SikA = "OpenFileDialog",
                    SikB = "ColorDialog",
                    SikC = "FontDialog",
                    SikD = "PrintPreviewDialog",
                    Secenekler = new[] { "A) OpenFileDialog", "B) ColorDialog", "C) FontDialog", "D) PrintPreviewDialog" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ColorDialog): Renk paleti seçimi penceresi açar.", "Yanlış Seçenek Açıklaması (FontDialog): Yazı tipi ve boyutu seçimi içindir.", "Yanlış Seçenek Açıklaması (PrintPreviewDialog): Yazdırma önizleme ekranı açar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 47,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Bir sınıfın başka bir sınıftan kalıtım almasını engellemek için sınıf tanımının başına hangi anahtar sözcük eklenir?",
                    SikA = "sealed",
                    SikB = "abstract",
                    SikC = "partial",
                    SikD = "virtual",
                    Secenekler = new[] { "A) sealed", "B) abstract", "C) partial", "D) virtual" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (abstract): Tam tersine doğrudan örneklenemeyen ve mutlaka kalıtım alınması gereken soyut sınıf tanımlar.", "Yanlış Seçenek Açıklaması (partial): Sınıf kodunun birden fazla fiziksel dosyaya bölünebilmesini sağlar.", "Yanlış Seçenek Açıklaması (virtual): Sınıflara değil üye metot ve özelliklere uygulanır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 48,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "Form1.cs ve Form1.Designer.cs dosyalarının aynı sınıfı paylaşabilmesini sağlayan C# anahtar sözcüğü hangisidir?",
                    SikA = "partial",
                    SikB = "static",
                    SikC = "extern",
                    SikD = "unsafe",
                    Secenekler = new[] { "A) partial", "B) static", "C) extern", "D) unsafe" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (static): Form sınıfları nesne olarak örneklendiği için static olamaz.", "Yanlış Seçenek Açıklaması (extern): Harici derlenmiş kütüphane metotlarını bildirmek içindir.", "Yanlış Seçenek Açıklaması (unsafe): İşaretçi (pointer) kullanan yönetilmeyen kod blokları içindir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 49,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "C# dilinde DateTime nesnesine 14 gün eklemek için hangi metot kullanılır?",
                    SikA = "tarih.AddDays(14)",
                    SikB = "tarih.Days + 14",
                    SikC = "tarih.AddMonths(14)",
                    SikD = "tarih.AddHours(14)",
                    Secenekler = new[] { "A) tarih.AddDays(14)", "B) tarih.Days + 14", "C) tarih.AddMonths(14)", "D) tarih.AddHours(14)" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Days + 14): DateTime yapısının Day özelliği salt okunurdur ve toplama sonucu yeni bir DateTime üretmez.", "Yanlış Seçenek Açıklaması (AddMonths): 14 gün değil 14 ay ekler.", "Yanlış Seçenek Açıklaması (AddHours): 14 gün değil 14 saat ekler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 50,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Orta",
                    SoruMetni = "EtkinlikDeposu içindeki Ara(string aranan) metodunda kullanıcı arama kutusunu tamamen boş bıraktığında metodun nasıl davranması beklenir?",
                    SikA = "Tüm etkinliklerin listesini eksiksiz döndürmesi",
                    SikB = "Hata fırlatarak uygulamayı kapatması",
                    SikC = "Depodaki tüm etkinlikleri silmesi",
                    SikD = "Her zaman boş liste (0 kayıt) döndürmesi",
                    Secenekler = new[] { "A) Tüm etkinliklerin listesini eksiksiz döndürmesi", "B) Hata fırlatarak uygulamayı kapatması", "C) Depodaki tüm etkinlikleri silmesi", "D) Her zaman boş liste (0 kayıt) döndürmesi" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Hata): Boş arama metni geçerli bir kullanıcı durumudur, istisna fırlatılmamalıdır.", "Yanlış Seçenek Açıklaması (Silme): Arama metodu salt okunur filtreleme yapar, veri silmez.", "Yanlış Seçenek Açıklaması (Boş liste): Filtre kaldırıldığında kullanıcının tüm kayıtları yeniden görebilmesi gerekir." }
                }
            };
        }
    }
}

namespace KademeliEgitimPlatformu.Services.SoruHavuzu
{
    public static class ZorSorular
    {
        public static List<HavuzSoruKaydi> TumSorulariGetir()
        {
            return new List<HavuzSoruKaydi>
            {
                new HavuzSoruKaydi
                {
                    SoruNo = 1,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "EtkinlikDeposu sınıfında TumunuGetir() metodunun içteki etkinlikler listesini doğrudan döndürmek yerine return new List<Etkinlik>(etkinlikler); yazmasının kritik güvenlik/mimari sebebi nedir?",
                    SikA = "Dış sınıfların döndürülen liste üzerinde .Clear() veya .Add() çağırarak deponun iç kapsüllenmiş koleksiyonunu bozmasını engellemek",
                    SikB = "Listenin yalnızca ilk elemanını döndürmek",
                    SikC = "Bellek tüketimini sıfıra indirmek",
                    SikD = "Nesneleri değer tipine dönüştürmek",
                    Secenekler = new[] { "A) Dış sınıfların döndürülen liste üzerinde .Clear() veya .Add() çağırarak deponun iç kapsüllenmiş koleksiyonunu bozmasını engellemek", "B) Listenin yalnızca ilk elemanını döndürmek", "C) Bellek tüketimini sıfıra indirmek", "D) Nesneleri değer tipine dönüştürmek" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İlk eleman): Kopya kurucusu tüm elemanları yeni listeye aktarır, tek eleman döndürmez.", "Yanlış Seçenek Açıklaması (Bellek): Yeni bir liste kabuğu oluşturduğu için bellek tüketimini sıfırlamaz, kapsüllemeyi korur.", "Yanlış Seçenek Açıklaması (Değer tipi): Liste içindeki Etkinlik referansları yine referans tipidir, yalnızca liste kapsayıcısı kopyalanır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 2,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Aşağıdaki kodda foreach döngüsü çalışırken koleksiyondan eleman silmeye çalışıldığında hangi çalışma zamanı istisnası (Exception) fırlatılır? foreach (Etkinlik e in etkinlikler) { if (e.KalanGun() < 0) etkinlikler.Remove(e); }",
                    SikA = "InvalidOperationException (Collection was modified; enumeration operation may not execute)",
                    SikB = "DivideByZeroException",
                    SikC = "FileNotFoundException",
                    SikD = "StackOverflowException",
                    Secenekler = new[] { "A) InvalidOperationException (Collection was modified; enumeration operation may not execute)", "B) DivideByZeroException", "C) FileNotFoundException", "D) StackOverflowException" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DivideByZero): Sıfıra bölme hatasıdır, koleksiyon yinelemesiyle ilgisi yoktur.", "Yanlış Seçenek Açıklaması (FileNotFound): Diskteki dosya erişim hatalarında oluşur.", "Yanlış Seçenek Açıklaması (StackOverflow): Sonsuz özyinelemeli (recursive) metot çağrılarında meydana gelir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 3,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Etkinlik sınıfında Tarih özelliği DateTimePicker'dan gelen saat bilgisini de içeriyorsa (örneğin 14:30), (Tarih.Date - DateTime.Today).Days yerine (Tarih - DateTime.Now).Days yazıldığında ortaya çıkan mantık hatası nedir?",
                    SikA = "Yarınki bir etkinlik 24 saatten az kaldığı için fark 0 gün (bugünmüş gibi) hesaplanır.",
                    SikB = "Derleyici sözdizimi hatası verir.",
                    SikC = "Tarih farkı her zaman negatif çıkar.",
                    SikD = "TimeSpan nesnesi null döner.",
                    Secenekler = new[] { "A) Yarınki bir etkinlik 24 saatten az kaldığı için fark 0 gün (bugünmüş gibi) hesaplanır.", "B) Derleyici sözdizimi hatası verir.", "C) Tarih farkı her zaman negatif çıkar.", "D) TimeSpan nesnesi null döner." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Derleyici hatası): Kod sorunsuz derlenir ancak saat kesri yüzünden tam gün yuvarlama hatası üretir.", "Yanlış Seçenek Açıklaması (Negatif): Gelecek tarih için fark pozitiftir ancak 0.8 gün gibi değerlerin .Days kısmı 0 olarak kesilir.", "Yanlış Seçenek Açıklaması (Null): TimeSpan bir değer tipidir (struct), hiçbir zaman null olamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 4,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Windows Forms uygulamasında public event Action VeriDegisti; olayını tetiklerken VeriDegisti(); yerine VeriDegisti?.Invoke(); yazılmasının nedeni nedir?",
                    SikA = "Olaya henüz hiçbir abone (subscriber) bağlanmamışsa NullReferenceException oluşmasını önlemek",
                    SikB = "Olayı arka plan iş parçacığında çalıştırmak",
                    SikC = "Tüm aboneleri otomatik silmek",
                    SikD = "Olayın yalnızca bir kez çalışmasını sağlamak",
                    Secenekler = new[] { "A) Olaya henüz hiçbir abone (subscriber) bağlanmamışsa NullReferenceException oluşmasını önlemek", "B) Olayı arka plan iş parçacığında çalıştırmak", "C) Tüm aboneleri otomatik silmek", "D) Olayın yalnızca bir kez çalışmasını sağlamak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Arka plan): Invoke() olayı çağrıldığı iş parçacığında senkron çalıştırır, yeni thread açmaz.", "Yanlış Seçenek Açıklaması (Silme): Abone listesini temizlemez, mevcut delegeleri çağırır.", "Yanlış Seçenek Açıklaması (Tek sefer): Her tetiklendiğinde bağlı tüm metotları yeniden çağırır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 5,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde bir form kapatıldığı halde bellekteki uzun ömürlü bir servis sınıfının event abonesi olarak kalmaya devam etmesi ve çöp toplayıcı (GC) tarafından temizlenememesi hangi soruna yol açar?",
                    SikA = "Bellek Sızıntısı (Memory Leak) — olay yayıncısının form referansını canlı tutması nedeniyle",
                    SikB = "Derleme zamanı uyarı kaybı",
                    SikC = "Statik alanların sıfırlanması",
                    SikD = "Veritabanı şifresinin çözülmesi",
                    Secenekler = new[] { "A) Bellek Sızıntısı (Memory Leak) — olay yayıncısının form referansını canlı tutması nedeniyle", "B) Derleme zamanı uyarı kaybı", "C) Statik alanların sıfırlanması", "D) Veritabanı şifresinin çözülmesi" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Derleme): Çalışma zamanı bellek yönetimi sorunudur, derleme sürecini etkilemez.", "Yanlış Seçenek Açıklaması (Statik): Statik değişkenleri sıfırlamaz, tam tersine nesne ömrünü gereksiz uzatır.", "Yanlış Seçenek Açıklaması (Şifre): Güvenlik şifrelemesiyle ilgisi yoktur, yönetilen bellek sızıntısı örneğidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 6,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "LINQ sorgularında \"Ertelenmiş Yürütme (Deferred Execution)\" ne anlama gelir ve aşağıdaki kodda sorgu tam olarak ne zaman çalışır? var sorgu = depo.TumunuGetir().Where(e => e.Ucretsiz); depo.Ekle(yeniUcretsizEtkinlik); int adet = sorgu.Count();",
                    SikA = "Where satırında değil, sorgu.Count() çağrıldığı anda çalışır; dolayısıyla sonradan eklenen etkinlik de sayıma dahil edilir.",
                    SikB = "Where tanımlandığı satırda anında çalışır ve sonradan eklenen kayıt sayılmaz.",
                    SikC = "Kod derleme hatası verir çünkü sorgu tanımlandıktan sonra depo değiştirilemez.",
                    SikD = "adet değeri her zaman 0 döner.",
                    Secenekler = new[] { "A) Where satırında değil, sorgu.Count() çağrıldığı anda çalışır; dolayısıyla sonradan eklenen etkinlik de sayıma dahil edilir.", "B) Where tanımlandığı satırda anında çalışır ve sonradan eklenen kayıt sayılmaz.", "C) Kod derleme hatası verir çünkü sorgu tanımlandıktan sonra depo değiştirilemez.", "D) adet değeri her zaman 0 döner." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Anında çalışma): ToList() veya Count() çağrılmadığı sürece Where yalnızca sorgu planını saklar.", "Yanlış Seçenek Açıklaması (Derleme hatası): Geçerli C# kodudur, derleme hatası oluşmaz.", "Yanlış Seçenek Açıklaması (Sıfır): Count() çağrıldığında koşulu sağlayan tüm elemanlar sayılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 7,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Windows Forms uygulamasında Task.Run(() => { ... }) ile başlatılan ikincil bir iş parçacığının (Worker Thread) içinden doğrudan lblDurum.Text = \"Bitti\"; ataması yapıldığında hangi hata oluşur?",
                    SikA = "InvalidOperationException (Cross-thread operation not valid — kontrol oluşturulduğu iş parçacığı dışından erişildi)",
                    SikB = "IndexOutOfRangeException",
                    SikC = "FormatException",
                    SikD = "OutOfMemoryException",
                    Secenekler = new[] { "A) InvalidOperationException (Cross-thread operation not valid — kontrol oluşturulduğu iş parçacığı dışından erişildi)", "B) IndexOutOfRangeException", "C) FormatException", "D) OutOfMemoryException" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (IndexOutOfRange): Dizi sınır aşımı hatasıdır, arayüz iş parçacığı güvenliğiyle ilgisizdir.", "Yanlış Seçenek Açıklaması (FormatException): Tür dönüştürme biçim hatasıdır.", "Yanlış Seçenek Açıklaması (OutOfMemory): Bellek yetersizliği hatasıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 8,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Aşağıdaki kodda Etkinlik bir class (referans tipi) iken Sayac bir struct (değer tipi) olarak tanımlanmıştır. Kod çalıştığında ekrana ne yazılır? Etkinlik e1 = new Etkinlik { Kontenjan = 50 }; Etkinlik e2 = e1; e2.Kontenjan = 100; Sayac s1 = new Sayac { Deger = 50 }; Sayac s2 = s1; s2.Deger = 100; Console.WriteLine($\"{e1.Kontenjan} - {s1.Deger}\");",
                    SikA = "100 - 50",
                    SikB = "50 - 50",
                    SikC = "100 - 100",
                    SikD = "50 - 100",
                    Secenekler = new[] { "A) 100 - 50", "B) 50 - 50", "C) 100 - 100", "D) 50 - 100" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (50 - 50): Referans tiplerinde e2 = e1 ataması adresi kopyalar, bu yüzden e1.Kontenjan da 100 olur.", "Yanlış Seçenek Açıklaması (100 - 100): Değer tiplerinde s2 = s1 ataması verinin bağımsız bir kopyasını oluşturur, s1 etkilenmez.", "Yanlış Seçenek Açıklaması (50 - 100): Referans ve değer tipi davranışları tam tersi uygulanmıştır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 9,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Bir try - catch bloğu içinde yakalanan istisnayı yığın izini (Stack Trace) kaybetmeden üst çağırıcı metoda yeniden fırlatmak için hangi ifade kullanılmalıdır?",
                    SikA = "throw;",
                    SikB = "throw ex;",
                    SikC = "return ex;",
                    SikD = "break;",
                    Secenekler = new[] { "A) throw;", "B) throw ex;", "C) return ex;", "D) break;" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (throw ex): Hatayı yeniden fırlatır ancak orijinal hatanın oluştuğu satır bilgisini sıfırlar.", "Yanlış Seçenek Açıklaması (return ex): İstisnayı fırlatmaz, normal dönüş değeri gibi döndürür.", "Yanlış Seçenek Açıklaması (break): catch bloğu içinden çıkamaz, derleme hatası verir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 10,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "IDisposable arayüzünü uygulayan bir sınıfı (örneğin StreamWriter veya Form) using (var sw = new StreamWriter(...)) { ... } bloğu içinde kullanmanın derleyici arka planındaki karşılığı nedir?",
                    SikA = "Blok try - finally yapısına dönüştürülür ve bloktan nasıl çıkılırsa çıkılsın finally içinde sw.Dispose() çağrılır.",
                    SikB = "Nesne çöp toplayıcıyı tamamen devre dışı bırakır.",
                    SikC = "Dosya yalnızca hata oluşmazsa kapatılır.",
                    SikD = "Nesne statik hale getirilir.",
                    Secenekler = new[] { "A) Blok try - finally yapısına dönüştürülür ve bloktan nasıl çıkılırsa çıkılsın finally içinde sw.Dispose() çağrılır.", "B) Nesne çöp toplayıcıyı tamamen devre dışı bırakır.", "C) Dosya yalnızca hata oluşmazsa kapatılır.", "D) Nesne statik hale getirilir." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (GC devre dışı): using bloğu yönetilmeyen kaynakları deterministik olarak serbest bırakır, GC'yi kapatmaz.", "Yanlış Seçenek Açıklaması (Sadece hatasız): try-finally dönüşümü sayesinde istisna fırlatılsa bile Dispose() mutlaka çalışır.", "Yanlış Seçenek Açıklaması (Statik): Nesnenin ömür döngüsünü sınırlar, statik yapmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 11,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView kontrolüne 10.000 satır tek tek dgv.Rows.Add(...) ile eklenirken performansın aşırı düşmesini engellemek ve arayüz çizimini hızlandırmak için hangi yaklaşım en etkilidir?",
                    SikA = "Satırları önceden bir koleksiyonda hazırlayıp DataSource ile bağlamak veya toplu ekleme sırasında layout/çizimi askıya almak",
                    SikB = "Her satır eklemeden sonra Application.DoEvents() çağırmak",
                    SikC = "Tablonun Visible özelliğini her satırda açıp kapatmak",
                    SikD = "Tüm sütunları silip yeniden oluşturmak",
                    Secenekler = new[] { "A) Satırları önceden bir koleksiyonda hazırlayıp DataSource ile bağlamak veya toplu ekleme sırasında layout/çizimi askıya almak", "B) Her satır eklemeden sonra Application.DoEvents() çağırmak", "C) Tablonun Visible özelliğini her satırda açıp kapatmak", "D) Tüm sütunları silip yeniden oluşturmak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (DoEvents): Her satırda mesaj kuyruğunu işlemek arayüzü hızlandırmaz, aksine yeniden giriş (re-entrancy) hatalarına ve yavaşlığa yol açar.", "Yanlış Seçenek Açıklaması (Visible aç/kapa): Gereksiz yeniden boyama (repaint) maliyetini artırır.", "Yanlış Seçenek Açıklaması (Sütun silme): Veri ekleme performansını iyileştirmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 12,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Bir arayüz (interface IEtkilesimliDepo) ile soyut sınıf (abstract class TemelDepo) arasındaki temel mimari fark nedir?",
                    SikA = "Bir sınıf birden fazla interface uygulayabilirken yalnızca tek bir sınıftan kalıtım alabilir; ayrıca interface durum (instance field) tutamaz.",
                    SikB = "Soyut sınıfların içinde gövdeli metot yazılamaz.",
                    SikC = "Arayüzlerden doğrudan new ile nesne üretilebilir.",
                    SikD = "Soyut sınıflar hiçbir zaman kalıtım veremez.",
                    Secenekler = new[] { "A) Bir sınıf birden fazla interface uygulayabilirken yalnızca tek bir sınıftan kalıtım alabilir; ayrıca interface durum (instance field) tutamaz.", "B) Soyut sınıfların içinde gövdeli metot yazılamaz.", "C) Arayüzlerden doğrudan new ile nesne üretilebilir.", "D) Soyut sınıflar hiçbir zaman kalıtım veremez." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Gövdeli metot): Soyut sınıflar hem soyut (abstract) hem de gövdeli somut metotlar içerebilir.", "Yanlış Seçenek Açıklaması (new): Ne interface ne de abstract sınıftan doğrudan nesne örneği oluşturulabilir.", "Yanlış Seçenek Açıklaması (Kalıtım): Soyut sınıfların temel amacı alt sınıflara kalıtım vermektir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 13,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde IEnumerable<T> ile IQueryable<T> arayüzleri büyük veri kaynakları üzerinde sorgulama yaparken nasıl farklılaşır?",
                    SikA = "IEnumerable<T> filtrelemeyi bellekte (istemci tarafında) çalıştırırken, IQueryable<T> ifade ağacını (Expression Tree) hedef kaynağın sorgu diline (örneğin SQL) çevirir.",
                    SikB = "İkisi de yalnızca diziler üzerinde çalışır.",
                    SikC = "IQueryable<T> hiçbir zaman Where metodunu desteklemez.",
                    SikD = "IEnumerable<T> veritabanı sunucusunda çalışır.",
                    Secenekler = new[] { "A) IEnumerable<T> filtrelemeyi bellekte (istemci tarafında) çalıştırırken, IQueryable<T> ifade ağacını (Expression Tree) hedef kaynağın sorgu diline (örneğin SQL) çevirir.", "B) İkisi de yalnızca diziler üzerinde çalışır.", "C) IQueryable<T> hiçbir zaman Where metodunu desteklemez.", "D) IEnumerable<T> veritabanı sunucusunda çalışır." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yalnızca dizi): Her iki arayüz de farklı koleksiyon ve veri sağlayıcılarıyla çalışır.", "Yanlış Seçenek Açıklaması (Where): IQueryable üzerinde Where doğrudan ifade ağacı oluşturur.", "Yanlış Seçenek Açıklaması (Sunucu): IEnumerable veriyi önce belleğe çeker, filtreyi bellekte uygular." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 14,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde Dictionary<string, Etkinlik> veri yapısında anahtar (Key) üzerinden kayıt aramanın zaman karmaşıklığı ile List<Etkinlik> içinde doğrusal arama yapmanın karmaşıklığı karşılaştırıldığında ne söylenebilir?",
                    SikA = "Dictionary karma tablo (Hash Table) kullandığı için ortalama O(1) sürede erişirken, List içinde arama O(n) sürede gerçekleşir.",
                    SikB = "List her zaman daha hızlıdır.",
                    SikC = "Dictionary aynı anahtardan sınırsız sayıda ekleyebilir.",
                    SikD = "Dictionary elemanları yalnızca sayısal indekslenebilir.",
                    Secenekler = new[] { "A) Dictionary karma tablo (Hash Table) kullandığı için ortalama O(1) sürede erişirken, List içinde arama O(n) sürede gerçekleşir.", "B) List her zaman daha hızlıdır.", "C) Dictionary aynı anahtardan sınırsız sayıda ekleyebilir.", "D) Dictionary elemanları yalnızca sayısal indekslenebilir." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (List hızlı): Kayıt sayısı büyüdükçe O(n) doğrusal tarama O(1) karma erişiminden yavaş kalır.", "Yanlış Seçenek Açıklaması (Aynı anahtar): Dictionary içinde benzersiz anahtar zorunludur, yinelenen anahtar ArgumentException fırlatır.", "Yanlış Seçenek Açıklaması (Sayısal indeks): Dictionary string dahil herhangi bir türe göre anahtarlanabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 15,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "async void metot tanımlamaktan yalnızca olay dinleyicileri (örneğin btnKaydet_Click) dışında kaçınılmasının temel teknik nedeni nedir?",
                    SikA = "async void metotlar await ile beklenemez ve içlerinde fırlatılan istisnalar çağıran try - catch bloğu tarafından yakalanamaz.",
                    SikB = "C# derleyicisi async void kullanımını tamamen yasaklamıştır.",
                    SikC = "async void metotlar yalnızca senkron çalışır.",
                    SikD = "Dönüş tipi olarak int döndürür.",
                    Secenekler = new[] { "A) async void metotlar await ile beklenemez ve içlerinde fırlatılan istisnalar çağıran try - catch bloğu tarafından yakalanamaz.", "B) C# derleyicisi async void kullanımını tamamen yasaklamıştır.", "C) async void metotlar yalnızca senkron çalışır.", "D) Dönüş tipi olarak int döndürür." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Yasak): Derleyici izin verir ancak standart asenkron metotlarda Task veya Task<T> döndürülmesi gerekir.", "Yanlış Seçenek Açıklaması (Senkron): İçinde await varsa asenkron devam eder ancak çağıran kod tamamlanmasını izleyemez.", "Yanlış Seçenek Açıklaması (int dönüş): void dönüş tipi hiçbir değer döndürmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 16,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "İki özel nesneyi (Etkinlik e1, e2) HashSet<Etkinlik> veya Distinct() içinde içeriklerine (örneğin Id değerine) göre aynı kabul ettirmek için sınıfta hangi iki metot birlikte geçersiz kılınmalıdır (override)?",
                    SikA = "Equals(object obj) ve GetHashCode()",
                    SikB = "ToString() ve Dispose()",
                    SikC = "Finalize() ve MemberwiseClone()",
                    SikD = "Main() ve Invoke()",
                    Secenekler = new[] { "A) Equals(object obj) ve GetHashCode()", "B) ToString() ve Dispose()", "C) Finalize() ve MemberwiseClone()", "D) Main() ve Invoke()" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (ToString/Dispose): Metin temsili ve kaynak temizliği içindir, eşitlik ve karma kovası belirlemez.", "Yanlış Seçenek Açıklaması (Finalize/Clone): Nesne yıkımı ve yüzeysel kopyalama metotlarıdır.", "Yanlış Seçenek Açıklaması (Main/Invoke): Uygulama giriş noktası ve delege çağrısıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 17,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Aşağıdaki kod parçasında e1 == e2 ifadesinin false dönmesinin sebebi nedir? Etkinlik e1 = new Etkinlik { Ad = \"Seminer\" }; Etkinlik e2 = new Etkinlik { Ad = \"Seminer\" }; bool esitMi = (e1 == e2);",
                    SikA = "Sınıflarda == operatörü aşırı yüklenmediyse nesnelerin özellik değerlerini değil, bellekteki (Heap) referans adreslerini karşılaştırır.",
                    SikB = "Ad özelliği Türkçe karakter içerdiği için",
                    SikC = "bool değişkeni varsayılan olarak her zaman false kalır.",
                    SikD = "new anahtar sözcüğü ikinci nesneyi null oluşturur.",
                    Secenekler = new[] { "A) Sınıflarda == operatörü aşırı yüklenmediyse nesnelerin özellik değerlerini değil, bellekteki (Heap) referans adreslerini karşılaştırır.", "B) Ad özelliği Türkçe karakter içerdiği için", "C) bool değişkeni varsayılan olarak her zaman false kalır.", "D) new anahtar sözcüğü ikinci nesneyi null oluşturur." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Türkçe karakter): İçerik metniyle ilgisi yoktur, iki farklı new çağrısı iki ayrı bellek adresi ayırır.", "Yanlış Seçenek Açıklaması (bool): Karşılaştırma sonucu gerçekten false olduğu için false atanır.", "Yanlış Seçenek Açıklaması (Null): İkinci nesne geçerli bir örnektir ancak adresi birinciden farklıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 18,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Bir döngü içinde binlerce kez metin birleştirme yapılacaksa sonuc += parca; yerine StringBuilder kullanılmasının bellek ve performans açısından gerekçesi nedir?",
                    SikA = "C# dilinde string değişmez (immutable) bir tiptir; her += işleminde bellekte yeni bir string nesnesi tahsis edilip eskisi çöp olur.",
                    SikB = "string en fazla 255 karakter tutabilir.",
                    SikC = "StringBuilder metinleri otomatik şifreler.",
                    SikD = "+= operatörü döngülerde derleme hatası verir.",
                    Secenekler = new[] { "A) C# dilinde string değişmez (immutable) bir tiptir; her += işleminde bellekte yeni bir string nesnesi tahsis edilip eskisi çöp olur.", "B) string en fazla 255 karakter tutabilir.", "C) StringBuilder metinleri otomatik şifreler.", "D) += operatörü döngülerde derleme hatası verir." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (255 karakter): string çok daha uzun metinleri tutabilir, sorun kapasite değil değişmezlik maliyetidir.", "Yanlış Seçenek Açıklaması (Şifreleme): StringBuilder dinamik karakter tamponu yönetir, şifreleme yapmaz.", "Yanlış Seçenek Açıklaması (Derleme hatası): Kod derlenir ancak yüksek GC baskısı ve yavaşlık üretir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 19,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# delegeleri (Func<Etkinlik, bool> ve Action<string>) arasındaki temel fark nedir?",
                    SikA = "Func son tip parametresi türünden bir değer döndürürken, Action geriye değer döndürmeyen (void) metotları temsil eder.",
                    SikB = "Action yalnızca sayısal parametre alır.",
                    SikC = "Func hiçbir parametre alamaz.",
                    SikD = "İkisi de yalnızca statik sınıflarda tanımlanabilir.",
                    Secenekler = new[] { "A) Func son tip parametresi türünden bir değer döndürürken, Action geriye değer döndürmeyen (void) metotları temsil eder.", "B) Action yalnızca sayısal parametre alır.", "C) Func hiçbir parametre alamaz.", "D) İkisi de yalnızca statik sınıflarda tanımlanabilir." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sayısal parametre): Action 0'dan 16'ya kadar herhangi bir türde parametre alabilir.", "Yanlış Seçenek Açıklaması (Parametresiz Func): Func hem parametresiz (Func<TResult>) hem de 16 parametreye kadar tanımlanabilir.", "Yanlış Seçenek Açıklaması (Statik sınıf): Yerel değişken, parametre veya alan olarak her yerde kullanılabilirler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 20,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "EtkinlikDeposu sınıfında readonly List<Etkinlik> etkinlikler = new(); tanımlandığında readonly anahtar sözcüğü aşağıdakilerden hangisini engellemez?",
                    SikA = "etkinlikler.Add(yeniKayit); veya etkinlikler.Clear(); ile liste içeriğinin değiştirilmesini",
                    SikB = "Yapıcı metot dışında etkinlikler = new List<Etkinlik>(); ataması yapılmasını",
                    SikC = "Referansın dışarıdan null yapılması için yeniden atanmasını",
                    SikD = "Farklı bir liste nesnesinin referansının alana atanmasını",
                    Secenekler = new[] { "A) etkinlikler.Add(yeniKayit); veya etkinlikler.Clear(); ile liste içeriğinin değiştirilmesini", "B) Yapıcı metot dışında etkinlikler = new List<Etkinlik>(); ataması yapılmasını", "C) Referansın dışarıdan null yapılması için yeniden atanmasını", "D) Farklı bir liste nesnesinin referansının alana atanmasını" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (new ataması): readonly referansın kendisinin yeniden atanmasını derleme zamanında engeller.", "Yanlış Seçenek Açıklaması (null ataması): Yapıcı metot sonrasında referansa null atanamaz.", "Yanlış Seçenek Açıklaması (Başka liste): Başka bir liste örneği atanamaz; ancak işaret edilen nesnenin kendi iç durumu değiştirilebilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 21,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Bir DataGridView satırını kullanıcı çift tıkladığında açılan düzenleme formu için FrmEtkinlikEkle sınıfına parametre olarak mevcut Etkinlik nesnesi geçiriliyorsa, nesneye hiç dokunmadan eski değerleri korumak için en güvenli yöntem hangisidir?",
                    SikA = "Değerleri form kontrollerine kopyalayıp yalnızca kullanıcı \"Kaydet\" düğmesine bastığında ve tüm doğrulamalar geçtiğinde asıl nesnenin özelliklerine yazmak",
                    SikB = "Kontrolleri DataSource ile doğrudan nesne özelliklerine iki yönlü bağlamak",
                    SikC = "Nesneyi önce depodan silip sonra yeniden eklemek",
                    SikD = "Nesnenin tüm özelliklerini static yapmak",
                    Secenekler = new[] { "A) Değerleri form kontrollerine kopyalayıp yalnızca kullanıcı \"Kaydet\" düğmesine bastığında ve tüm doğrulamalar geçtiğinde asıl nesnenin özelliklerine yazmak", "B) Kontrolleri DataSource ile doğrudan nesne özelliklerine iki yönlü bağlamak", "C) Nesneyi önce depodan silip sonra yeniden eklemek", "D) Nesnenin tüm özelliklerini static yapmak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İki yönlü bağlama): Kullanıcı İptal'e bastığında değişiklikleri geri alma mekanizması yoksa nesne kirlenir.", "Yanlış Seçenek Açıklaması (Silip ekleme): Kullanıcı formu iptal ederse veri kaybına ve sıra bozulmasına yol açar.", "Yanlış Seçenek Açıklaması (Static): Tüm etkinliklerin aynı veriyi paylaşmasına neden olur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 22,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde yield return ifadesi içeren bir metot çağrıldığında nasıl çalışır?",
                    SikA = "Tüm koleksiyonu bellekte bir kerede oluşturmak yerine, çağıran kod foreach ile ilerledikçe elemanları tek tek ve tembel (lazy) biçimde üretir.",
                    SikB = "İlk elemandan sonra programı sonlandırır.",
                    SikC = "Yalnızca void metotlarda kullanılabilir.",
                    SikD = "Diziyi ters sırada siler.",
                    Secenekler = new[] { "A) Tüm koleksiyonu bellekte bir kerede oluşturmak yerine, çağıran kod foreach ile ilerledikçe elemanları tek tek ve tembel (lazy) biçimde üretir.", "B) İlk elemandan sonra programı sonlandırır.", "C) Yalnızca void metotlarda kullanılabilir.", "D) Diziyi ters sırada siler." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Program sonu): Yürütme durumunu saklar ve sonraki adımda kaldığı satırdan devam eder.", "Yanlış Seçenek Açıklaması (void): Dönüş tipi IEnumerable<T> veya IEnumerator<T> olmalıdır.", "Yanlış Seçenek Açıklaması (Silme): Yineleyici (iterator) üretir, veri silmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 23,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Windows Forms uygulamasında ana form üzerinde yalnızca bir kez çizim yapmak yerine pencere boyutu her değiştiğinde kontrollerin orantılı konumlanmasını sağlayan iki temel yerleşim özelliği hangileridir?",
                    SikA = "Anchor ve Dock",
                    SikB = "TabIndex ve TabStop",
                    SikC = "Tag ve Name",
                    SikD = "Cursor ve Icon",
                    Secenekler = new[] { "A) Anchor ve Dock", "B) TabIndex ve TabStop", "C) Tag ve Name", "D) Cursor ve Icon" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (TabIndex/TabStop): Klavye sekme sırasını yönetir, boyutlandırmayı etkilemez.", "Yanlış Seçenek Açıklaması (Tag/Name): Nesne verisi ve değişken adını tutar.", "Yanlış Seçenek Açıklaması (Cursor/Icon): Fare imleci ve pencere simgesi içindir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 24,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde lock (kilitNesnesi) { ... } deyiminin çok iş parçacıklı (multi- threaded) bir depo sınıfında kullanılma amacı nedir?",
                    SikA = "Aynı anda birden fazla iş parçacığının paylaşılan listeye yazma/okuma yaparak yarış durumuna (Race Condition) yol açmasını engellemek",
                    SikB = "Bilgisayarın ekranını kilitlemek",
                    SikC = "Değişkeni const sabit yapmak",
                    SikD = "Dosyayı salt okunur şifrelemek",
                    Secenekler = new[] { "A) Aynı anda birden fazla iş parçacığının paylaşılan listeye yazma/okuma yaparak yarış durumuna (Race Condition) yol açmasını engellemek", "B) Bilgisayarın ekranını kilitlemek", "C) Değişkeni const sabit yapmak", "D) Dosyayı salt okunur şifrelemek" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Ekran kilidi): İşletim sistemi oturumuyla ilgisi yoktur, iş parçacığı eşzamanlaması sağlar.", "Yanlış Seçenek Açıklaması (const): Derleme zamanı sabiti oluşturmaz.", "Yanlış Seçenek Açıklaması (Şifreleme): Kriptografik bir işlem değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 25,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Aşağıdaki LINQ sorgularından hangisi etkinlikler listesi tamamen boş olduğunda çalışma zamanı hatası fırlatmak yerine güvenli biçimde null döndürür?",
                    SikA = "etkinlikler.FirstOrDefault()",
                    SikB = "etkinlikler.First()",
                    SikC = "etkinlikler.Single()",
                    SikD = "etkinlikler[0]",
                    Secenekler = new[] { "A) etkinlikler.FirstOrDefault()", "B) etkinlikler.First()", "C) etkinlikler.Single()", "D) etkinlikler[0]" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (First): Liste boşsa InvalidOperationException hatası fırlatır.", "Yanlış Seçenek Açıklaması (Single): Liste boşsa veya birden fazla eleman varsa InvalidOperationException fırlatır.", "Yanlış Seçenek Açıklaması (etkinlikler[0]): Liste boşsa ArgumentOutOfRangeException hatasına yol açar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 26,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde public record EtkinlikOzeti(string Ad, int Kontenjan); biçiminde tanımlanan bir record türünün klasik class yapısından en belirgin farkı nedir?",
                    SikA = "Varsayılan olarak değer tabanlı eşitlik (value-based equality) sağlaması ve değişmez (immutable) veri modelleri için tasarlanmış olması",
                    SikB = "Hiçbir metot içerememesi",
                    SikC = "Yalnızca int alanlar alabilmesi",
                    SikD = "Bellekte hiç yer kaplamaması",
                    Secenekler = new[] { "A) Varsayılan olarak değer tabanlı eşitlik (value-based equality) sağlaması ve değişmez (immutable) veri modelleri için tasarlanmış olması", "B) Hiçbir metot içerememesi", "C) Yalnızca int alanlar alabilmesi", "D) Bellekte hiç yer kaplamaması" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Metot): record türleri metot, özellik ve arayüz uygulaması içerebilir.", "Yanlış Seçenek Açıklaması (int): Her türlü veri tipini parametre olarak alabilir.", "Yanlış Seçenek Açıklaması (Bellek): Standart referans veya değer tipi bellek kurallarına tabidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 27,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "İki sınıfın birbirine doğrudan new ile sıkı sıkıya bağlanması (Tight Coupling) yerine yapıcı metot üzerinden arayüz enjekte edilmesi (Dependency Injection) projeye ne kazandırır?",
                    SikA = "Arayüz (UI) kodunu değiştirmeden veri kaynağını (bellek içi liste, JSON dosya veya SQLite) kolayca değiştirebilme ve birim testi yazabilme",
                    SikB = "Programın tek dosyaya sığmasını sağlama",
                    SikC = "Tüm sınıfları silme",
                    SikD = "Derleyici kontrollerini kapatma Görsel Programlama — 50 Zor Soru Page 10 of 18",
                    Secenekler = new[] { "A) Arayüz (UI) kodunu değiştirmeden veri kaynağını (bellek içi liste, JSON dosya veya SQLite) kolayca değiştirebilme ve birim testi yazabilme", "B) Programın tek dosyaya sığmasını sağlama", "C) Tüm sınıfları silme", "D) Derleyici kontrollerini kapatma Görsel Programlama — 50 Zor Soru Page 10 of 18" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tek dosya): Katmanlı ve modüler ayrımı destekler, tek dosyaya sıkıştırmaz.", "Yanlış Seçenek Açıklaması (Silme): Sınıfları kaldırmaz, aralarındaki bağımlılığı soyutlar.", "Yanlış Seçenek Açıklaması (Derleyici): Tip güvenliğini artırır, derleyici denetimini kapatmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 28,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde switch ifadesi (switch expression) kullanıldığında tüm olası durumların kapsanmadığını derleyici uyarısıyla yakalamak için kullanılan joker (discard) desen hangisidir?",
                    SikA = "_ => ...",
                    SikB = "* => ...",
                    SikC = "? => ...",
                    SikD = "# => ...",
                    Secenekler = new[] { "A) _ => ...", "B) * => ...", "C) ? => ...", "D) # => ..." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (*): C# desen eşleştirmede varsayılan dal karakteri değildir.", "Yanlış Seçenek Açıklaması (?): Null kontrol operatörüdür, switch discard deseni değildir.", "Yanlış Seçenek Açıklaması (#): Önişlemci yönergesi karakteridir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 29,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "FrmEtkinlikEkle formunda kullanıcının pencerenin sağ üstündeki çarpı (X) düğmesine basarak kapatmasını FormClosing olayında belirli bir koşula göre durdurmak için hangi özellik ayarlanır?",
                    SikA = "e.Cancel = true;",
                    SikB = "this.Visible = false;",
                    SikC = "this.Dispose();",
                    SikD = "e.CloseReason = CloseReason.None;",
                    Secenekler = new[] { "A) e.Cancel = true;", "B) this.Visible = false;", "C) this.Dispose();", "D) e.CloseReason = CloseReason.None;" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Visible): Pencereyi gizler ama kapanma işlemini iptal etmez.", "Yanlış Seçenek Açıklaması (Dispose): Pencereyi zorla yok eder.", "Yanlış Seçenek Açıklaması (CloseReason): Salt okunur (read-only) bir özelliktir, atama yapılamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 30,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Aşağıdaki LINQ GroupBy sorgusunun döndürdüğü her bir grup nesnesinde (IGrouping<string, Etkinlik>) kategori adına ve o kategorideki eleman sayısına nasıl erişilir? var gruplar = depo.TumunuGetir().GroupBy(e => e.Kategori);",
                    SikA = "grup.Key ve grup.Count()",
                    SikB = "grup.Name ve grup.Length",
                    SikC = "grup.Id ve grup.Size",
                    SikD = "grup.Value ve grup.Index",
                    Secenekler = new[] { "A) grup.Key ve grup.Count()", "B) grup.Name ve grup.Length", "C) grup.Id ve grup.Size", "D) grup.Value ve grup.Index" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Name/Length): IGrouping arayüzünde Name veya Length üyeleri yoktur.", "Yanlış Seçenek Açıklaması (Id/Size): Grup anahtarı her zaman Key özelliğiyle sunulur.", "Yanlış Seçenek Açıklaması (Value/Index): IGrouping bir koleksiyon ve Key çiftidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 31,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde bir metot parametresine in EtkinlikBilgi veri yazılmasının anlamı nedir?",
                    SikA = "Büyük boyutlu bir yapının kopyalanmadan referansla geçirilmesini, ancak metot içinde değiştirilememesini (salt okunur referans) sağlamak",
                    SikB = "Parametreyi metot içinde zorunlu olarak değiştirmek",
                    SikC = "Parametreyi null yapabilmek",
                    SikD = "Metodun asenkron çalışmasını sağlamak",
                    Secenekler = new[] { "A) Büyük boyutlu bir yapının kopyalanmadan referansla geçirilmesini, ancak metot içinde değiştirilememesini (salt okunur referans) sağlamak", "B) Parametreyi metot içinde zorunlu olarak değiştirmek", "C) Parametreyi null yapabilmek", "D) Metodun asenkron çalışmasını sağlamak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Değiştirmek): Değişiklik izni için ref veya out kullanılır; in salt okunurluk sağlar.", "Yanlış Seçenek Açıklaması (Null): Değer tiplerini nullable yapmaz.", "Yanlış Seçenek Açıklaması (Asenkron): Asenkron yürütme async/await ile yönetilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 32,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Windows Forms uygulamasında SuspendLayout() ve ResumeLayout() metotları çalışma zamanında dinamik olarak onlarca kontrol eklenirken neden çağrılır?",
                    SikA = "Her kontrol eklendiğinde formun yerleşim motorunun tekrar tekrar hesaplama ve yeniden çizim yapmasını durdurup tek seferde tamamlamak",
                    SikB = "Formdaki tüm kontrolleri silmek",
                    SikC = "Uygulamayı uyku moduna almak",
                    SikD = "Veritabanı işlemlerini geri almak",
                    Secenekler = new[] { "A) Her kontrol eklendiğinde formun yerleşim motorunun tekrar tekrar hesaplama ve yeniden çizim yapmasını durdurup tek seferde tamamlamak", "B) Formdaki tüm kontrolleri silmek", "C) Uygulamayı uyku moduna almak", "D) Veritabanı işlemlerini geri almak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Silme): Kontrolleri kaldırmaz, yalnızca ara yerleşim olaylarını geçici askıya alır.", "Yanlış Seçenek Açıklaması (Uyku): İş parçacığını durdurmaz, arayüz titremesini (flicker) önler.", "Yanlış Seçenek Açıklaması (Veritabanı): Görsel yerleşim yaşam döngüsüyle ilgilidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 33,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde jenerik bir sınıfa where T : class, new() kısıtı (generic constraint) eklendiğinde derleyici neyi garanti altına alır?",
                    SikA = "T türünün bir referans tipi olmasını ve sınıf içinde new T() ile parametresiz örneklenebilmesini",
                    SikB = "T türünün yalnızca int veya double olabilmesini",
                    SikC = "T sınıfının hiç yapıcı metodu olmamasını",
                    SikD = "T türünün statik bir sınıf olmasını",
                    Secenekler = new[] { "A) T türünün bir referans tipi olmasını ve sınıf içinde new T() ile parametresiz örneklenebilmesini", "B) T türünün yalnızca int veya double olabilmesini", "C) T sınıfının hiç yapıcı metodu olmamasını", "D) T türünün statik bir sınıf olmasını" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (int/double): Tam sayılar değer tipidir (struct), class kısıtını karşılamaz.", "Yanlış Seçenek Açıklaması (Yapıcı olmaması): Tam tersine erişilebilir parametresiz bir yapıcı metot bulunmasını zorunlu kılar.", "Yanlış Seçenek Açıklaması (Statik): Statik sınıflar jenerik tip argümanı olarak verilemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 34,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "JSON serileştirme (JsonSerializer.Serialize) sırasında bir sınıf özelliğinin çıktı JSON dosyasına yazılmasını engellemek için özelliğin üzerine hangi nitelik (Attribute) eklenir?",
                    SikA = "[JsonIgnore]",
                    SikB = "[Obsolete]",
                    SikC = "[Serializable]",
                    SikD = "[STAThread]",
                    Secenekler = new[] { "A) [JsonIgnore]", "B) [Obsolete]", "C) [Serializable]", "D) [STAThread]" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Obsolete): Üyenin eski olduğunu derleyici uyarısıyla bildirir, serileştirmeyi durdurmaz.", "Yanlış Seçenek Açıklaması (Serializable): İkili serileştirme işaretlemesidir, System.Text.Json özelliğini dışlamaz.", "Yanlış Seçenek Açıklaması (STAThread): Ana uygulama giriş metodunun COM iş parçacığı modelini belirler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 35,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Bir sınıfta hesaplanan salt okunur bir özelliğin (örneğin public int KalanGun => (Tarih.Date - DateTime.Today).Days;) JSON dosyasına gereksiz yere yazılmaması neden iyi bir pratiktir?",
                    SikA = "Zaten Tarih alanından anlık hesaplanabildiği için veri tekrarını önlemek ve geri okuma (Deserialize) sırasında salt okunur özellik çakışmalarını engellemek",
                    SikB = "Tam sayıların JSON formatında desteklenmemesi",
                    SikC = "DateTime yapısının serileştirilememesi",
                    SikD = "Sınıfın boyutunu büyütmek",
                    Secenekler = new[] { "A) Zaten Tarih alanından anlık hesaplanabildiği için veri tekrarını önlemek ve geri okuma (Deserialize) sırasında salt okunur özellik çakışmalarını engellemek", "B) Tam sayıların JSON formatında desteklenmemesi", "C) DateTime yapısının serileştirilememesi", "D) Sınıfın boyutunu büyütmek" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Tam sayı): JSON sayısal değerleri doğal olarak destekler.", "Yanlış Seçenek Açıklaması (DateTime): DateTime ISO-8601 biçiminde sorunsuz serileştirilir.", "Yanlış Seçenek Açıklaması (Boyut): Amaç dosyayı büyütmek değil veri tutarlılığını korumaktır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 36,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde Select ile SelectMany LINQ metotları arasındaki temel fark nedir?",
                    SikA = "Select her eleman için bire bir dönüşüm yaparken, SelectMany iç içe koleksiyonları tek bir düz listeye (flatten) indirger.",
                    SikB = "SelectMany yalnızca sayıları toplar.",
                    SikC = "Select veritabanında çalışmaz.",
                    SikD = "İkisi de tamamen aynı sonucu üretir.",
                    Secenekler = new[] { "A) Select her eleman için bire bir dönüşüm yaparken, SelectMany iç içe koleksiyonları tek bir düz listeye (flatten) indirger.", "B) SelectMany yalnızca sayıları toplar.", "C) Select veritabanında çalışmaz.", "D) İkisi de tamamen aynı sonucu üretir." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Toplama): Aritmetik toplama işlemi Sum() metoduna aittir.", "Yanlış Seçenek Açıklaması (Veritabanı): Select hem bellek hem veritabanı sağlayıcılarında çalışır.", "Yanlış Seçenek Açıklaması (Aynı sonuç): İç içe listelerde Select IEnumerable<List<T>>, SelectMany ise IEnumerable<T> döndürür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 37,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Windows Forms uygulamasında DoubleBuffered = true; özelliğinin özel çizim yapılan panellerde veya tablolarda etkinleştirilmesi hangi görsel sorunu çözer?",
                    SikA = "Hızlı kaydırma ve yeniden çizim sırasında oluşan ekran titremesini (Flickering) arka tampon bellekte çizip tek seferde aktararak önler.",
                    SikB = "Tablodaki tüm satırları iki kopya halinde gösterir.",
                    SikC = "Yazı tipini kalınlaştırır.",
                    SikD = "Formun açılış şifresini iki aşamalı yapar.",
                    Secenekler = new[] { "A) Hızlı kaydırma ve yeniden çizim sırasında oluşan ekran titremesini (Flickering) arka tampon bellekte çizip tek seferde aktararak önler.", "B) Tablodaki tüm satırları iki kopya halinde gösterir.", "C) Yazı tipini kalınlaştırır.", "D) Formun açılış şifresini iki aşamalı yapar." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (İki kopya): Veri satırlarını çoğaltmaz, grafik tamponlama tekniğidir.", "Yanlış Seçenek Açıklaması (Yazı tipi): Font kalınlığını değiştirmez.", "Yanlış Seçenek Açıklaması (Şifre): Güvenlik doğrulamasıyla ilgisi yoktur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 38,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Bir metin ayrıştırılırken string.Split(',') yerine ReadOnlySpan<char> kullanmanın yüksek performanslı sistemlerdeki temel avantajı nedir?",
                    SikA = "Heap bellekte yeni alt string nesneleri tahsis etmeden (zero-allocation) mevcut belleğin belirli bir dilimi üzerinde çalışması",
                    SikB = "Metni otomatik olarak diske kaydetmesi",
                    SikC = "Yalnızca tek karakterli metinlerde çalışması",
                    SikD = "Tüm karakterleri silmesi",
                    Secenekler = new[] { "A) Heap bellekte yeni alt string nesneleri tahsis etmeden (zero-allocation) mevcut belleğin belirli bir dilimi üzerinde çalışması", "B) Metni otomatik olarak diske kaydetmesi", "C) Yalnızca tek karakterli metinlerde çalışması", "D) Tüm karakterleri silmesi" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Disk): Dosya G/Ç işlemi yapmaz, bellek dilimi görünümü sunar.", "Yanlış Seçenek Açıklaması (Tek karakter): Herhangi uzunluktaki ardışık bellek bloklarını temsil edebilir.", "Yanlış Seçenek Açıklaması (Silme): Salt okunur bir görünümdür, veriyi silmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 39,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde nameof(Etkinlik.Salon) ifadesinin \"Salon\" sabit metni yerine tercih edilmesinin en büyük bakım kolaylığı nedir?",
                    SikA = "Özellik adı yeniden adlandırıldığında (Refactor) derleyici kontrolü sayesinde metin tabanlı bozulmaların önüne geçilmesi",
                    SikB = "Özelliğin değerini otomatik olarak sıfırlaması",
                    SikC = "Özelliği statik hale getirmesi",
                    SikD = "Çalışma zamanında veritabanı sorgusu oluşturması",
                    Secenekler = new[] { "A) Özellik adı yeniden adlandırıldığında (Refactor) derleyici kontrolü sayesinde metin tabanlı bozulmaların önüne geçilmesi", "B) Özelliğin değerini otomatik olarak sıfırlaması", "C) Özelliği statik hale getirmesi", "D) Çalışma zamanında veritabanı sorgusu oluşturması" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Sıfırlama): Değeri değiştirmez, derleme zamanında sembolün adını string olarak üretir.", "Yanlış Seçenek Açıklaması (Statik): Üye bildirimini değiştirmez.", "Yanlış Seçenek Açıklaması (Veritabanı): SQL üretmez, derleme zamanı sabitine dönüşür." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 40,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "EtkinlikDeposu sınıfında Sil(Etkinlik hedef) metodunun etkinlikler.Remove(hedef) çağırması hangi durumda başarısız olur (false döner)?",
                    SikA = "hedef parametresi null ise veya listedeki kayıtlarla aynı referansa (veya Equals eşleşmesine) sahip değilse",
                    SikB = "Liste 10'dan fazla eleman içeriyorsa",
                    SikC = "Etkinlik ücretsizse",
                    SikD = "Tarih gelecek yıla aitse",
                    Secenekler = new[] { "A) hedef parametresi null ise veya listedeki kayıtlarla aynı referansa (veya Equals eşleşmesine) sahip değilse", "B) Liste 10'dan fazla eleman içeriyorsa", "C) Etkinlik ücretsizse", "D) Tarih gelecek yıla aitse" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (10 eleman): Koleksiyon kapasitesi silme başarısını engellemez.", "Yanlış Seçenek Açıklaması (Ücretsiz): Nesnenin özellik değerleri Remove referans kontrolünü etkilemez.", "Yanlış Seçenek Açıklaması (Gelecek yıl): Tarih bilgisi liste referans aramasını bozmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 41,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde Tuple (örneğin (int Toplam, int Yaklasan) IstatistikHesapla()) dönüş tipinin avantajı nedir?",
                    SikA = "Tek seferlik çoklu dönüş değerleri için fazladan yardımcı sınıf yazmadan adlandırılmış alanlarla temiz ve okunabilir dönüş sağlamak",
                    SikB = "Yalnızca string değerler döndürebilmesi",
                    SikC = "Metot içinde döngü kullanımını yasaklaması",
                    SikD = "Verileri otomatik Excel dosyasına aktarması",
                    Secenekler = new[] { "A) Tek seferlik çoklu dönüş değerleri için fazladan yardımcı sınıf yazmadan adlandırılmış alanlarla temiz ve okunabilir dönüş sağlamak", "B) Yalnızca string değerler döndürebilmesi", "C) Metot içinde döngü kullanımını yasaklaması", "D) Verileri otomatik Excel dosyasına aktarması" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (String): Farklı veri tiplerini bir arada barındırabilir.", "Yanlış Seçenek Açıklaması (Döngü): Metot gövdesindeki kontrol akışını kısıtlamaz.", "Yanlış Seçenek Açıklaması (Excel): Dosya dışa aktarım aracı değildir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 42,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Windows Forms uygulamasında beklenmedik ve yakalanmamış (Unhandled) istisnaların kullanıcıya ham hata penceresi yerine kontrollü bir kayıt/uyarı mesajı göstermesi için Program.cs içinde hangi olay dinlenir?",
                    SikA = "Application.ThreadException ve AppDomain.CurrentDomain.UnhandledException",
                    SikB = "Form.MouseMove",
                    SikC = "Button.Click",
                    SikD = "Timer.Tick",
                    Secenekler = new[] { "A) Application.ThreadException ve AppDomain.CurrentDomain.UnhandledException", "B) Form.MouseMove", "C) Button.Click", "D) Timer.Tick" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (MouseMove): Yalnızca fare hareketini izler, küresel hata yakalama sağlamaz.", "Yanlış Seçenek Açıklaması (Button.Click): Tek bir düğmenin tıklanmasına bağlıdır.", "Yanlış Seçenek Açıklaması (Timer.Tick): Zamanlayıcı aralıklarında çalışır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 43,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde CancellationToken mekanizmasının uzun süren asenkron işlemlerde kullanılma amacı nedir?",
                    SikA = "Kullanıcı işlemi iptal ettiğinde veya pencereyi kapattığında devam eden arka plan görevini güvenli ve işbirlikçi (cooperative) biçimde durdurmak",
                    SikB = "Şifreleri geri döndürülemez biçimde silmek",
                    SikC = "Tüm veritabanı tablolarını kilitlemek",
                    SikD = "Derleyici optimizasyonlarını kapatmak",
                    Secenekler = new[] { "A) Kullanıcı işlemi iptal ettiğinde veya pencereyi kapattığında devam eden arka plan görevini güvenli ve işbirlikçi (cooperative) biçimde durdurmak", "B) Şifreleri geri döndürülemez biçimde silmek", "C) Tüm veritabanı tablolarını kilitlemek", "D) Derleyici optimizasyonlarını kapatmak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Şifre): Güvenlik anahtarı değil asenkron görev iptal sinyalidir.", "Yanlış Seçenek Açıklaması (Kilitleme): Tablo kilidi koymaz, iptal isteğini iletir.", "Yanlış Seçenek Açıklaması (Derleyici): Standart .NET eşzamanlılık kütüphanesi bileşenidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 44,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Bir sınıfta init erişimcisi (public string Kod { get; init; }) kullanıldığında özelliğe ne zaman değer atanabilir?",
                    SikA = "Yalnızca nesne oluşturulurken yapıcı metot veya nesne başlatıcı (new Etkinlik { Kod = \"E01\" }) sırasında; sonrasında değiştirilemez.",
                    SikB = "Programın her yerinde istenildiği kadar",
                    SikC = "Yalnızca Dispose() metodunda",
                    SikD = "Hiçbir zaman değer atanamaz",
                    Secenekler = new[] { "A) Yalnızca nesne oluşturulurken yapıcı metot veya nesne başlatıcı (new Etkinlik { Kod = \"E01\" }) sırasında; sonrasında değiştirilemez.", "B) Programın her yerinde istenildiği kadar", "C) Yalnızca Dispose() metodunda", "D) Hiçbir zaman değer atanamaz" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Her yerde): Nesne kurulumu tamamlandıktan sonra salt okunur hale gelir.", "Yanlış Seçenek Açıklaması (Dispose): Yıkım/temizlik aşamasında atama yapılamaz.", "Yanlış Seçenek Açıklaması (Hiçbir zaman): Object initializer sözdizimiyle ilk değer atamasına izin verir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 45,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "DataGridView kontrolünde VirtualMode = true özelliğinin etkinleştirilmesi hangi senaryoda tercih edilir?",
                    SikA = "Yüz binlerce satırlık veri kaynağında tüm veriyi bir kerede kontrol içine kopyalamak yerine yalnızca ekranda görünen satırların hücre değerlerini talep üzerine (CellValueNeeded) yüklemek",
                    SikB = "Tabloyu ekrandan gizlemek",
                    SikC = "Sütun başlıklarını silmek",
                    SikD = "Tabloyu yalnızca resim göstermek için kullanmak",
                    Secenekler = new[] { "A) Yüz binlerce satırlık veri kaynağında tüm veriyi bir kerede kontrol içine kopyalamak yerine yalnızca ekranda görünen satırların hücre değerlerini talep üzerine (CellValueNeeded) yüklemek", "B) Tabloyu ekrandan gizlemek", "C) Sütun başlıklarını silmek", "D) Tabloyu yalnızca resim göstermek için kullanmak" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Gizlemek): Tablo görünür kalır, yalnızca veri yükleme stratejisi değişir.", "Yanlış Seçenek Açıklaması (Başlık silme): Sütun başlıklarını kaldırmaz.", "Yanlış Seçenek Açıklaması (Resim): Tüm veri türleri için yüksek ölçekli bellek optimizasyonu sağlar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 46,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde desen eşleştirme (Pattern Matching) ile yazılan if (etkinlik is { Ucretsiz: true, Kontenjan: >= 50 }) ifadesinin anlamı nedir?",
                    SikA = "etkinlik nesnesi null değilse ve Ucretsiz özelliği true iken Kontenjan değeri en az 50 ise koşul sağlanır.",
                    SikB = "etkinlik nesnesine yeni değerler atar.",
                    SikC = "Derleme hatası verir çünkü süslü parantez koşulda kullanılamaz.",
                    SikD = "Yalnızca Kontenjan tam 50 olduğunda true döner.",
                    Secenekler = new[] { "A) etkinlik nesnesi null değilse ve Ucretsiz özelliği true iken Kontenjan değeri en az 50 ise koşul sağlanır.", "B) etkinlik nesnesine yeni değerler atar.", "C) Derleme hatası verir çünkü süslü parantez koşulda kullanılamaz.", "D) Yalnızca Kontenjan tam 50 olduğunda true döner." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Atama): Property pattern atama yapmaz, salt okunur koşul ve null güvenliği denetler.", "Yanlış Seçenek Açıklaması (Derleme hatası): Modern C# sözdiziminde geçerli bir özellik desenidir.", "Yanlış Seçenek Açıklaması (Tam 50): >= 50 ilişkisel deseni 50 ve üzerindeki tüm değerleri kapsar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 47,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Bir kütüphane metodunda await Task.Delay(500).ConfigureAwait(false); kullanılmasının temel amacı nedir?",
                    SikA = "Bekleme bittikten sonra devam kodunun orijinal yakalanan senkronizasyon bağlamına (örneğin UI Thread) dönmeye zorlanmadan iş parçacığı havuzunda (ThreadPool) sürdürülerek kilitlenme (Deadlock) riskini azaltmak",
                    SikB = "Bekleme süresini sıfıra indirmek",
                    SikC = "İstisnaları tamamen gizlemek",
                    SikD = "Metodu senkron kilitlemek",
                    Secenekler = new[] { "A) Bekleme bittikten sonra devam kodunun orijinal yakalanan senkronizasyon bağlamına (örneğin UI Thread) dönmeye zorlanmadan iş parçacığı havuzunda (ThreadPool) sürdürülerek kilitlenme (Deadlock) riskini azaltmak", "B) Bekleme süresini sıfıra indirmek", "C) İstisnaları tamamen gizlemek", "D) Metodu senkron kilitlemek" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Süre): 500 ms bekleme süresi değişmez, devam bağlamı politikası belirlenir.", "Yanlış Seçenek Açıklaması (Gizlemek): Hatalar normal şekilde fırlatılır.", "Yanlış Seçenek Açıklaması (Senkron): Asenkron yürütmeyi korur, ancak UI bağlamına dönüş zorunluluğunu kaldırır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 48,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "C# dilinde WeakReference<T> yapısının standart güçlü referanslardan farkı nedir?",
                    SikA = "Nesneye erişim imkânı sunarken çöp toplayıcının (GC) bellek gerektiğinde o nesneyi toplamasını engellemez.",
                    SikB = "Nesneyi bellekten asla silinmez hale getirir.",
                    SikC = "Yalnızca int değişkenler için kullanılır.",
                    SikD = "Nesneyi otomatik diske yazar.",
                    Secenekler = new[] { "A) Nesneye erişim imkânı sunarken çöp toplayıcının (GC) bellek gerektiğinde o nesneyi toplamasını engellemez.", "B) Nesneyi bellekten asla silinmez hale getirir.", "C) Yalnızca int değişkenler için kullanılır.", "D) Nesneyi otomatik diske yazar." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Silinmez): Tam tersine GC'nin nesneyi serbest bırakmasına izin verir.", "Yanlış Seçenek Açıklaması (int): Yalnızca referans tipleri (class) ile çalışır.", "Yanlış Seçenek Açıklaması (Disk): Önbellek yönetiminde bellek baskısını azaltmak için kullanılır, diske yazmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 49,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Etkinlik sınıfında IComparable<Etkinlik> arayüzü uygulandığında (CompareTo metodu yazıldığında) koleksiyonlara hangi yetenek kazandırılmış olur?",
                    SikA = "etkinlikler.Sort() parametresiz çağrıldığında nesnelerin tanımlanan varsayılan sıralama kuralına göre otomatik sıralanabilmesi",
                    SikB = "Nesnelerin otomatik şifrelenmesi",
                    SikC = "Nesnelerin JSON'a dönüştürülmesi",
                    SikD = "Form kontrollerinin renginin değişmesi",
                    Secenekler = new[] { "A) etkinlikler.Sort() parametresiz çağrıldığında nesnelerin tanımlanan varsayılan sıralama kuralına göre otomatik sıralanabilmesi", "B) Nesnelerin otomatik şifrelenmesi", "C) Nesnelerin JSON'a dönüştürülmesi", "D) Form kontrollerinin renginin değişmesi" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (Şifreleme): Sıralama karşılaştırması sağlar, şifreleme yapmaz.", "Yanlış Seçenek Açıklaması (JSON): Serileştirme arayüzü değildir.", "Yanlış Seçenek Açıklaması (Renk): Arayüz görsel temasını etkilemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 50,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Zor",
                    SoruMetni = "Aşağıdaki kodda metotlar listesindeki tüm temsilciler (delegeler) sırayla çağrıldığında ekrana hangi değerler yazılır? List<Action> metotlar = new List<Action>(); for (int i = 0; i < 3; i++) { int kopya = i; metotlar.Add(() => Console.Write(kopya)); } foreach (var m in metotlar) m();",
                    SikA = "012 (Her döngü adımında yerel kopya değişkeni yakalandığı için)",
                    SikB = "333",
                    SikC = "000",
                    SikD = "210",
                    Secenekler = new[] { "A) 012 (Her döngü adımında yerel kopya değişkeni yakalandığı için)", "B) 333", "C) 000", "D) 210" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Yanlış Seçenek Açıklaması (333): Doğrudan döngü sayacı i yakalansaydı 333 yazardı; her adımda yeni yerel kopya tanımlandığı için 0, 1 ve 2 korunur.", "Yanlış Seçenek Açıklaması (000): Her adımda farklı değer atandığı için tümü 0 basmaz.", "Yanlış Seçenek Açıklaması (210): Listeye ekleme sırası 0, 1, 2 şeklindedir." }
                },
            };
        }
    }
}

namespace KademeliEgitimPlatformu.Services.SoruHavuzu
{
    public static class AraSinavSorulari
    {
        public static List<HavuzSoruKaydi> TumSorulariGetir()
        {
            return new List<HavuzSoruKaydi>
            {
                new HavuzSoruKaydi
                {
                    SoruNo = 1,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Windows Forms uygulamalarında verileri doğrudan DataGridView hücrelerinde tutmak yerine Etkinlik ve EtkinlikDeposu gibi ayrı sınıflara taşımanın temel mimari faydası nedir?",
                    SikA = "Formun arka plan rengini otomatik değiştirmek",
                    SikB = "Veri ve iş kurallarını arayüz bileşenlerinden ayırarak (katmanlı yapı) arama, filtreleme ve veri kalıcılığını güvenli hale getirmek",
                    SikC = "Derleme süresini sıfıra indirmek",
                    SikD = "Programın sadece tek bir satır veri tutmasını sağlamak",
                    Secenekler = new[] { "A) Formun arka plan rengini otomatik değiştirmek", "B) Veri ve iş kurallarını arayüz bileşenlerinden ayırarak (katmanlı yapı) arama, filtreleme ve veri kalıcılığını güvenli hale getirmek", "C) Derleme süresini sıfıra indirmek", "D) Programın sadece tek bir satır veri tutmasını sağlamak" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Sınıf tasarımı görsel tema ile değil, veri modelleme ve iş mantığı ile ilgilidir.", "Neden Yanlış (C): Ek sınıflar eklemek derleme süresini sıfırlamaz, kodun bakımını ve test edilebilirliğini artırır.", "Neden Yanlış (D): Depo sınıfları List<T> yapısıyla binlerce nesneyi bellekte düzenli biçimde yönetir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 2,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "dgvEtkinlikler.Rows.Clear(); metodu çağrıldığında, arka plandaki EtkinlikDeposu içindeki List<Etkinlik> listesinde bulunan nesnelere ne olur?",
                    SikA = "Izgara temizlendiği için depodaki tüm nesneler de otomatik silinir.",
                    SikB = "Yalnızca ekrandaki görsel satırlar temizlenir; depodaki liste ve nesneler bellekte korunmaya devam eder.",
                    SikC = "Program NullReferenceException hatası vererek kapanır.",
                    SikD = "Nesnelerin tüm özellikleri null değerine sıfırlanır.",
                    Secenekler = new[] { "A) Izgara temizlendiği için depodaki tüm nesneler de otomatik silinir.", "B) Yalnızca ekrandaki görsel satırlar temizlenir; depodaki liste ve nesneler bellekte korunmaya devam eder.", "C) Program NullReferenceException hatası vererek kapanır.", "D) Nesnelerin tüm özellikleri null değerine sıfırlanır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): DataGridView yalnızca bir sunum arayüzüdür; veri kaynağındaki koleksiyonu doğrudan silmez.", "Neden Yanlış (C): Rows.Clear() geçerli ve güvenli bir metottur, hata fırlatmaz.", "Neden Yanlış (D): Görsel satırların silinmesi C# nesnelerinin özellik değerlerini değiştirmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 3,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Etkinlik sınıfında SalonKoduUygun(string salon) metodunun static olarak tanımlanmasının temel nedeni nedir?",
                    SikA = "Henüz bir Etkinlik nesnesi oluşturulmadan (new ile örneklenmeden) önce girilen salon kodunu sınıf adı üzerinden doğrulayabilmek için",
                    SikB = "Metodun hiçbir parametre almamasını sağlamak için",
                    SikC = "Salon kodunun program boyunca hiç değiştirilememesini sağlamak için",
                    SikD = "Metodun sadece Form1 içinde çalışmasını engellemek için",
                    Secenekler = new[] { "A) Henüz bir Etkinlik nesnesi oluşturulmadan (new ile örneklenmeden) önce girilen salon kodunu sınıf adı üzerinden doğrulayabilmek için", "B) Metodun hiçbir parametre almamasını sağlamak için", "C) Salon kodunun program boyunca hiç değiştirilememesini sağlamak için", "D) Metodun sadece Form1 içinde çalışmasını engellemek için" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (B): Statik metotlar parametre alabilir (örneğin string salon); statiklik nesne örneği gerektirmemesiyle ilgilidir.", "Neden Yanlış (C): Sabitlik için const veya readonly kullanılır, static metot doğrulama kuralıdır.", "Neden Yanlış (D): public static metotlar projenin her yerinden Etkinlik.SalonKoduUygun(...) şeklinde çağrılabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 4,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Etkinlik sınıfındaki OzetMetni() metodunun neden static olarak tanımlanmaması gerekir?",
                    SikA = "Çünkü string döndüren metotlar C# dilinde static olamaz.",
                    SikB = "Çünkü her etkinliğin kendi Ad, Tur, Tarih ve Salon özelliklerine erişmesi gerekir; statik metotlar nesne özelliklerine erişemez.",
                    SikC = "Çünkü Windows Forms sadece statik olmayan metotları derler.",
                    SikD = "Çünkü statik metotlar içinde + operatörü kullanılamaz.",
                    Secenekler = new[] { "A) Çünkü string döndüren metotlar C# dilinde static olamaz.", "B) Çünkü her etkinliğin kendi Ad, Tur, Tarih ve Salon özelliklerine erişmesi gerekir; statik metotlar nesne özelliklerine erişemez.", "C) Çünkü Windows Forms sadece statik olmayan metotları derler.", "D) Çünkü statik metotlar içinde + operatörü kullanılamaz." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Statik metotlar her türlü veri tipini (string, int, bool vb.) döndürebilir.", "Neden Yanlış (C): C# derleyicisi hem statik hem de örnek (instance) metotları birlikte destekler.", "Neden Yanlış (D): Statik metotların içinde metin birleştirme (+) ve tüm standart operatörler kullanılabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 5,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Visual Studio'da Add -> Class... ile yeni bir sınıf oluşturulduğunda varsayılan olarak internal class Etkinlik şeklinde gelir. Bu sınıfı public class Etkinlik yapmanın amacı nedir?",
                    SikA = "Sınıfın diğer projelerden (örneğin birim test projesinden) erişilebilir olmasını sağlamak",
                    SikB = "Sınıfın bellekte daha az yer kaplamasını sağlamak",
                    SikC = "Sınıfın yapıcı metodunu otomatik silmek",
                    SikD = "Sınıfın kalıtım almasını engellemek",
                    Secenekler = new[] { "A) Sınıfın diğer projelerden (örneğin birim test projesinden) erişilebilir olmasını sağlamak", "B) Sınıfın bellekte daha az yer kaplamasını sağlamak", "C) Sınıfın yapıcı metodunu otomatik silmek", "D) Sınıfın kalıtım almasını engellemek" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (B): Erişim belirleyiciler (public/internal) nesnenin bellek boyutunu etkilemez.", "Neden Yanlış (C): public erişim belirleyicisi yapıcı metotları silmez.", "Neden Yanlış (D): Kalıtımı engellemek için public değil sealed anahtar sözcüğü kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 6,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "EtkinlikDeposu sınıfında etkinlik listesinin private readonly List<Etkinlik> etkinlikler = new List<Etkinlik>(); şeklinde kapsüllenmesinin (encapsulation) temel sebebi nedir?",
                    SikA = "Listeye dışarıdan hiçbir eleman eklenememesini sağlamak",
                    SikB = "Dış sınıfların listeyi kontrolsüzce temizlemesini veya liste referansını null yapmasını engelleyip tüm işlemleri Ekle ve Sil metotları üzerinden yönetmek",
                    SikC = "Listenin en fazla 10 eleman almasını sağlamak",
                    SikD = "foreach döngüsünün çalışmasını engellemek",
                    Secenekler = new[] { "A) Listeye dışarıdan hiçbir eleman eklenememesini sağlamak", "B) Dış sınıfların listeyi kontrolsüzce temizlemesini veya liste referansını null yapmasını engelleyip tüm işlemleri Ekle ve Sil metotları üzerinden yönetmek", "C) Listenin en fazla 10 eleman almasını sağlamak", "D) foreach döngüsünün çalışmasını engellemek" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Listeye ekleme işlemi sınıfın kendi public void Ekle(...) metodu aracılığıyla kontrollü biçimde yapılır.", "Neden Yanlış (C): List<T> dinamik boyutludur ve kapasitesi otomatik büyür.", "Neden Yanlış (D): Sınıf içindeki Ara() metodu kendi private listesi üzerinde foreach döngüsü çalıştırabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 7,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Aşağıdaki C# kodunda bulunan UcretMetni özelliği nasıl bir yapıdır? public string UcretMetni { get { return Ucretsiz ? \"Ücretsiz\" : \"Ücretli\"; } }",
                    SikA = "Hem okunabilen hem yazılabilen standart bir alan (field)",
                    SikB = "Yalnızca okunabilen (read-only) hesaplanan özellik (computed property)",
                    SikC = "Parametre alan statik bir yapıcı metot",
                    SikD = "Olay dinleyici (event handler) metodu",
                    Secenekler = new[] { "A) Hem okunabilen hem yazılabilen standart bir alan (field)", "B) Yalnızca okunabilen (read-only) hesaplanan özellik (computed property)", "C) Parametre alan statik bir yapıcı metot", "D) Olay dinleyici (event handler) metodu" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): set bloğu bulunmadığı için dışarıdan değer atanamaz, yalnızca okunabilir.", "Neden Yanlış (C): Yapıcı metotlar sınıf adıyla aynı olur ve dönüş tipi (string) yazılmaz.", "Neden Yanlış (D): Olay dinleyiciler (object sender, EventArgs e) imzasına sahip void metotlardır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 8,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Arama kutusunda büyük/küçük harf duyarlılığı olmadan arama yapmak için kullanılan aşağıdaki C# ifadesi nasıl çalışır? etkinlik.Ad.Contains(aranan, StringComparison.CurrentCultureIgnoreCase)",
                    SikA = "Sadece birebir aynı harf büyüklüğündeki kelimeleri eşleştirir.",
                    SikB = "Kullanıcının yerel dil kurallarına göre büyük/küçük harf farkını göz ardı ederek alt metin araması yapar.",
                    SikC = "Aranan metni veritabanından kalıcı olarak siler.",
                    SikD = "Metnin sadece ilk karakterini kontrol eder.",
                    Secenekler = new[] { "A) Sadece birebir aynı harf büyüklüğündeki kelimeleri eşleştirir.", "B) Kullanıcının yerel dil kurallarına göre büyük/küçük harf farkını göz ardı ederek alt metin araması yapar.", "C) Aranan metni veritabanından kalıcı olarak siler.", "D) Metnin sadece ilk karakterini kontrol eder." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): CurrentCultureIgnoreCase parametresi tam olarak harf büyüklüğü farkını yok saymak için eklenmiştir.", "Neden Yanlış (C): Contains yalnızca bool (true/false) döndüren bir arama metodudur, veri silmez.", "Neden Yanlış (D): İlk karakter kontrolü için StartsWith() kullanılır; Contains metnin tamamında arar." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 9,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "AnaForm sınıfında depo alanı aşağıdaki gibi tanımlandığında, program açılıp ilk etkinlik eklenirken neden NullReferenceException hatası oluşur? public partial class AnaForm : Form { private EtkinlikDeposu depo; // depo = new EtkinlikDeposu(); yazılmamış }",
                    SikA = "EtkinlikDeposu sınıfı sealed olmadığı için",
                    SikB = "depo referans değişkeni bellekte new EtkinlikDeposu() ile örneklenmediği için değeri null kalır ve depo.Ekle() çağrısı çöker.",
                    SikC = "Form sınıfı partial olarak tanımlandığı için",
                    SikD = "private erişim belirleyicisi form içinde yasak olduğu için",
                    Secenekler = new[] { "A) EtkinlikDeposu sınıfı sealed olmadığı için", "B) depo referans değişkeni bellekte new EtkinlikDeposu() ile örneklenmediği için değeri null kalır ve depo.Ekle() çağrısı çöker.", "C) Form sınıfı partial olarak tanımlandığı için", "D) private erişim belirleyicisi form içinde yasak olduğu için" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): C# sınıflarının örneklenmesi için sealed olması gerekmez.", "Neden Yanlış (C): Windows Forms formları Designer dosyasıyla birleşmek için zaten partial tanımlanır.", "Neden Yanlış (D): Sınıf alanları kapsülleme gereği zaten private olarak tanımlanmalıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 10,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "IzgarayiDoldur() metodunda dgvEtkinlikler.Rows[satirNo].Tag = etkinlik; satırının yazılmasının temel amacı nedir?",
                    SikA = "Satırın arka plan rengini kırmızıya boyamak",
                    SikB = "Izgaradaki görsel satıra karşılık gelen gerçek Etkinlik nesnesini doğrudan bağlayarak seçim, silme ve düzenlemede nesneye erişmek",
                    SikC = "Satır numarasını otomatik artırmak",
                    SikD = "Sütun başlıklarını gizlemek",
                    Secenekler = new[] { "A) Satırın arka plan rengini kırmızıya boyamak", "B) Izgaradaki görsel satıra karşılık gelen gerçek Etkinlik nesnesini doğrudan bağlayarak seçim, silme ve düzenlemede nesneye erişmek", "C) Satır numarasını otomatik artırmak", "D) Sütun başlıklarını gizlemek" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Satır rengi Tag ile değil DefaultCellStyle.BackColor özelliği ile ayarlanır.", "Neden Yanlış (C): Tag bir nesne saklama alanıdır (object tipinde), sayaç görevi görmez.", "Neden Yanlış (D): Sütun başlıkları ColumnHeadersVisible özelliği ile yönetilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 11,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir öğrenci IzgarayiDoldur() içinde dgvEtkinlikler.Rows[satirNo].Tag = etkinlik.Ad; şeklinde nesnenin kendisi yerine yalnızca adını atarsa, SeciliEtkinlik() metodundaki (Etkinlik)dgvEtkinlikler.SelectedRows[0].Tag dönüşümü ne üretir?",
                    SikA = "Etkinlik nesnesini otomatik olarak yeniden oluşturur.",
                    SikB = "InvalidCastException hatası fırlatır; çünkü string tipindeki bir değer Etkinlik tipine dönüştürülemez.",
                    SikC = "Hata vermeden null döndürür.",
                    SikD = "Yalnızca etkinliğin tarihini döndürür.",
                    Secenekler = new[] { "A) Etkinlik nesnesini otomatik olarak yeniden oluşturur.", "B) InvalidCastException hatası fırlatır; çünkü string tipindeki bir değer Etkinlik tipine dönüştürülemez.", "C) Hata vermeden null döndürür.", "D) Yalnızca etkinliğin tarihini döndürür." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): C# çalışma zamanı bir metinden otomatik olarak karmaşık bir sınıf örneği üretmez.", "Neden Yanlış (C): as operatörü yerine doğrudan tür dönüşümü (Etkinlik) kullanıldığında uyumsuz tip hata fırlatır.", "Neden Yanlış (D): Dönüşüm başarısız olduğu için hiçbir özellik okunamadan istisna oluşur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 12,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Var olan bir etkinliği düzenledikten sonra AnaForm içinde neden depo.Ekle(...) veya listeye geri yazma işlemi yapmadan yalnızca IzgarayiDoldur() çağırmak yeterli olur?",
                    SikA = "Çünkü DataGridView veritabanına otomatik bağlanır.",
                    SikB = "Çünkü C#'ta sınıflar referans tipidir; düzenleme formundaki duzenlenen değişkeni ile depodaki nesne bellekte aynı adresi gösterir.",
                    SikC = "Çünkü IzgarayiDoldur() metodu yeni nesneleri otomatik oluşturur.",
                    SikD = "Çünkü Etkinlik sınıfı struct (değer tipi) olarak tanımlanmıştır.",
                    Secenekler = new[] { "A) Çünkü DataGridView veritabanına otomatik bağlanır.", "B) Çünkü C#'ta sınıflar referans tipidir; düzenleme formundaki duzenlenen değişkeni ile depodaki nesne bellekte aynı adresi gösterir.", "C) Çünkü IzgarayiDoldur() metodu yeni nesneleri otomatik oluşturur.", "D) Çünkü Etkinlik sınıfı struct (değer tipi) olarak tanımlanmıştır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Bu yapıda veriler henüz bellek içi List<Etkinlik> deposunda tutulmaktadır.", "Neden Yanlış (C): IzgarayiDoldur() sadece depodaki mevcut nesneleri okuyup ızgaraya çizer.", "Neden Yanlış (D): Değer tipi (struct) olsaydı kopya üzerinde değişiklik yapılır ve depodaki asıl kayıt güncellenmezdi." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 13,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Düzenleme formunda kullanıcının TextChanged olayı içinde doğrudan duzenlenen.Ad = txtEtkinlikAdi.Text.Trim(); yazmasının yol açacağı kritik hata nedir?",
                    SikA = "Derleyici sözdizimi hatası verir.",
                    SikB = "Kullanıcı \"İptal\" düğmesine bassa bile depodaki asıl nesnenin adı çoktan değişmiş olur ve doğrulama kuralları atlatılır.",
                    SikC = "TextBox kontrolü kilitlenir ve yazı yazılamaz.",
                    SikD = "Program bellek taşması hatası verir.",
                    Secenekler = new[] { "A) Derleyici sözdizimi hatası verir.", "B) Kullanıcı \"İptal\" düğmesine bassa bile depodaki asıl nesnenin adı çoktan değişmiş olur ve doğrulama kuralları atlatılır.", "C) TextBox kontrolü kilitlenir ve yazı yazılamaz.", "D) Program bellek taşması hatası verir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Kod sözdizimi açısından geçerlidir ancak ciddi bir mantık ve durum yönetimi hatasıdır.", "Neden Yanlış (C): Metin kutusuna yazmayı engellemez, her harf basımında nesneyi sessizce değiştirir.", "Neden Yanlış (D): Sonsuz döngü oluşmadığı için bellek taşması (StackOverflow) meydana gelmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 14,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "C# dilinde iki DateTime değerinin birbirinden çıkarılması (Tarih - DateTime.Today) sonucunda dönen veri tipi nedir?",
                    SikA = "int",
                    SikB = "TimeSpan",
                    SikC = "DateTime",
                    SikD = "double",
                    Secenekler = new[] { "A) int", "B) TimeSpan", "C) DateTime", "D) double" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Gün sayısını tam sayı olarak almak için dönen TimeSpan nesnesinin .Days özelliğine erişilmelidir.", "Neden Yanlış (C): İki tarihin farkı yeni bir takvim tarihi değil, bir zaman aralığıdır.", "Neden Yanlış (D): Ondalıklı toplam gün için .TotalDays kullanılır, çıkarma işleminin doğrudan dönüş tipi TimeSpan'dir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 15,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView içindeki \"Kalan Gün\" sütununa tıklandığında sayıların metin gibi (10, 15, 2) değil, sayısal değer olarak (2, 10, 15) sıralanması için hangi ayar yapılmalıdır?",
                    SikA = "colKalanGun.ValueType = typeof(int);",
                    SikB = "colKalanGun.ReadOnly = false;",
                    SikC = "colKalanGun.HeaderText = \"Sayı\";",
                    SikD = "dgvEtkinlikler.Rows.Clear();",
                    Secenekler = new[] { "A) colKalanGun.ValueType = typeof(int);", "B) colKalanGun.ReadOnly = false;", "C) colKalanGun.HeaderText = \"Sayı\";", "D) dgvEtkinlikler.Rows.Clear();" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (B): ReadOnly hücre düzenlemeyi kontrol eder, sıralama algoritmasını değiştirmez.", "Neden Yanlış (C): HeaderText yalnızca sütun başlığında görünen metni değiştirir.", "Neden Yanlış (D): Satırları temizlemek sütunun veri tipini belirlemez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 16,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "İkincil bir formu (FrmEtkinlikEkle) ana formun üzerinde modal (arkadaki forma tıklanmasını engelleyerek) açmak ve bellek kaynaklarını iş bitiminde otomatik serbest bırakmak için en doğru kalıp hangisidir?",
                    SikA = "FrmEtkinlikEkle frm = new FrmEtkinlikEkle(depo); frm.Show();",
                    SikB = "using (FrmEtkinlikEkle frm = new FrmEtkinlikEkle(depo)) { if (frm.ShowDialog(this) == DialogResult.OK) { ... } }",
                    SikC = "Application.Run(new FrmEtkinlikEkle(depo));",
                    SikD = "frm.Visible = true;",
                    Secenekler = new[] { "A) FrmEtkinlikEkle frm = new FrmEtkinlikEkle(depo); frm.Show();", "B) using (FrmEtkinlikEkle frm = new FrmEtkinlikEkle(depo)) { if (frm.ShowDialog(this) == DialogResult.OK) { ... } }", "C) Application.Run(new FrmEtkinlikEkle(depo));", "D) frm.Visible = true;" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Show() formu modal açmaz ve kod kullanıcının formu kapatmasını beklemeden alt satıra geçer.", "Neden Yanlış (C): Application.Run yalnızca uygulamanın ana mesaj döngüsünü başlatmak için Program.cs içinde kullanılır.", "Neden Yanlış (D): Örneklenmemiş ve gösterilmemiş bir formda Visible = true modal iletişim kutusu davranışı sağlamaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 17,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Aşağıdaki çakışma kontrolü metodunda Etkinlik haric parametresinin kullanılmasının sebebi nedir? public Etkinlik CakisanEtkinlik(DateTime tarih, string salon, Etkinlik haric)",
                    SikA = "Yeni kayıt eklerken tüm salonları boş göstermek",
                    SikB = "Var olan bir etkinliği düzenlerken (örneğin yalnızca kontenjanını değiştirirken) etkinliğin kendisiyle çakışıyor gibi algılanmasını önlemek",
                    SikC = "Geçmiş tarihli etkinlikleri silmek",
                    SikD = "Salon kodunu büyük harfe çevirmek",
                    Secenekler = new[] { "A) Yeni kayıt eklerken tüm salonları boş göstermek", "B) Var olan bir etkinliği düzenlerken (örneğin yalnızca kontenjanını değiştirirken) etkinliğin kendisiyle çakışıyor gibi algılanmasını önlemek", "C) Geçmiş tarihli etkinlikleri silmek", "D) Salon kodunu büyük harfe çevirmek" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Yeni kayıtta haric parametresine null gönderilir ve tüm etkinlikler çakışmaya karşı denetlenir.", "Neden Yanlış (C): Bu metot salt okunur arama yapar, listeden kayıt silmez.", "Neden Yanlış (D): Harf dönüşümü için ToUpper() kullanılır, haric parametresi nesne referansı karşılaştırır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 18,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView kontrolünde satıra çift tıklama olayında (CellDoubleClick) kullanıcının veri satırı yerine sütun başlığına çift tıkladığını nasıl anlarız?",
                    SikA = "e.ColumnIndex == 0 kontrolü ile",
                    SikB = "e.RowIndex < 0 (veya e.RowIndex == -1) kontrolü ile",
                    SikC = "dgvEtkinlikler.Rows.Count == 0 kontrolü ile",
                    SikD = "sender == null kontrolü ile",
                    Secenekler = new[] { "A) e.ColumnIndex == 0 kontrolü ile", "B) e.RowIndex < 0 (veya e.RowIndex == -1) kontrolü ile", "C) dgvEtkinlikler.Rows.Count == 0 kontrolü ile", "D) sender == null kontrolü ile" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): ColumnIndex 0 ilk veri sütununu ifade eder, başlık satırını ayırt etmez.", "Neden Yanlış (C): Tabloda satır varken de kullanıcı sütun başlığına çift tıklayabilir.", "Neden Yanlış (D): Olayı tetikleyen DataGridView nesnesi olduğu için sender hiçbir zaman null olmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 19,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bugünden itibaren önümüzdeki 7 gün içindeki (bugün dahil) etkinliklerin sayısını bulmak için KalanGun() metodunu kullanan doğru koşul hangisidir?",
                    SikA = "etkinlik.KalanGun() <= 7",
                    SikB = "etkinlik.KalanGun() >= 0 && etkinlik.KalanGun() <= gun",
                    SikC = "etkinlik.KalanGun() == 7",
                    SikD = "etkinlik.KalanGun() < 0",
                    Secenekler = new[] { "A) etkinlik.KalanGun() <= 7", "B) etkinlik.KalanGun() >= 0 && etkinlik.KalanGun() <= gun", "C) etkinlik.KalanGun() == 7", "D) etkinlik.KalanGun() < 0" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Alt sınır (>= 0) konulmazsa geçmiş tarihli etkinlikler (negatif kalan gün) de toplama dahil edilir.", "Neden Yanlış (C): Sadece tam 7 gün sonraki etkinlikleri sayar, bugün ve aradaki günleri kaçırır.", "Neden Yanlış (D): KalanGun() < 0 yalnızca tarihi geçmiş etkinlikleri ifade eder." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 20,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Windows Forms uygulamasında dgvEtkinlikler üzerinde satır seçimi değiştiğinde \"Sil\" ve \"Düzenle\" düğmelerinin otomatik aktif/pasif olması hangi olay (Event) içinde yazılmalıdır?",
                    SikA = "SelectionChanged",
                    SikB = "FormClosed",
                    SikC = "TextChanged",
                    SikD = "KeyPress",
                    Secenekler = new[] { "A) SelectionChanged", "B) FormClosed", "C) TextChanged", "D) KeyPress" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (B): FormClosed form kapandıktan sonra çalışır, arayüz düğmelerini yönetmek için geçtir.", "Neden Yanlış (C): TextChanged metin kutularındaki yazı değişimlerini yakalar, tablo satır seçimini izlemez.", "Neden Yanlış (D): Fare ile tıklayarak satır seçildiğinde KeyPress olayı tetiklenmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 21,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "C# dilinde bir metot hem parametre alıyor hem de geriye bir List<Etkinlik> döndürüyorsa, metot imzasında dönüş tipi kısmına aşağıdakilerden hangisi yazılır?",
                    SikA = "void",
                    SikB = "List<Etkinlik>",
                    SikC = "return",
                    SikD = "new List",
                    Secenekler = new[] { "A) void", "B) List<Etkinlik>", "C) return", "D) new List" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): void geriye değer döndürmeyen metotlar için kullanılır.", "Neden Yanlış (C): return bir dönüş tipi değil, metot gövdesinde değeri döndüren anahtar sözcüktür.", "Neden Yanlış (D): new anahtar sözcüğü metot imzasındaki dönüş tipinde kullanılmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 22,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "List<string> sehirler = new List<string> { \"Adana\", \"Mersin\", \"İstanbul\" }; listesinde sehirler.RemoveAt(1); çalıştırıldıktan sonra listenin 1. indeksindeki eleman hangisi olur?",
                    SikA = "Adana",
                    SikB = "İstanbul",
                    SikC = "Mersin",
                    SikD = "IndexOutOfRangeException hatası verir",
                    Secenekler = new[] { "A) Adana", "B) İstanbul", "C) Mersin", "D) IndexOutOfRangeException hatası verir" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Adana 0. indekstedir ve yerinde kalır.", "Neden Yanlış (C): 1. indeksteki \"Mersin\" silindiği için sonraki eleman olan \"İstanbul\" sola kayarak 1. indekse yerleşir.", "Neden Yanlış (D): Listede 3 eleman olduğu için 1. indeks geçerlidir ve silme sonrası 2 eleman kalır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 23,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir sınıf içinde aynı isimde ancak farklı parametre sayılarına veya tiplerine sahip birden fazla yapıcı metot (Constructor) tanımlanmasına nesne tabanlı programlamada ne ad verilir?",
                    SikA = "Kalıtım (Inheritance)",
                    SikB = "Aşırı Yükleme (Constructor Overloading)",
                    SikC = "Soyutlama (Abstraction)",
                    SikD = "Arayüz Uygulama (Interface Implementation)",
                    Secenekler = new[] { "A) Kalıtım (Inheritance)", "B) Aşırı Yükleme (Constructor Overloading)", "C) Soyutlama (Abstraction)", "D) Arayüz Uygulama (Interface Implementation)" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Kalıtım bir sınıfın özelliklerini başka bir alt sınıfa aktarmasıdır.", "Neden Yanlış (C): Soyutlama karmaşık detayları gizleyip temel arayüzü sunmaktır.", "Neden Yanlış (D): Arayüz uygulama bir interface sözleşmesindeki metotları sınıfa yazmaktır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 24,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Yapıcı metot (Constructor) içinde parametre adı ile sınıf alanının adı aynı olduğunda (depo), sınıf alanını parametreden ayırmak için hangi anahtar sözcük kullanılır?",
                    SikA = "base.depo",
                    SikB = "this.depo",
                    SikC = "static.depo",
                    SikD = "new.depo",
                    Secenekler = new[] { "A) base.depo", "B) this.depo", "C) static.depo", "D) new.depo" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): base anahtar sözcüğü mevcut sınıfın değil, kalıtım alınan üst (ata) sınıfın üyelerine erişir.", "Neden Yanlış (C): static bir nesne referansı değildir ve bu şekilde nokta notasyonuyla kullanılmaz.", "Neden Yanlış (D): new yeni nesne örneği oluşturmak için kullanılır, mevcut örneği göstermez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 25,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Aşağıdaki C# ifadelerinden hangisi kullanıcıya \"Evet / Hayır\" seçenekli bir onay penceresi gösterir ve kullanıcının \"Evet\" düğmesine basıp basmadığını kontrol eder?",
                    SikA = "MessageBox.Show(\"Silinsin mi?\") == true",
                    SikB = "MessageBox.Show(\"Silinsin mi?\", \"Onay\", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes",
                    SikC = "MessageBox.Confirm(\"Silinsin mi?\")",
                    SikD = "Console.ReadLine() == \"Yes\"",
                    Secenekler = new[] { "A) MessageBox.Show(\"Silinsin mi?\") == true", "B) MessageBox.Show(\"Silinsin mi?\", \"Onay\", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes", "C) MessageBox.Confirm(\"Silinsin mi?\")", "D) Console.ReadLine() == \"Yes\"" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): MessageBox.Show() bool değil DialogResult enum değeri döndürür.", "Neden Yanlış (C): Windows Forms MessageBox sınıfında Confirm adında bir metot yoktur.", "Neden Yanlış (D): Console.ReadLine() konsol uygulamaları içindir, masaüstü penceresi açmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 26,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "ComboBox kontrolünde kullanıcının listede olmayan rastgele bir metni klavyeden yazmasını engellemek ve yalnızca açılır listedeki öğelerden seçim yapmasını sağlamak için DropDownStyle özelliği ne olmalıdır?",
                    SikA = "ComboBoxStyle.Simple",
                    SikB = "ComboBoxStyle.DropDownList",
                    SikC = "ComboBoxStyle.DropDown",
                    SikD = "ComboBoxStyle.ReadOnly",
                    Secenekler = new[] { "A) ComboBoxStyle.Simple", "B) ComboBoxStyle.DropDownList", "C) ComboBoxStyle.DropDown", "D) ComboBoxStyle.ReadOnly" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Simple modunda metin kutusu her zaman açıktır ve kullanıcı serbest metin yazabilir.", "Neden Yanlış (C): Varsayılan DropDown modunda kullanıcı açılır listeye ek olarak serbest metin girebilir.", "Neden Yanlış (D): ComboBoxStyle enum'ında ReadOnly diye bir seçenek bulunmamaktadır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 27,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir TextBox kontrolünden alınan metnin başındaki ve sonundaki gereksiz boşlukları temizlemek için kullanılan metot hangisidir?",
                    SikA = "txtAd.Text.Split()",
                    SikB = "txtAd.Text.Trim()",
                    SikC = "txtAd.Text.Clear()",
                    SikD = "txtAd.Text.Replace(\" \", \"\")",
                    Secenekler = new[] { "A) txtAd.Text.Split()", "B) txtAd.Text.Trim()", "C) txtAd.Text.Clear()", "D) txtAd.Text.Replace(\" \", \"\")" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Split() metni belirli bir ayırıcıya göre parçalayıp string dizisine dönüştürür.", "Neden Yanlış (C): string tipinde Clear() metodu yoktur; tüm kutuyu silmek için txtAd.Clear() kullanılır.", "Neden Yanlış (D): Replace(\" \", \"\") iki kelimeli etkinlik adlarının ortasındaki geçerli boşluğu da siler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 28,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "string.IsNullOrWhiteSpace(metin) metodunun string.IsNullOrEmpty(metin) metodundan temel farkı nedir?",
                    SikA = "Sadece sayısal değerleri kontrol eder.",
                    SikB = "Kullanıcı yalnızca boşluk (space/tab) tuşlarına basmışsa bile true döndürerek boş girişi yakalar.",
                    SikC = "Metni büyük harfe çevirir.",
                    SikD = "Null değerlerde hata fırlatır.",
                    Secenekler = new[] { "A) Sadece sayısal değerleri kontrol eder.", "B) Kullanıcı yalnızca boşluk (space/tab) tuşlarına basmışsa bile true döndürerek boş girişi yakalar.", "C) Metni büyük harfe çevirir.", "D) Null değerlerde hata fırlatır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Metinsel (string) ifadelerin doluluk durumunu kontrol eder.", "Neden Yanlış (C): Metni değiştirmez, yalnızca bool sonuç döndürür.", "Neden Yanlış (D): Her iki metot da null güvenli (null-safe) çalışır ve hata fırlatmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 29,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Kullanıcıdan alınan string giris = \"25a\"; değerini programı çökertmeden tam sayıya dönüştürmeyi denemek için en güvenli C# yöntemi hangisidir?",
                    SikA = "int sayi = int.Parse(giris);",
                    SikB = "bool basarili = int.TryParse(giris, out int sayi);",
                    SikC = "int sayi = (int)giris;",
                    SikD = "int sayi = Convert.ToInt32(giris);",
                    Secenekler = new[] { "A) int sayi = int.Parse(giris);", "B) bool basarili = int.TryParse(giris, out int sayi);", "C) int sayi = (int)giris;", "D) int sayi = Convert.ToInt32(giris);" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): int.Parse geçersiz karakter (\"25a\") gördüğünde FormatException hatası fırlatıp programı durdurur.", "Neden Yanlış (C): C#'ta string tipi açık cast (int) ile doğrudan tam sayıya çevrilemez, derleme hatası verir.", "Neden Yanlış (D): Convert.ToInt32 de geçersiz metin girişinde FormatException istisnası üretir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 30,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Windows Forms doğrulama işlemlerinde kullanıcıya hangi kutuda hata olduğunu kırmızı yanıp sönen simgeyle göstermek için hangi bileşen kullanılır?",
                    SikA = "Timer",
                    SikB = "ErrorProvider",
                    SikC = "ProgressBar",
                    SikD = "NumericUpDown",
                    Secenekler = new[] { "A) Timer", "B) ErrorProvider", "C) ProgressBar", "D) NumericUpDown" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Timer belirli zaman aralıklarında kod çalıştırmak için kullanılır.", "Neden Yanlış (C): ProgressBar uzun süren işlemlerin ilerleme yüzdesini gösterir.", "Neden Yanlış (D): NumericUpDown yukarı/aşağı oklarla sayı girişi alınan kontrol bileşenidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 31,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "List<int> notlar = new List<int> { 40, 75, 90, 55 }; listesi üzerinde foreach döngüsü dönerken döngü gövdesinde notlar.Remove(40); çağrılırsa ne olur?",
                    SikA = "40 silinir ve döngü sorunsuz devam eder.",
                    SikB = "InvalidOperationException (\"Collection was modified\") hatası fırlatılır.",
                    SikC = "Tüm liste temizlenir.",
                    SikD = "Derleyici sözdizimi hatası verir.",
                    Secenekler = new[] { "A) 40 silinir ve döngü sorunsuz devam eder.", "B) InvalidOperationException (\"Collection was modified\") hatası fırlatılır.", "C) Tüm liste temizlenir.", "D) Derleyici sözdizimi hatası verir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): foreach numaralandırıcısı koleksiyon boyutu döngü sırasında değiştiğinde güvenlik gereği durur.", "Neden Yanlış (C): Koleksiyon temizlenmez, çalışma zamanı istisnası fırlatılır.", "Neden Yanlış (D): Kod derlenir ancak çalışma zamanında (runtime) hata verir; silme için ters for döngüsü veya RemoveAll() kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 32,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Aşağıdaki C# sınıf tanımında public int Sayi { get { return etkinlikler.Count; } } özelliği ile public int Sayi() metodu arasındaki fark nedir?",
                    SikA = "Özellik çağrılırken parantez () kullanılmaz (depo.Sayi), metot çağrılırken parantez kullanılır (depo.Sayi()).",
                    SikB = "Metotlar tam sayı döndüremez.",
                    SikC = "Özellikler private listelere erişemez.",
                    SikD = "İkisi de aynı sözdizimiyle çağrılır.",
                    Secenekler = new[] { "A) Özellik çağrılırken parantez () kullanılmaz (depo.Sayi), metot çağrılırken parantez kullanılır (depo.Sayi()).", "B) Metotlar tam sayı döndüremez.", "C) Özellikler private listelere erişemez.", "D) İkisi de aynı sözdizimiyle çağrılır." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (B): Metotlar int dahil tüm veri tiplerini döndürebilir.", "Neden Yanlış (C): Aynı sınıf içinde tanımlanan özellikler private alanlara doğrudan erişebilir.", "Neden Yanlış (D): Özelliklere alan gibi parantezsiz erişilirken metotlar mutlaka parantez ile çağrılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 33,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "C# dilinde bir metodun parametre listesinde params int[] sayilar anahtar sözcüğünün kullanılması ne sağlar?",
                    SikA = "Metodun yalnızca tek bir sayı almasını",
                    SikB = "Metoda virgülle ayrılmış değişken sayıda argüman (örneğin Topla(1, 2, 3, 4)) gönderilebilmesini",
                    SikC = "Parametrelerin değiştirilemez olmasını",
                    SikD = "Metodun asenkron çalışmasını",
                    Secenekler = new[] { "A) Metodun yalnızca tek bir sayı almasını", "B) Metoda virgülle ayrılmış değişken sayıda argüman (örneğin Topla(1, 2, 3, 4)) gönderilebilmesini", "C) Parametrelerin değiştirilemez olmasını", "D) Metodun asenkron çalışmasını" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): params tek değil, sıfır veya daha fazla sayıda argüman kabul edilmesini sağlar.", "Neden Yanlış (C): Salt okunurluk için in veya readonly kullanılır.", "Neden Yanlış (D): Asenkron metotlar için async ve Task anahtar sözcükleri kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 34,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "List<Etkinlik> koleksiyonunda belirli bir koşula uyan ilk elemanı bulmak, bulamazsa null döndürmek için kullanılan LINQ veya liste metodu hangisidir?",
                    SikA = "First()",
                    SikB = "FirstOrDefault() (veya Find())",
                    SikC = "Count()",
                    SikD = "AddRange()",
                    Secenekler = new[] { "A) First()", "B) FirstOrDefault() (veya Find())", "C) Count()", "D) AddRange()" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): First() eşleşen eleman bulamadığında null döndürmez, InvalidOperationException hatası fırlatır.", "Neden Yanlış (C): Count() nesne değil, eleman sayısını tam sayı olarak döndürür.", "Neden Yanlış (D): AddRange() arama yapmaz, listeye toplu eleman ekler." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 35,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Nesne tabanlı programlamada bir sınıfın başka bir sınıftan özellik ve metotları devralması için C#'ta hangi sözdizimi kullanılır?",
                    SikA = "class Seminer extends Etkinlik",
                    SikB = "class Seminer : Etkinlik",
                    SikC = "class Seminer implements Etkinlik",
                    SikD = "class Seminer -> Etkinlik",
                    Secenekler = new[] { "A) class Seminer extends Etkinlik", "B) class Seminer : Etkinlik", "C) class Seminer implements Etkinlik", "D) class Seminer -> Etkinlik" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): extends anahtar sözcüğü Java diline aittir, C#'ta geçersizdir.", "Neden Yanlış (C): implements Java sözdizimidir; C#'ta hem kalıtım hem arayüz uygulaması iki nokta (:) ile yapılır.", "Neden Yanlış (D): Ok operatörü (->) pointer erişimi veya lambda ifadelerinde kullanılır, kalıtım belirtmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 36,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Üst sınıfta virtual olarak tanımlanan bir metodun alt sınıfta farklı bir davranışla yeniden yazılması için alt sınıfta hangi anahtar sözcük kullanılır?",
                    SikA = "override",
                    SikB = "static",
                    SikC = "abstract",
                    SikD = "readonly",
                    Secenekler = new[] { "A) override", "B) static", "C) abstract", "D) readonly" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (B): static metotlar geçersiz kılınamaz (override edilemez).", "Neden Yanlış (C): abstract gövdesiz soyut tanım içindir; mevcut virtual metodu ezmek için override gerekir.", "Neden Yanlış (D): readonly yalnızca alanlara (field) uygulanır, metotlarda kullanılmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 37,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Ortak grup GitHub deposunda aynı anda çalışan iki öğrenciden ikincisi git push yaptığında ! [rejected] main -> main (fetch first) uyarısı alırsa ne anlama gelir?",
                    SikA = "Öğrencinin yerel commit'leri tamamen silinmiştir.",
                    SikB = "Uzak depoda (GitHub'da) başka bir arkadaşının daha önce gönderdiği yeni commit'ler vardır; önce git pull ile bunları çekip birleştirmek gerekir.",
                    SikC = "Depo silinmiştir.",
                    SikD = "İnternet bağlantısı kalıcı olarak kopmuştur.",
                    Secenekler = new[] { "A) Öğrencinin yerel commit'leri tamamen silinmiştir.", "B) Uzak depoda (GitHub'da) başka bir arkadaşının daha önce gönderdiği yeni commit'ler vardır; önce git pull ile bunları çekip birleştirmek gerekir.", "C) Depo silinmiştir.", "D) İnternet bağlantısı kalıcı olarak kopmuştur." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Yerel commit'ler güvendedir ve silinmemiştir; yalnızca uzak depoyla senkronizasyon beklenmektedir.", "Neden Yanlış (C): Depo aktiftir, sadece yerel dal uzak dalın gerisinde kalmıştır.", "Neden Yanlış (D): GitHub sunucusu yanıt vermiş ve uzak dalda yeni değişiklikler olduğunu bildirmiştir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 38,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "git pull çalıştırıldığında fatal: Need to specify how to reconcile divergent branches hatası alınıyorsa, birleştirme stratejisini ayarlamak için hangi komut çalıştırılmalıdır?",
                    SikA = "git init --force",
                    SikB = "git config pull.rebase false",
                    SikC = "git rm -rf .",
                    SikD = "git clone --reset",
                    Secenekler = new[] { "A) git init --force", "B) git config pull.rebase false", "C) git rm -rf .", "D) git clone --reset" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): git init mevcut depoyu yeniden başlatır, dal birleştirme ayarını çözmez.", "Neden Yanlış (C): git rm -rf . depodaki tüm takip edilen dosyaları siler, veri kaybına yol açar.", "Neden Yanlış (D): git clone yeni depo kopyalamak içindir ve --reset diye bir parametresi yoktur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 39,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Visual Studio C# projelerinde bin/, obj/ ve .vs/ klasörlerinin .gitignore dosyasına eklenmesinin temel sebebi nedir?",
                    SikA = "Kaynak kod dosyalarını (.cs) gizlemek",
                    SikB = "Derleme sırasında otomatik üretilen ikili dosyaların ve kişisel IDE önbelleklerinin depoyu şişirmesini ve gereksiz çakışmaları önlemek",
                    SikC = "GitHub'ın projeyi derlemesini hızlandırmak",
                    SikD = "Program.cs dosyasını silmek",
                    Secenekler = new[] { "A) Kaynak kod dosyalarını (.cs) gizlemek", "B) Derleme sırasında otomatik üretilen ikili dosyaların ve kişisel IDE önbelleklerinin depoyu şişirmesini ve gereksiz çakışmaları önlemek", "C) GitHub'ın projeyi derlemesini hızlandırmak", "D) Program.cs dosyasını silmek" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Kaynak kod dosyaları (.cs) mutlaka depoya gönderilmelidir; bin/obj derlenmiş çıktılardır.", "Neden Yanlış (C): .gitignore yalnızca Git sürüm kontrolünün hangi dosyaları izlemeyeceğini belirler.", "Neden Yanlış (D): Program.cs giriş noktasıdır ve hiçbir zaman yok sayılmamalıdır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 40,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DateTime.Today ile DateTime.Now arasındaki temel fark nedir?",
                    SikA = "DateTime.Today günün tarihini saat 00:00:00 olarak verir; DateTime.Now ise o anki saat, dakika ve saniyeyi de içerir.",
                    SikB = "DateTime.Today dünün tarihini döndürür.",
                    SikC = "DateTime.Now yalnızca yılı döndürür.",
                    SikD = "İkisi de metin (string) tipindedir.",
                    Secenekler = new[] { "A) DateTime.Today günün tarihini saat 00:00:00 olarak verir; DateTime.Now ise o anki saat, dakika ve saniyeyi de içerir.", "B) DateTime.Today dünün tarihini döndürür.", "C) DateTime.Now yalnızca yılı döndürür.", "D) İkisi de metin (string) tipindedir." },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (B): DateTime.Today bugünün tarihini verir; dün için DateTime.Today.AddDays(-1) kullanılır.", "Neden Yanlış (C): Sadece yıl için DateTime.Now.Year özelliği kullanılır.", "Neden Yanlış (D): Her ikisi de DateTime yapısındadır; metne çevirmek için .ToString() gerekir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 41,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Tarih.ToString(\"dd.MM.yyyy\") formatlama ifadesinde MM harflerinin büyük yazılmasının nedeni nedir?",
                    SikA = "Küçük mm dakika (minute) bilgisini temsil ederken, büyük MM ay (month) bilgisini temsil ettiği için",
                    SikB = "C#'ta tüm format harfleri büyük yazılmak zorunda olduğu için",
                    SikC = "Sadece 2000 yılından sonraki tarihlerde çalıştığı için",
                    SikD = "Haftanın gün adını yazdırmak için",
                    Secenekler = new[] { "A) Küçük mm dakika (minute) bilgisini temsil ederken, büyük MM ay (month) bilgisini temsil ettiği için", "B) C#'ta tüm format harfleri büyük yazılmak zorunda olduğu için", "C) Sadece 2000 yılından sonraki tarihlerde çalıştığı için", "D) Haftanın gün adını yazdırmak için" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (B): Gün (dd) ve yıl (yyyy) küçük harfle yazılır; yalnızca ay (MM) dakika ile karışmaması için büyüktür.", "Neden Yanlış (C): Tüm geçerli DateTime aralıklarında aynı şekilde çalışır.", "Neden Yanlış (D): Haftanın gün adı için \"dddd\" format belirteci kullanılır." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 42,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir form üzerindeki NumericUpDown kontrolünden alınan nudKontenjan.Value özelliğinin varsayılan veri tipi nedir ve int özelliğe atanırken ne yapılmalıdır?",
                    SikA = "string tipindedir; int.Parse() yapılmalıdır.",
                    SikB = "decimal tipindedir; (int)nudKontenjan.Value şeklinde açık tür dönüşümü (cast) yapılmalıdır.",
                    SikC = "bool tipindedir; dönüşüm gerekmez.",
                    SikD = "int tipindedir; doğrudan atanır.",
                    Secenekler = new[] { "A) string tipindedir; int.Parse() yapılmalıdır.", "B) decimal tipindedir; (int)nudKontenjan.Value şeklinde açık tür dönüşümü (cast) yapılmalıdır.", "C) bool tipindedir; dönüşüm gerekmez.", "D) int tipindedir; doğrudan atanır." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): NumericUpDown.Value metin değil sayısal decimal tipindedir.", "Neden Yanlış (C): Mantıksal değer değil ondalıklı sayı tutar.", "Neden Yanlış (D): decimal'dan int'e örtük dönüşüm olmadığı için (int) cast yapılmazsa derleme hatası oluşur." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 43,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "CheckBox kontrolünün işaretli olup olmadığını kontrol eden ve bool değer döndüren özellik hangisidir?",
                    SikA = "chkUcretsiz.Selected",
                    SikB = "chkUcretsiz.Checked",
                    SikC = "chkUcretsiz.Text",
                    SikD = "chkUcretsiz.Enabled",
                    Secenekler = new[] { "A) chkUcretsiz.Selected", "B) chkUcretsiz.Checked", "C) chkUcretsiz.Text", "D) chkUcretsiz.Enabled" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): CheckBox sınıfında Selected adında bir özellik yoktur.", "Neden Yanlış (C): Text kutunun yanındaki etiket yazısını metin olarak tutar.", "Neden Yanlış (D): Enabled kontrolün tıklanabilir olup olmadığını belirler, işaret durumunu vermez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 44,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir metodun içinde try { ... } catch (FormatException ex) { ... } bloğu kullanılmasının temel amacı nedir?",
                    SikA = "Kodun daha hızlı çalışmasını sağlamak",
                    SikB = "Biçim dönüşümü sırasında oluşabilecek çalışma zamanı hatalarını yakalayarak uygulamanın kontrolsüz çökmesini önlemek",
                    SikC = "Derleme hatalarını gizlemek",
                    SikD = "Döngü sayısını artırmak",
                    Secenekler = new[] { "A) Kodun daha hızlı çalışmasını sağlamak", "B) Biçim dönüşümü sırasında oluşabilecek çalışma zamanı hatalarını yakalayarak uygulamanın kontrolsüz çökmesini önlemek", "C) Derleme hatalarını gizlemek", "D) Döngü sayısını artırmak" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Hata yakalama blokları hız artışı sağlamaz, hata dayanıklılığı (fault tolerance) sunar.", "Neden Yanlış (C): Sözdizimi ve derleme hataları kod çalışmadan önce oluşur, try-catch ile yakalanamaz.", "Neden Yanlış (D): Döngü iterasyon sayısını değiştirmez." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 45,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Aşağıdaki C# kodunun ekran çıktısı veya sonucu ne olur? List<int> sayilar = new List<int> { 10, 20, 30 }; sayilar.Add(40); sayilar.Remove(20); int sonuc = sayilar[1] + sayilar.Count;",
                    SikA = "23",
                    SikB = "33",
                    SikC = "14",
                    SikD = "43",
                    Secenekler = new[] { "A) 23", "B) 33", "C) 14", "D) 43" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): 20 silindikten sonra liste {10, 30, 40} olur; 1. indeksteki eleman 20 değil 30'dur.", "Neden Yanlış (C): 0. indeks (10) ile eleman sayısı (4) toplanmıştır, ancak 20 silindiği için Count 3'tür.", "Neden Yanlış (D): 40 sayısı 2. indekstedir; 1. indekste 30 yer alır (30 + 3 = 33)." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 46,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "Bir sınıfta tanımlanan readonly bir alana (örneğin private readonly EtkinlikDeposu depo;) değer ne zaman atanabilir?",
                    SikA = "Programın her yerinde istenildiği kadar",
                    SikB = "Yalnızca alanın tanımlandığı satırda veya sınıfın yapıcı metodunda (Constructor)",
                    SikC = "Sadece FormClosed olayında",
                    SikD = "Hiçbir zaman değer atanamaz",
                    Secenekler = new[] { "A) Programın her yerinde istenildiği kadar", "B) Yalnızca alanın tanımlandığı satırda veya sınıfın yapıcı metodunda (Constructor)", "C) Sadece FormClosed olayında", "D) Hiçbir zaman değer atanamaz" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Yapıcı metot tamamlandıktan sonra readonly alanın referansı değiştirilemez.", "Neden Yanlış (C): Olay metotları içinde readonly alana yeniden atama yapılırsa derleyici hata verir.", "Neden Yanlış (D): Tanım anında veya yapıcı metot içinde ilk değer ataması yapılabilir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 47,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "FrmEtkinlikEkle formunda hem \"Yeni Etkinlik Ekle\" hem de \"Etkinliği Düzenle\" senaryolarını tek formda yönetmek için kullanılan tasarım yaklaşımı hangisidir?",
                    SikA = "İki ayrı proje oluşturmak",
                    SikB = "Form sınıfına iki farklı yapıcı metot (biri yalnızca depo alan, diğeri depo ve duzenlenecek nesnesini alan) yazmak",
                    SikC = "Tüm kontrolleri silip yeniden çizmek",
                    SikD = "Formun adını her seferinde değiştirmek",
                    Secenekler = new[] { "A) İki ayrı proje oluşturmak", "B) Form sınıfına iki farklı yapıcı metot (biri yalnızca depo alan, diğeri depo ve duzenlenecek nesnesini alan) yazmak", "C) Tüm kontrolleri silip yeniden çizmek", "D) Formun adını her seferinde değiştirmek" },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): Aynı arayüz için iki proje açmak kod tekrarına ve bakım zorluğuna yol açar.", "Neden Yanlış (C): Kontroller aynıdır; yalnızca düzenleme modunda kutular mevcut nesne verileriyle doldurulur.", "Neden Yanlış (D): Sınıf adını değiştirmek mümkün değildir, yalnızca başlık çubuğu metni (Text) güncellenir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 48,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "DataGridView kontrolünde kullanıcının hücre içindeki metni doğrudan çift tıklayıp değiştirmesini engellemek ve satırın tamamını tek parça seçmesini sağlamak için hangi özellikler ayarlanmalıdır?",
                    SikA = "ReadOnly = true ve SelectionMode = DataGridViewSelectionMode.FullRowSelect",
                    SikB = "Enabled = false",
                    SikC = "Visible = false",
                    SikD = "AllowUserToAddRows = true",
                    Secenekler = new[] { "A) ReadOnly = true ve SelectionMode = DataGridViewSelectionMode.FullRowSelect", "B) Enabled = false", "C) Visible = false", "D) AllowUserToAddRows = true" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (B): Enabled = false yapılırsa kullanıcı tabloda satır seçemez ve kaydırma çubuklarını kullanamaz.", "Neden Yanlış (C): Visible = false tabloyu ekrandan tamamen gizler.", "Neden Yanlış (D): AllowUserToAddRows = true tablonun en altına boş satır ekler, düzenlemeyi kapatmaz." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 49,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "C# dilinde bir metodun kendi kendini belirli bir durma koşuluna ulaşana kadar çağırmasına ne ad verilir?",
                    SikA = "Özyineleme (Recursion)",
                    SikB = "Kapsülleme (Encapsulation)",
                    SikC = "Çok Biçimlilik (Polymorphism)",
                    SikD = "Serileştirme (Serialization)",
                    Secenekler = new[] { "A) Özyineleme (Recursion)", "B) Kapsülleme (Encapsulation)", "C) Çok Biçimlilik (Polymorphism)", "D) Serileştirme (Serialization)" },
                    DogruHarf = "A",
                    DogruIndeks = 0,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (B): Kapsülleme sınıf verilerini erişim belirleyicilerle koruma altına almaktır.", "Neden Yanlış (C): Çok biçimlilik aynı arayüz veya üst sınıf üzerinden farklı alt sınıf davranışları sergilemektir.", "Neden Yanlış (D): Serileştirme nesneleri dosya veya ağ aktarım formatına dönüştürme işlemidir." }
                },
                new HavuzSoruKaydi
                {
                    SoruNo = 50,
                    Disiplin = "GorselProgramlama",
                    Zorluk = "Ara Sınav",
                    SoruMetni = "FrmEtkinlikEkle formunda kullanıcı \"Kaydet\" düğmesine bastığında Dogrula() metodu false döndürürse ne yapılmalıdır?",
                    SikA = "DialogResult = DialogResult.OK; atanıp form kapatılmalıdır.",
                    SikB = "return; ile metottan çıkılmalı, hatalı veriyle nesne oluşturulmamalı ve form kullanıcı düzeltme yapana kadar açık kalmalıdır.",
                    SikC = "Uygulama tamamen sonlandırılmalıdır.",
                    SikD = "Hatalı alanlar boş bırakılarak nesne kaydedilmelidir.",
                    Secenekler = new[] { "A) DialogResult = DialogResult.OK; atanıp form kapatılmalıdır.", "B) return; ile metottan çıkılmalı, hatalı veriyle nesne oluşturulmamalı ve form kullanıcı düzeltme yapana kadar açık kalmalıdır.", "C) Uygulama tamamen sonlandırılmalıdır.", "D) Hatalı alanlar boş bırakılarak nesne kaydedilmelidir." },
                    DogruHarf = "B",
                    DogruIndeks = 1,
                    YanlisSecenekAciklamalari = new[] { "Neden Yanlış (A): DialogResult.OK atanırsa form kapanır ve ana form geçersiz veya null nesneyle işlem yapmaya çalışır.", "Neden Yanlış (C): Form doğrulama hatası uygulamanın kapatılmasını gerektirmez.", "Neden Yanlış (D): Doğrulamanın amacı zaten bozuk veya eksik verinin depoya girmesini engellemektir." }
                },
            };
        }
    }
}