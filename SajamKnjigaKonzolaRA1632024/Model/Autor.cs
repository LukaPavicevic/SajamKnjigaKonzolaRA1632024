using System;
using System.Collections.Generic;
using System.Globalization;

namespace SajamKnjigaKonzolaRA1632024.Model
{
    public class Autor : ISerializable
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public DateOnly DatumRodjenja { get; set; }
        public int AdresaId { get; set; }
        public Adresa Adresa { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string BrojLicneKarte { get; set; }
        public int GodineIskustva { get; set; }
        public List<Knjiga> Knjige { get; set; } = new List<Knjiga>();

        public Autor() { }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Ime,
                Prezime,
                DatumRodjenja.ToString("dd.MM.yyyy."),
                AdresaId.ToString(),
                Telefon,
                Email,
                BrojLicneKarte,
                GodineIskustva.ToString()
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Ime = values[1];
            Prezime = values[2];
            DatumRodjenja = DateOnly.ParseExact(values[3], "dd.MM.yyyy.", CultureInfo.InvariantCulture);
            AdresaId = int.Parse(values[4]);
            Telefon = values[5];
            Email = values[6];
            BrojLicneKarte = values[7];
            GodineIskustva = int.Parse(values[8]);
        }

        public override string ToString()
        {
            return $"[{Id}] {Ime} {Prezime} | LK: {BrojLicneKarte} | Rodjen: {DatumRodjenja:dd.MM.yyyy.} | Tel: {Telefon} | Email: {Email} | Iskustvo: {GodineIskustva} god.";
        }
    }
}