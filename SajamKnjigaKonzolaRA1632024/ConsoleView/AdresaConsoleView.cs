using System;
using SajamKnjigaKonzolaRA1632024.DAO;
using SajamKnjigaKonzolaRA1632024.Model;

namespace SajamKnjigaKonzolaRA1632024.ConsoleView
{
    public class AdresaConsoleView
    {
        private readonly AdresaDAO _dao;

        public AdresaConsoleView(AdresaDAO dao)
        {
            _dao = dao;
        }

        public void RunMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- UPRAVLJANJE ADRESAMA ---");
                Console.WriteLine("1. Prikazi sve adrese");
                Console.WriteLine("2. Dodaj adresu");
                Console.WriteLine("3. Izmeni adresu");
                Console.WriteLine("4. Obrisi adresu");
                Console.WriteLine("0. Nazad");
                Console.Write("Izbor: ");

                string? izbor = Console.ReadLine();
                switch (izbor)
                {
                    case "1": PrikaziSve(); break;
                    case "2": Dodaj(); break;
                    case "3": Izmeni(); break;
                    case "4": Obrisi(); break;
                    case "0": return;
                    default: Console.WriteLine("Nepoznata opcija!"); break;
                }
            }
        }

        private void PrikaziSve()
        {
            var lista = _dao.GetAll();
            if (lista.Count == 0) { Console.WriteLine("Nema unetih adresa."); return; }
            foreach (var a in lista) Console.WriteLine(a);
        }

        private Adresa UnesiPodatke()
        {
            Adresa a = new Adresa();
            Console.Write("Ulica: "); a.Ulica = Console.ReadLine() ?? "";
            Console.Write("Broj: "); a.Broj = Console.ReadLine() ?? "";
            Console.Write("Grad: "); a.Grad = Console.ReadLine() ?? "";
            Console.Write("Drzava: "); a.Drzava = Console.ReadLine() ?? "";
            return a;
        }

        private void Dodaj()
        {
            Adresa a = UnesiPodatke();
            _dao.Add(a);
            Console.WriteLine("Adresa uspesno dodata!");
        }

        private void Izmeni()
        {
            PrikaziSve();
            Console.Write("Unesite ID adrese za izmenu: ");
            int id = int.Parse(Console.ReadLine()!);
            if (_dao.GetById(id) == null) { Console.WriteLine("Adresa ne postoji."); return; }
            Adresa a = UnesiPodatke();
            a.Id = id;
            _dao.Update(a);
            Console.WriteLine("Adresa uspesno izmenjena!");
        }

        private void Obrisi()
        {
            PrikaziSve();
            Console.Write("Unesite ID adrese za brisanje: ");
            int id = int.Parse(Console.ReadLine()!);
            if (_dao.Remove(id) != null) Console.WriteLine("Adresa uspesno obrisana!");
            else Console.WriteLine("Adresa ne postoji.");
        }
    }
}