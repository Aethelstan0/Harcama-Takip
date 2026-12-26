Console.Write("Adınız:");
string Ad=Console.ReadLine() ?? "";
Console.WriteLine($"Hoşgeldin {Ad}");
Console.Write("Hangi Şehirde Yaşıyorsun:");
string Sehir=Console.ReadLine()??"";
Console.WriteLine($"Merhaba {Ad},{Sehir}'den selamlar.");
