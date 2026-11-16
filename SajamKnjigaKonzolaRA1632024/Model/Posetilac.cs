using System;
using System.Collections.Generic;
using System.Globalization;

namespace SajamKnjigaKonzolaRA1632024.Model
{
    public enum StatusPosetioca { R, V } // R - redovan, V - VIP

    public class Posetilac : ISerializable
    {
        public int Id { get; set; }
        public string Ime { get; set; }
        public string Prezime { get; set; }
        public DateOnly DatumRodjenja { get; set; }
        public int AdresaId { get; set; }
        public Adresa Adresa { get; set; }
        public string KontaktTelefon { get; set; }
        public string Email { get; set; }
        public string BrojClanskeKarte { get; set; }
        public int TrenutnaGodinaClanstva { get; set; }
        public StatusPosetioca Status { get; set; }
        public double ProsecnaOcena { get; set; }
        public List<Kupovina> KupljeneKnjige { get; set; } = new List<Kupovina>();
        public List<Knjiga> ListaZelja { get; set; } = new List<Knjiga>();

        public Posetilac() { }

        public string[] ToCSV()
        {
            return new string[]
            {
                Id.ToString(),
                Ime,
                Prezime,
                DatumRodjenja.ToString("dd.MM.yyyy."),
                AdresaId.ToString(),
                KontaktTelefon,
                Email,
                BrojClanskeKarte,
                TrenutnaGodinaClanstva.ToString(),
                Status.ToString(),
                ProsecnaOcena.ToString(CultureInfo.InvariantCulture)
            };
        }

        public void FromCSV(string[] values)
        {
            Id = int.Parse(values[0]);
            Ime = values[1];
            Prezime = values[2];
            DatumRodjenja = DateOnly.ParseExact(values[3], "dd.MM.yyyy.", CultureInfo.InvariantCulture);
            AdresaId = int.Parse(values[4]);
            KontaktTelefon = values[5];
            Email = values[6];
            BrojClanskeKarte = values[7];
            TrenutnaGodinaClanstva = int.Parse(values[8]);
            Status = Enum.Parse<StatusPosetioca>(values[9]);
            ProsecnaOcena = double.Parse(values[10], CultureInfo.InvariantCulture);
        }

        public override string ToString()
        {
            return $"[{Id}] {BrojClanskeKarte} | {Ime} {Prezime} | Rodjen: {DatumRodjenja:dd.MM.yyyy.} | Tel: {KontaktTelefon} | Email: {Email} | Godina: {TrenutnaGodinaClanstva} | Status: {Status} | Ocena: {ProsecnaOcena}";
        }
    }
}