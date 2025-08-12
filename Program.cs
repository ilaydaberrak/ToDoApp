using System;

class Program
{
    static void Main(string[] args)
    {
        Board board = new Board();

        while (true)
        {
            Console.WriteLine("Lütfen yapmak istediğiniz işlemi seçiniz :)");
            Console.WriteLine("*******************************************");
            Console.WriteLine("(1) Board Listelemek");
            Console.WriteLine("(2) Board'a Kart Eklemek");
            Console.WriteLine("(3) Board'dan Kart Silmek");
            Console.WriteLine("(4) Kart Taşımak");
            Console.WriteLine("(0) Çıkış");

            string secim = Console.ReadLine() ?? "";

            switch (secim)
            {
                case "1":
                    board.BoardListele();
                    break;
                case "2":
                    board.KartEkle();
                    break;
                case "3":
                    board.KartSil();
                    break;
                case "4":
                    board.KartTasi();
                    break;
                case "0":
                    Console.WriteLine("Programdan çıkılıyor...");
                    return;
                default:
                    Console.WriteLine("Hatalı seçim yaptınız!");
                    break;
            }

            Console.WriteLine("\nDevam etmek için bir tuşa basın...");
            Console.ReadKey();
            Console.Clear();
        }
    }
}
