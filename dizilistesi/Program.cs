using System;
using System.Collections.Generic;
using System.Linq;

namespace PatikaflixDiziler
{
    public class Dizi
    {
        public string Ad { get; set; }
        public int YapimYili { get; set; }
        public string Tur { get; set; }
        public int BaslamaYili { get; set; }
        public string Yonetmen { get; set; }
        public string Platform { get; set; }
    }

    public class KomediDizi
    {
        public string Ad { get; set; }
        public string Tur { get; set; }
        public string Yonetmen { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            List<Dizi> diziler = new List<Dizi>();

            Console.WriteLine("📺 Patikaflix Diziler Platformu");

            while (true)
            {
                Dizi yeniDizi = new Dizi();

                Console.Write("\nDizi Adı: ");
                yeniDizi.Ad = Console.ReadLine()?.Trim();

                Console.Write("Yapım Yılı: ");
                if (!int.TryParse(Console.ReadLine(), out int yapimYili))
                {
                    Console.WriteLine("Geçersiz yıl, tekrar deneyin.");
                    continue;
                }
                yeniDizi.YapimYili = yapimYili;

                Console.Write("Türü: ");
                yeniDizi.Tur = Console.ReadLine()?.Trim();

                Console.Write("Yayınlanmaya Başlama Yılı: ");
                if (!int.TryParse(Console.ReadLine(), out int baslamaYili))
                {
                    Console.WriteLine("Geçersiz yıl, tekrar deneyin.");
                    continue;
                }
                yeniDizi.BaslamaYili = baslamaYili;

                Console.Write("Yönetmen: ");
                yeniDizi.Yonetmen = Console.ReadLine()?.Trim();

                Console.Write("Yayınlandığı İlk Platform: ");
                yeniDizi.Platform = Console.ReadLine()?.Trim();

                diziler.Add(yeniDizi);

                Console.Write("\nYeni bir dizi eklemek ister misiniz? (E/H): ");
                string cevap = Console.ReadLine()?.Trim().ToUpper();
                if (cevap != "E") break;
            }

            // Komedi dizilerini filtrele ve yeni liste oluştur
            var komediListesi = diziler
                .Where(d => d.Tur != null && d.Tur.ToLower().Contains("komedi"))
                .Select(d => new KomediDizi
                {
                    Ad = d.Ad,
                    Tur = d.Tur,
                    Yonetmen = d.Yonetmen
                })
                .OrderBy(d => d.Ad)
                .ThenBy(d => d.Yonetmen)
                .ToList();

            // Komedi dizilerini yazdır
            Console.WriteLine("\n🎭 Komedi Dizileri Listesi:");
            foreach (var dizi in komediListesi)
            {
                Console.WriteLine($"- Dizi Adı: {dizi.Ad}");
                Console.WriteLine($"  Türü: {dizi.Tur}");
                Console.WriteLine($"  Yönetmen: {dizi.Yonetmen}\n");
            }

            Console.WriteLine("✅ Program tamamlandı.");
        }
    }
}
