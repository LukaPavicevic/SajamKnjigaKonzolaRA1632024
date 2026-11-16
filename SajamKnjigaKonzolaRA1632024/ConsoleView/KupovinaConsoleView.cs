using System;
using System.Globalization;
using SajamKnjigaKonzolaRA1632024.DAO;
using SajamKnjigaKonzolaRA1632024.Model;

namespace SajamKnjigaKonzolaRA1632024.ConsoleView
{
    public class KupovinaConsoleView
    {
        private readonly KupovinaDAO _dao;

        public KupovinaConsoleView(KupovinaDAO dao)
        {
            _dao = dao;
        }

        public void RunMenu()
        {
            while (true)
            {
                Console.WriteLine("\n--- UPRAVLJANJE KUPOVINAMA ---");
                Console.WriteLine("1. Prikazi sve kupovine");
                Console.WriteLine("2. Dodaj kupovinu");
                Console.WriteLine("3. Izmeni kupovinu");
                Console.WriteLine("4. Obrisi kupovinu");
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
            if (lista.Count == 0) { Console.WriteLine("Nema unetih kupovina."); return; }
            foreach (var k in lista) Console.WriteLine(k);
        }

        private Kupovina UnesiPodatke()
        {
            Kupovina k = new Kupovina();
            Console.Write("ID Posetioca: "); k.PosetilacId = int.Parse(Console.ReadLine()!);
            Console.Write("ID Knjige: "); k.KnjigaId = int.Parse(Console.ReadLine()!);
            Console.Write("Datum kupovine (dd.MM.yyyy.): ");
            k.DatumKupovine = DateOnly.ParseExact(Console.ReadLine()!, "dd.MM.yyyy.", CultureInfo.InvariantCulture);
            Console.Write("Ocena (1-5): "); k.Ocena = int.Parse(Console.ReadLine()!);
            Console.Write("Komentar: "); k.Komentar = Console.ReadLine() ?? "";
            return k;
        }

        private void Dodaj()
        {
            Kupovina k = UnesiPodatke();
            _dao.Add(k);
            Console.WriteLine("Kupovina uspesno dodata!");
        }

        private void Izmeni()
        {
            PrikaziSve();
            Console.Write("Unesite ID kupovine za izmenu: ");
            int id = int.Parse(Console.ReadLine()!);
            if (_dao.GetById(id) == null) { Console.WriteLine("Kupovina ne postoji."); return; }
            Kupovina k = UnesiPodatke();
            k.Id = id;
            _dao.Update(k);
            Console.WriteLine("Kupovina uspesno izmenjena!");
        }

        private void Obrisi()
        {
            PrikaziSve();
            Console.Write("Unesite ID kupovine za brisanje: ");
            int id = int.Parse(Console.ReadLine()!);
            if (_dao.Remove(id) != null) Console.WriteLine("Kupovina uspesno obrisana!");
            else Console.WriteLine("Kupovina ne postoji.");
        }
    }
}