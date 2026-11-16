using System;
using System.Globalization;
using SajamKnjigaKonzolaRA1632024.DAO;
using SajamKnjigaKonzolaRA1632024.Model;

namespace SajamKnjigaKonzolaRA1632024.ConsoleView
{
    public class AutorConsoleView
    {
        private readonly AutorDAO _dao;

        public AutorConsoleView(AutorDAO dao)
        {
            _dao = dao;
        }

        public void RunMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- UPRAVLJANJE AUTORIMA ---");
                Console.WriteLine("1. Prikazi sve autore");
                Console.WriteLine("2. Dodaj autora");
                Console.WriteLine("3. Izmeni autora");
                Console.WriteLine("4. Obrisi autora");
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
            if (lista.Count == 0) { Console.WriteLine("Nema unetih autora."); return; }
            foreach (var a in lista) Console.WriteLine(a);
        }

        private Autor UnesiPodatke()
        {
            Autor a = new Autor();
            Console.Write("Ime: "); a.Ime = Console.ReadLine() ?? "";
            Console.Write("Prezime: "); a.Prezime = Console.ReadLine() ?? "";
            Console.Write("Datum rodjenja (dd.MM.yyyy.): ");
            a.DatumRodjenja = DateOnly.ParseExact(Console.ReadLine()!, "dd.MM.yyyy.", CultureInfo.InvariantCulture);
            Console.Write("ID Adrese: "); a.AdresaId = int.Parse(Console.ReadLine()!);
            Console.Write("Telefon: "); a.Telefon = Console.ReadLine() ?? "";
            Console.Write("Email: "); a.Email = Console.ReadLine() ?? "";
            Console.Write("Broj licne karte: "); a.BrojLicneKarte = Console.ReadLine() ?? "";
            Console.Write("Godine iskustva: "); a.GodineIskustva = int.Parse(Console.ReadLine()!);
            return a;
        }

        private void Dodaj()
        {
            Autor a = UnesiPodatke();
            _dao.Add(a);
            Console.WriteLine("Autor uspesno dodat!");
        }

        private void Izmeni()
        {
            PrikaziSve();
            Console.Write("Unesite ID autora za izmenu: ");
            int id = int.Parse(Console.ReadLine()!);
            if (_dao.GetById(id) == null) { Console.WriteLine("Autor ne postoji."); return; }
            Autor a = UnesiPodatke();
            a.Id = id;
            _dao.Update(a);
            Console.WriteLine("Autor uspesno izmenjen!");
        }

        private void Obrisi()
        {
            PrikaziSve();
            Console.Write("Unesite ID autora za brisanje: ");
            int id = int.Parse(Console.ReadLine()!);
            if (_dao.Remove(id) != null) Console.WriteLine("Autor uspesno obrisan!");
            else Console.WriteLine("Autor ne postoji.");
        }
    }
}