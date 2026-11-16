using System;
using System.Globalization;
using SajamKnjigaKonzolaRA1632024.DAO;
using SajamKnjigaKonzolaRA1632024.Model;

namespace SajamKnjigaKonzolaRA1632024.ConsoleView
{
    public class PosetilacConsoleView
    {
        private readonly PosetilacDAO _dao;

        public PosetilacConsoleView(PosetilacDAO dao)
        {
            _dao = dao;
        }

        public void RunMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- UPRAVLJANJE POSETIOCIMA ---");
                Console.WriteLine("1. Prikazi sve posetioce");
                Console.WriteLine("2. Dodaj posetioca");
                Console.WriteLine("3. Izmeni posetioca");
                Console.WriteLine("4. Obrisi posetioca");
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
            if (lista.Count == 0) { Console.WriteLine("Nema unetih posetilaca."); return; }
            foreach (var p in lista) Console.WriteLine(p);
        }

        private Posetilac UnesiPodatke()
        {
            Posetilac p = new Posetilac();
            Console.Write("Ime: "); p.Ime = Console.ReadLine() ?? "";
            Console.Write("Prezime: "); p.Prezime = Console.ReadLine() ?? "";
            Console.Write("Datum rodjenja (dd.MM.yyyy.): ");
            p.DatumRodjenja = DateOnly.ParseExact(Console.ReadLine()!, "dd.MM.yyyy.", CultureInfo.InvariantCulture);
            Console.Write("ID Adrese: "); p.AdresaId = int.Parse(Console.ReadLine()!);
            Console.Write("Kontakt telefon: "); p.KontaktTelefon = Console.ReadLine() ?? "";
            Console.Write("Email: "); p.Email = Console.ReadLine() ?? "";
            Console.Write("Broj clanske karte (npr. SK-1-2023): "); p.BrojClanskeKarte = Console.ReadLine() ?? "";
            Console.Write("Trenutna godina clanstva: "); p.TrenutnaGodinaClanstva = int.Parse(Console.ReadLine()!);
            Console.Write("Status (R - redovan, V - VIP): "); p.Status = Enum.Parse<StatusPosetioca>(Console.ReadLine()!.ToUpper());
            Console.Write("Prosecna ocena: "); p.ProsecnaOcena = double.Parse(Console.ReadLine()!, CultureInfo.InvariantCulture);
            return p;
        }

        private void Dodaj()
        {
            Posetilac p = UnesiPodatke();
            _dao.Add(p);
            Console.WriteLine("Posetilac uspesno dodat!");
        }

        private void Izmeni()
        {
            PrikaziSve();
            Console.Write("Unesite ID posetioca za izmenu: ");
            int id = int.Parse(Console.ReadLine()!);
            if (_dao.GetById(id) == null) { Console.WriteLine("Posetilac ne postoji."); return; }
            Posetilac p = UnesiPodatke();
            p.Id = id;
            _dao.Update(p);
            Console.WriteLine("Posetilac uspesno izmenjen!");
        }

        private void Obrisi()
        {
            PrikaziSve();
            Console.Write("Unesite ID posetioca za brisanje: ");
            int id = int.Parse(Console.ReadLine()!);
            if (_dao.Remove(id) != null) Console.WriteLine("Posetilac uspesno obrisan!");
            else Console.WriteLine("Posetilac ne postoji.");
        }
    }
}