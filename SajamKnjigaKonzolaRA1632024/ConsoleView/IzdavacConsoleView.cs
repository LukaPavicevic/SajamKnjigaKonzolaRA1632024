using System;
using SajamKnjigaKonzolaRA1632024.DAO;
using SajamKnjigaKonzolaRA1632024.Model;

namespace SajamKnjigaKonzolaRA1632024.ConsoleView
{
    public class IzdavacConsoleView
    {
        private readonly IzdavacDAO _dao;

        public IzdavacConsoleView(IzdavacDAO dao)
        {
            _dao = dao;
        }

        public void RunMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- UPRAVLJANJE IZDAVACIMA ---");
                Console.WriteLine("1. Prikazi sve izdavace");
                Console.WriteLine("2. Dodaj izdavaca");
                Console.WriteLine("3. Izmeni izdavaca");
                Console.WriteLine("4. Obrisi izdavaca");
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
            if (lista.Count == 0) { Console.WriteLine("Nema unetih izdavaca."); return; }
            foreach (var i in lista) Console.WriteLine(i);
        }

        private Izdavac UnesiPodatke()
        {
            Izdavac i = new Izdavac();
            Console.Write("Sifra: "); i.Sifra = Console.ReadLine() ?? "";
            Console.Write("Naziv: "); i.Naziv = Console.ReadLine() ?? "";
            Console.Write("ID Sefa izdavaca (autor): "); i.SefIzdavacaId = int.Parse(Console.ReadLine()!);
            return i;
        }

        private void Dodaj()
        {
            Izdavac i = UnesiPodatke();
            _dao.Add(i);
            Console.WriteLine("Izdavac uspesno dodat!");
        }

        private void Izmeni()
        {
            PrikaziSve();
            Console.Write("Unesite ID izdavaca za izmenu: ");
            int id = int.Parse(Console.ReadLine()!);
            if (_dao.GetById(id) == null) { Console.WriteLine("Izdavac ne postoji."); return; }
            Izdavac i = UnesiPodatke();
            i.Id = id;
            _dao.Update(i);
            Console.WriteLine("Izdavac uspesno izmenjen!");
        }

        private void Obrisi()
        {
            PrikaziSve();
            Console.Write("Unesite ID izdavaca za brisanje: ");
            int id = int.Parse(Console.ReadLine()!);
            if (_dao.Remove(id) != null) Console.WriteLine("Izdavac uspesno obrisan!");
            else Console.WriteLine("Izdavac ne postoji.");
        }
    }
}