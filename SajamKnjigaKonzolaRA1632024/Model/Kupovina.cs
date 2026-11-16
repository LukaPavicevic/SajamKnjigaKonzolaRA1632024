using System;
using System.Globalization;

namespace SajamKnjigaKonzolaRA1632024.Model
{
    public class Kupovina : ISerializable
    {
        public int Id { get; set; }
        public int PosetilacId { get; set; }
        public Posetilac Posetilac { get; set; }
        public int KnjigaId { get; set; }
        public Knjiga Knjiga { get; set; }
        public DateOnly DatumKupovine { get; set; }
        public int Ocena { get; set; } // 1-5
        public string Komentar { get; set; }

        public Kupovina() { }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                PosetilacId.ToString(),
                KnjigaId.ToString(),
                DatumKupovine.ToString("dd.MM.yyyy."),
                Ocena.ToString(),
                Komentar
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            PosetilacId = int.Parse(values[1]);
            KnjigaId = int.Parse(values[2]);
            DatumKupovine = DateOnly.ParseExact(values[3], "dd.MM.yyyy.", CultureInfo.InvariantCulture);
            Ocena = int.Parse(values[4]);
            Komentar = values[5];
        }

        public override string ToString()
        {
            return $"[{Id}] Posetilac ID: {PosetilacId} | Knjiga ID: {KnjigaId} | Datum: {DatumKupovine:dd.MM.yyyy.} | Ocena: {Ocena} | Komentar: {Komentar}";
        }
    }
}