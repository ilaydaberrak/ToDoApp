public class Kart
{
    public string Baslik { get; set; }
    public string Icerik { get; set; }
    public Kisi AtananKisi { get; set; }
    public Buyukluk Buyukluk { get; set; }

    public Kart(string baslik, string icerik, Kisi atananKisi, Buyukluk buyukluk)
    {
        Baslik = baslik;
        Icerik = icerik;
        AtananKisi = atananKisi;
        Buyukluk = buyukluk;
    }
}
