using System.Collections.Generic;
using System.Globalization;

namespace SajamKnjigaKonzolaRA1632024.Model
{
    public class Knjiga : ISerializable
    {
        public int Id { get; set; }
        public string ISBN { get; set; }
        public string Naziv { get; set; }
        public string Zanr { get; set; }
        public int GodinaIzdanja { get; set; }
        public double Cena { get; set; }
        public int BrojStrana { get; set; }
        public int IzdavacId { get; set; }
        public Izdavac Izdavac { get; set; }
        public List<Autor> Autori { get; set; } = new List<Autor>();
        public List<Posetilac> Kupili { get; set; } = new List<Posetilac>();
        public List<Posetilac> NaListiZelja { get; set; } = new List<Posetilac>();

        public Knjiga() { }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                ISBN,
                Naziv,
                Zanr,
                GodinaIzdanja.ToString(),
                Cena.ToString(CultureInfo.InvariantCulture),
                BrojStrana.ToString(),
                IzdavacId.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            ISBN = values[1];
            Naziv = values[2];
            Zanr = values[3];
            GodinaIzdanja = int.Parse(values[4]);
            Cena = double.Parse(values[5], CultureInfo.InvariantCulture);
            BrojStrana = int.Parse(values[6]);
            IzdavacId = int.Parse(values[7]);
        }

        public override string ToString()
        {
            return $"[{Id}] ISBN: {ISBN} | {Naziv} ({GodinaIzdanja}.) | Zanr: {Zanr} | Cena: {Cena} RSD | Strana: {BrojStrana}";
        }
    }
}