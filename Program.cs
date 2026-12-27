Console.Write("Adınız:");
string Ad=Console.ReadLine() ?? "";
Console.WriteLine($"Hoşgeldin {Ad}");
Console.Write("Hangi Şehirde Yaşıyorsun:");
string Sehir=Console.ReadLine()??"";
Console.WriteLine($"Merhaba {Ad},{Sehir}'den selamlar.");
List<string> harcamalar = new List<string>();
List<decimal> tutari =new List<decimal>();
while (true)
{
    Console.WriteLine("1) Ekle 2) Listele 3) Toplam 4) Çıkış");
    Console.Write("İşleminizi seçiniz: ");
    string secim = Console.ReadLine() ?? "";

    switch (secim)
    {
        case "1":
    Console.WriteLine("Harcamanın adı nedir");
    string harcama = Console.ReadLine() ?? "";

    Console.WriteLine("Tutarı nedir");
    string yazi = Console.ReadLine() ?? "";

    if (decimal.TryParse(yazi, out decimal tutar))
    {
        harcamalar.Add(harcama);
        tutari.Add(tutar);
        Console.WriteLine($"Eklendi: {harcama}, {tutar} TL");
    }
    else
    {
        Console.WriteLine("Geçersiz tutar");
    }
    break;
        case "2":
            for(int i=0; i < harcamalar.Count; i++)
            {
                Console.WriteLine($"{harcamalar[i]} tutarı: {tutari[i]}TL.");
            }
            break;
            
        case "3":
            Console.WriteLine("Toplam seçildi");
            break;
        case "4":
            return;
        default:
            Console.WriteLine("Geçersiz seçim");
            break;
    }
}
