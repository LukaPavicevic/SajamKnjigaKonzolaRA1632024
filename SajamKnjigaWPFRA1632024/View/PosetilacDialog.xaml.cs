using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using SajamKnjigaWPFRA1632024.DTO;
using SajamKnjigaWPFRA1632024.Model;

namespace SajamKnjigaWPFRA1632024.View
{
    public partial class PosetilacDialog : Window
    {
        public PosetilacDTO PosetilacData { get; }
        public IReadOnlyList<StatusPosetioca> StatusOpcije { get; } =
            new[] { StatusPosetioca.R, StatusPosetioca.V };

        public PosetilacDialog(PosetilacDTO? postojeći = null, bool jeIzmena = false)
        {
            InitializeComponent();

            Title = jeIzmena ? "Izmena posetioca" : "Dodavanje posetioca";

            PosetilacData = postojeći == null
                ? new PosetilacDTO()
                : new PosetilacDTO
                {
                    Id = postojeći.Id,
                    BrojClanskeKarte = postojeći.BrojClanskeKarte,
                    Ime = postojeći.Ime,
                    Prezime = postojeći.Prezime,
                    DatumRodjenja = postojeći.DatumRodjenja,
                    KontaktTelefon = postojeći.KontaktTelefon,
                    Email = postojeći.Email,
                    Status = postojeći.Status,
                    AdresaId = postojeći.AdresaId,
                    AdresaPrikaz = postojeći.AdresaPrikaz,
                    TrenutnaGodinaClanstva = postojeći.TrenutnaGodinaClanstva,
                    ProsecnaOcena = postojeći.ProsecnaOcena
                };

            DataContext = this;
            PosetilacData.PropertyChanged += PosetilacData_PropertyChanged;
            RefreshConfirmState();
        }

        private void PosetilacData_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            RefreshConfirmState();
        }

        private void RefreshConfirmState()
        {
            PotvrdiButton.IsEnabled = PosetilacData.IsValid;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!PosetilacData.IsValid)
                return;

            DialogResult = true;
        }

        private void Odustani_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
        }
    }
}
