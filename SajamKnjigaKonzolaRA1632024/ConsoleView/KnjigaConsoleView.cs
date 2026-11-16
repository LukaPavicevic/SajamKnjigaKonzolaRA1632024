using System;
using System.Globalization;
using SajamKnjigaKonzolaRA1632024.DAO;
using SajamKnjigaKonzolaRA1632024.Model;

namespace SajamKnjigaKonzolaRA1632024.ConsoleView
{
    public class KnjigaConsoleView
    {
        private readonly KnjigaDAO _dao;

        public KnjigaConsoleView(KnjigaDAO dao)
        {
            _dao = dao;
        }

        public void RunMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- UPRAVLJANJE KNJIGAMA ---");
                Console.WriteLine("1. Prikazi sve knjige");
                Console.WriteLine("2. Dodaj knjigu");
                Console.WriteLine("3. Izmeni knjigu");
                Console.WriteLine("4. Obrisi knjigu");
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
            if (lista.Count == 0) { Console.WriteLine("Nema unetih knjiga."); return; }
            foreach (var k in lista) Console.WriteLine(k);
        }

        private Knjiga UnesiPodatke()
        {
            Knjiga k = new Knjiga();
            Console.Write("ISBN: "); k.ISBN = Console.ReadLine() ?? "";
            Console.Write("Naziv: "); k.Naziv = Console.ReadLine() ?? "";
            Console.Write("Zanr: "); k.Zanr = Console.ReadLine() ?? "";
            Console.Write("Godina izdanja: "); k.GodinaIzdanja = int.Parse(Console.ReadLine()!);
            Console.Write("Cena: "); k.Cena = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
            Console.Write("Broj strana: "); k.BrojStrana = int.Parse(Console.ReadLine()!);
            Console.Write("ID Izdavaca: "); k.IzdavacId = int.Parse(Console.ReadLine()!);
            return k;
        }

        private void Dodaj()
        {
            Knjiga k = UnesiPodatke();
            _dao.Add(k);
            Console.WriteLine("Knjiga uspesno dodata!");
        }

        private void Izmeni()
        {
            PrikaziSve();
            Console.Write("Unesite ID knjige za izmenu: ");
            int id = int.Parse(Console.ReadLine()!);
            if (_dao.GetById(id) == null) { Console.WriteLine("Knjiga ne postoji."); return; }
            Knjiga k = UnesiPodatke();
            k.Id = id;
            _dao.Update(k);
            Console.WriteLine("Knjiga uspesno izmenjena!");
        }

        private void Obrisi()
        {
            PrikaziSve();
            Console.Write("Unesite ID knjige za brisanje: ");
            int id = int.Parse(Console.ReadLine()!);
            if (_dao.Remove(id) != null) Console.WriteLine("Knjiga uspesno obrisana!");
            else Console.WriteLine("Knjiga ne postoji.");
        }
    }
}