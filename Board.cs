using System;
using System.Collections.Generic;
using System.Linq;

public class Board
{
    public List<Kart> TodoLine { get; set; }
    public List<Kart> InProgressLine { get; set; }
    public List<Kart> DoneLine { get; set; }

    public Board()
    {
        TodoLine = new List<Kart>();
        InProgressLine = new List<Kart>();
        DoneLine = new List<Kart>();

        // Örnek kartlar (isteğe bağlı, silebilirsin)
        TodoLine.Add(new Kart("Alışveriş", "Market alışverişi yapılacak", new Kisi(1, "Ahmet"), Buyukluk.M));
        InProgressLine.Add(new Kart("Proje", "Matematik ödevi", new Kisi(2, "Mehmet"), Buyukluk.L));
        DoneLine.Add(new Kart("Kitap", "Roman bitti", new Kisi(3, "Ayşe"), Buyukluk.S));
    }

    public void BoardListele()
    {
        Console.WriteLine("TODO Line");
        ListeyiYazdir(TodoLine);

        Console.WriteLine("\nIN PROGRESS Line");
        ListeyiYazdir(InProgressLine);

        Console.WriteLine("\nDONE Line");
        ListeyiYazdir(DoneLine);
    }

    private void ListeyiYazdir(List<Kart> kartlar)
    {
        if (kartlar.Count == 0)
        {
            Console.WriteLine("\t~ BOŞ ~");
            return;
        }

        foreach (var kart in kartlar)
        {
            Console.WriteLine($"Başlık: {kart.Baslik}");
            Console.WriteLine($"İçerik: {kart.Icerik}");
            Console.WriteLine($"Atanan Kişi: {kart.AtananKisi?.Ad ?? "Bilinmiyor"}");
            Console.WriteLine($"Büyüklük: {kart.Buyukluk}");
            Console.WriteLine("-");
        }
    }

    public void KartEkle()
    {
        Console.Write("Başlık: ");
        string baslik = Console.ReadLine() ?? "";

        Console.Write("İçerik: ");
        string icerik = Console.ReadLine() ?? "";

        Console.Write("Kişi ID: ");
        if (!int.TryParse(Console.ReadLine(), out int kisiId) || !TakimUyeleri.Uyeler.ContainsKey(kisiId))
        {
            Console.WriteLine("Geçersiz ID!");
            return;
        }
        var kisi = new Kisi(kisiId, TakimUyeleri.Uyeler[kisiId]);

        Console.Write("Büyüklük (1-XS, 2-S, 3-M, 4-L, 5-XL): ");
        if (!int.TryParse(Console.ReadLine(), out int buyuklukId) || buyuklukId < 1 || buyuklukId > 5)
        {
            Console.WriteLine("Geçersiz büyüklük!");
            return;
        }
        var buyukluk = (Buyukluk)buyuklukId;

        TodoLine.Add(new Kart(baslik, icerik, kisi, buyukluk));
        Console.WriteLine("Kart eklendi!");
    }

    public void KartSil()
    {
        Console.Write("Silmek istediğiniz kart başlığı: ");
        string baslik = Console.ReadLine() ?? "";

        if (KartSilListeden(TodoLine, baslik) || KartSilListeden(InProgressLine, baslik) || KartSilListeden(DoneLine, baslik))
        {
            Console.WriteLine("Kart silindi!");
        }
        else
        {
            Console.WriteLine("Kart bulunamadı!");
        }
    }

    private bool KartSilListeden(List<Kart> liste, string baslik)
    {
        var kart = liste.FirstOrDefault(k => k.Baslik.Equals(baslik, StringComparison.OrdinalIgnoreCase));
        if (kart != null)
        {
            liste.Remove(kart);
            return true;
        }
        return false;
    }

    public void KartTasi()
    {
        Console.Write("Taşımak istediğiniz kart başlığı: ");
        string baslik = Console.ReadLine() ?? "";

        Kart? kart = FindKart(baslik, out List<Kart>? mevcutListe);
        if (kart == null || mevcutListe == null)
        {
            Console.WriteLine("Kart bulunamadı!");
            return;
        }

        Console.WriteLine("Hedef line seçin: (1-TODO, 2-IN PROGRESS, 3-DONE)");
        string hedef = Console.ReadLine() ?? "";
        // kart zaten mevcutListeden çıkarıldı inside FindKart? (biz burada çıkarıyoruz)
        // önce mevcutListeden çıkar:
        mevcutListe.Remove(kart);

        switch (hedef)
        {
            case "1":
                TodoLine.Add(kart);
                break;
            case "2":
                InProgressLine.Add(kart);
                break;
            case "3":
                DoneLine.Add(kart);
                break;
            default:
                Console.WriteLine("Geçersiz seçim! Kart geri alınıyor.");
                mevcutListe.Add(kart); // geri ekle
                return;
        }

        Console.WriteLine("Kart taşındı!");
    }

    // nullable dönüş ve nullable out param ile düzenlendi
    private Kart? FindKart(string baslik, out List<Kart>? liste)
    {
        foreach (var l in new[] { TodoLine, InProgressLine, DoneLine })
        {
            var kart = l.FirstOrDefault(k => k.Baslik.Equals(baslik, StringComparison.OrdinalIgnoreCase));
            if (kart != null)
            {
                liste = l;
                return kart;
            }
        }

        liste = null;
        return null;
    }
}
