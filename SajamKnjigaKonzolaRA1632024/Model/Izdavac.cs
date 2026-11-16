using System.Collections.Generic;

namespace SajamKnjigaKonzolaRA1632024.Model
{
    public class Izdavac : ISerializable
    {
        public int Id { get; set; }
        public string Sifra { get; set; }
        public string Naziv { get; set; }
        public int SefIzdavacaId { get; set; }
        public Autor SefIzdavaca { get; set; }
        public List<Autor> Autori { get; set; } = new List<Autor>();
        public List<Knjiga> Knjige { get; set; } = new List<Knjiga>();

        public Izdavac() { }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Sifra,
                Naziv,
                SefIzdavacaId.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Sifra = values[1];
            Naziv = values[2];
            SefIzdavacaId = int.Parse(values[3]);
        }

        public override string ToString()
        {
            return $"[{Id}] Sifra: {Sifra} | Naziv: {Naziv} | ID Sefa: {SefIzdavacaId}";
        }
    }
}