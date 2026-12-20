using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SajamKnjigaWPFRA1632024.Model;

namespace SajamKnjigaWPFRA1632024.DTO
{
    public class PosetilacDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        private int _id;
        private string _brojClanskeKarte = string.Empty;
        private string _ime = string.Empty;
        private string _prezime = string.Empty;
        private DateTime _datumRodjenja = DateTime.Today.AddYears(-20);
        private string _kontaktTelefon = string.Empty;
        private string _email = string.Empty;
        private StatusPosetioca _status = StatusPosetioca.R;
        private int _adresaId = 1;
        private string _adresaPrikaz = string.Empty;
        private int _trenutnaGodinaClanstva = 1;
        private double _prosecnaOcena;

        public int Id { get => _id; set { _id = value; OnPropertyChanged(); } }

        public string BrojClanskeKarte
        {
            get => _brojClanskeKarte;
            set { _brojClanskeKarte = value; OnPropertyChanged(); }
        }

        public string Ime
        {
            get => _ime;
            set { _ime = value; OnPropertyChanged(); }
        }

        public string Prezime
        {
            get => _prezime;
            set { _prezime = value; OnPropertyChanged(); }
        }

        public DateTime DatumRodjenja
        {
            get => _datumRodjenja;
            set { _datumRodjenja = value; OnPropertyChanged(); }
        }

        public string KontaktTelefon
        {
            get => _kontaktTelefon;
            set { _kontaktTelefon = value; OnPropertyChanged(); }
        }

        public string Email
        {
            get => _email;
            set { _email = value; OnPropertyChanged(); }
        }

        public StatusPosetioca Status
        {
            get => _status;
            set { _status = value; OnPropertyChanged(); }
        }

        public int AdresaId
        {
            get => _adresaId;
            set { _adresaId = value; OnPropertyChanged(); }
        }

        public string AdresaPrikaz
        {
            get => _adresaPrikaz;
            set { _adresaPrikaz = value; OnPropertyChanged(); }
        }

        public int TrenutnaGodinaClanstva
        {
            get => _trenutnaGodinaClanstva;
            set { _trenutnaGodinaClanstva = value; OnPropertyChanged(); }
        }

        public double ProsecnaOcena
        {
            get => _prosecnaOcena;
            set { _prosecnaOcena = value; OnPropertyChanged(); }
        }

        public string Error => string.Empty;

        public string this[string columnName]
        {
            get
            {
                return columnName switch
                {
                    nameof(BrojClanskeKarte) when string.IsNullOrWhiteSpace(BrojClanskeKarte) => "Obavezno polje",
                    nameof(Ime) when string.IsNullOrWhiteSpace(Ime) => "Obavezno polje",
                    nameof(Prezime) when string.IsNullOrWhiteSpace(Prezime) => "Obavezno polje",
                    nameof(KontaktTelefon) when string.IsNullOrWhiteSpace(KontaktTelefon) => "Obavezno polje",
                    nameof(Email) when string.IsNullOrWhiteSpace(Email) || !Email.Contains("@") => "Neispravan email",
                    _ => string.Empty
                };
            }
        }

        public bool IsValid =>
            string.IsNullOrEmpty(this[nameof(BrojClanskeKarte)]) &&
            string.IsNullOrEmpty(this[nameof(Ime)]) &&
            string.IsNullOrEmpty(this[nameof(Prezime)]) &&
            string.IsNullOrEmpty(this[nameof(KontaktTelefon)]) &&
            string.IsNullOrEmpty(this[nameof(Email)]);

        public Posetilac ToPosetilac() => new Posetilac
        {
            Id = Id,
            BrojClanskeKarte = BrojClanskeKarte.Trim(),
            Ime = Ime.Trim(),
            Prezime = Prezime.Trim(),
            DatumRodjenja = DateOnly.FromDateTime(DatumRodjenja),
            KontaktTelefon = KontaktTelefon.Trim(),
            Email = Email.Trim(),
            Status = Status,
            AdresaId = AdresaId,
            TrenutnaGodinaClanstva = TrenutnaGodinaClanstva,
            ProsecnaOcena = ProsecnaOcena
        };

        public static PosetilacDTO FromPosetilac(Posetilac p, string adresaTekst = "") => new PosetilacDTO
        {
            Id = p.Id,
            BrojClanskeKarte = p.BrojClanskeKarte,
            Ime = p.Ime,
            Prezime = p.Prezime,
            DatumRodjenja = p.DatumRodjenja.ToDateTime(TimeOnly.MinValue),
            KontaktTelefon = p.KontaktTelefon,
            Email = p.Email,
            Status = p.Status,
            AdresaId = p.AdresaId,
            AdresaPrikaz = adresaTekst,
            TrenutnaGodinaClanstva = p.TrenutnaGodinaClanstva,
            ProsecnaOcena = p.ProsecnaOcena
        };

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
