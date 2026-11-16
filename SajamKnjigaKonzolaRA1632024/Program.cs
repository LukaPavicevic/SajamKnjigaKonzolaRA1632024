using System;
using SajamKnjigaKonzolaRA1632024.ConsoleView;
using SajamKnjigaKonzolaRA1632024.DAO;

namespace SajamKnjigaKonzolaRA1632024
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Inicijalizacija DAO objekata
            PosetilacDAO posetilacDAO = new PosetilacDAO();
            AutorDAO autorDAO = new AutorDAO();
            KnjigaDAO knjigaDAO = new KnjigaDAO();
            IzdavacDAO izdavacDAO = new IzdavacDAO();
            KupovinaDAO kupovinaDAO = new KupovinaDAO();
            AdresaDAO adresaDAO = new AdresaDAO();

            // Inicijalizacija ConsoleView objekata
            PosetilacConsoleView posetilacView = new PosetilacConsoleView(posetilacDAO);
            AutorConsoleView autorView = new AutorConsoleView(autorDAO);
            KnjigaConsoleView knjigaView = new KnjigaConsoleView(knjigaDAO);
            IzdavacConsoleView izdavacView = new IzdavacConsoleView(izdavacDAO);
            KupovinaConsoleView kupovinaView = new KupovinaConsoleView(kupovinaDAO);
            AdresaConsoleView adresaView = new AdresaConsoleView(adresaDAO);

            while (true)
            {
                Console.WriteLine("\n=== SAJAM KNJIGA - GLAVNI MENI (1. KONTROLNA TACKA) ===");
                Console.WriteLine("1. Posetioci");
                Console.WriteLine("2. Autori");
                Console.WriteLine("3. Knjige");
                Console.WriteLine("4. Izdavaci");
                Console.WriteLine("5. Kupovine");
                Console.WriteLine("6. Adrese");
                Console.WriteLine("0. Izlaz");
                Console.Write("Izbor: ");

                string? izbor = Console.ReadLine();
                switch (izbor)
                {
                    case "1": posetilacView.RunMenu(); break;
                    case "2": autorView.RunMenu(); break;
                    case "3": knjigaView.RunMenu(); break;
                    case "4": izdavacView.RunMenu(); break;
                    case "5": kupovinaView.RunMenu(); break;
                    case "6": adresaView.RunMenu(); break;
                    case "0":
                        Console.WriteLine("Izlaz iz aplikacije.");
                        return;
                    default:
                        Console.WriteLine("Nepoznata opcija! Pokusajte ponovo.");
                        break;
                }
            }
        }
    }
}