using System;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using SajamKnjigaWPFRA1632024.Controller;
using SajamKnjigaWPFRA1632024.DAO;
using SajamKnjigaWPFRA1632024.DTO;
using SajamKnjigaWPFRA1632024.Observer;

namespace SajamKnjigaWPFRA1632024
{
    public partial class MainWindow : Window, IObserver
    {
        private readonly PosetilacDAO _posetilacDAO = new PosetilacDAO();
        private readonly AdresaDAO _adresaDAO = new AdresaDAO();
        private readonly PosetilacController _posetilacController;
        private readonly DispatcherTimer _clockTimer;

        public ObservableCollection<PosetilacDTO> Posetioci { get; } = new ObservableCollection<PosetilacDTO>();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            _posetilacController = new PosetilacController(_posetilacDAO);
            _posetilacController.Subscribe(this);

            ConfigureColumns();
            Update();

            _clockTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _clockTimer.Tick += (_, _) => UpdateClockStatus();
            _clockTimer.Start();
            UpdateClockStatus();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            Width = SystemParameters.PrimaryScreenWidth * 0.75;
            Height = SystemParameters.PrimaryScreenHeight * 0.75;
            Left = (SystemParameters.PrimaryScreenWidth - Width) / 2;
            Top = (SystemParameters.PrimaryScreenHeight - Height) / 2;
            UpdateStatusTabName();
        }

        private void ConfigureColumns()
        {
            PosetiociGrid.Columns.Clear();
            PosetiociGrid.Columns.Add(new DataGridTextColumn { Header = "Broj članske karte", Binding = new Binding("BrojClanskeKarte") });
            PosetiociGrid.Columns.Add(new DataGridTextColumn { Header = "Ime", Binding = new Binding("Ime") });
            PosetiociGrid.Columns.Add(new DataGridTextColumn { Header = "Prezime", Binding = new Binding("Prezime") });
            PosetiociGrid.Columns.Add(new DataGridTextColumn { Header = "Adresa", Binding = new Binding("AdresaPrikaz"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            PosetiociGrid.Columns.Add(new DataGridTextColumn { Header = "Status", Binding = new Binding("Status") });

            AutoriGrid.Columns.Clear();
            AutoriGrid.Columns.Add(new DataGridTextColumn { Header = "Ime", Binding = new Binding("Ime") });
            AutoriGrid.Columns.Add(new DataGridTextColumn { Header = "Prezime", Binding = new Binding("Prezime") });
            AutoriGrid.Columns.Add(new DataGridTextColumn { Header = "Broj lične karte", Binding = new Binding("BrojLicneKarte") });
            AutoriGrid.Columns.Add(new DataGridTextColumn { Header = "Datum rođenja", Binding = new Binding("DatumRodjenja") });
            AutoriGrid.Columns.Add(new DataGridTextColumn { Header = "E-mail", Binding = new Binding("Email"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });

            KnjigeGrid.Columns.Clear();
            KnjigeGrid.Columns.Add(new DataGridTextColumn { Header = "ISBN", Binding = new Binding("ISBN") });
            KnjigeGrid.Columns.Add(new DataGridTextColumn { Header = "Naziv", Binding = new Binding("Naziv"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            KnjigeGrid.Columns.Add(new DataGridTextColumn { Header = "Cena", Binding = new Binding("Cena") });
            KnjigeGrid.Columns.Add(new DataGridTextColumn { Header = "Godina izdanja", Binding = new Binding("GodinaIzdanja") });
            KnjigeGrid.Columns.Add(new DataGridTextColumn { Header = "Žanr", Binding = new Binding("Zanr") });
        }

        public void Update()
        {
            Posetioci.Clear();
            foreach (var p in _posetilacController.GetAll())
            {
                var adr = _adresaDAO.GetById(p.AdresaId);
                string adrTekst = adr == null ? "" : $"{adr.Ulica} {adr.Broj}, {adr.Grad}";
                Posetioci.Add(PosetilacDTO.FromPosetilac(p, adrTekst));
            }
        }

        private void UpdateClockStatus()
        {
            var now = DateTime.Now;
            StatusTimeText.Text = now.ToString("HH:mm");
            StatusDateText.Text = now.ToString("dd.MM.yyyy.");
        }

        private void MainTabControl_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.Source is TabControl)
                UpdateStatusTabName();
        }

        private void UpdateStatusTabName()
        {
            if (MainTabControl?.SelectedItem is TabItem selected)
                StatusAppAndTab.Content = $"Sajam knjiga - {selected.Header}";
        }

        private void KeyBinding_Executed(object sender, ExecutedRoutedEventArgs e)
        {
            switch (e.Parameter?.ToString())
            {
                case "New": New_Click(sender, e); break;
                case "Save": Save_Click(sender, e); break;
                case "Edit": Edit_Click(sender, e); break;
                case "Delete": Delete_Click(sender, e); break;
            }
        }

        private void New_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem != PosetiociTab)
                return;

            var dialog = new View.PosetilacDialog(jeIzmena: false) { Owner = this };
            if (dialog.ShowDialog() == true)
            {
                _posetilacController.Add(dialog.PosetilacData.ToPosetilac());
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem != PosetiociTab || PosetiociGrid.SelectedItem is not PosetilacDTO selected)
                return;

            var dialog = new View.PosetilacDialog(selected, jeIzmena: true) { Owner = this };
            if (dialog.ShowDialog() == true)
            {
                var izmenjen = dialog.PosetilacData.ToPosetilac();
                izmenjen.Id = selected.Id;
                _posetilacController.UpdatePosetilac(izmenjen);
            }
        }


        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == PosetiociTab && PosetiociGrid.SelectedItem is PosetilacDTO selected)
            {
                var result = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete posetioca?",
                    "Brisanje posetioca",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _posetilacController.Delete(selected.Id);
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Stanje se čuva automatski pri svakoj izmeni u DAO sloju.", "Sačuvano");
        }

        private void OpenPosetioci_Click(object sender, RoutedEventArgs e) => MainTabControl.SelectedItem = PosetiociTab;
        private void OpenAutori_Click(object sender, RoutedEventArgs e) => MainTabControl.SelectedItem = AutoriTab;
        private void OpenKnjige_Click(object sender, RoutedEventArgs e) => MainTabControl.SelectedItem = KnjigeTab;
        private void OpenIzdavaci_Click(object sender, RoutedEventArgs e) => MessageBox.Show("Prozor za izdavače (sledeća faza).", "Info");
        private void Close_Click(object sender, RoutedEventArgs e) => Close();

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Sajam knjiga v1.0\nDesktop aplikacija za upravljanje sajmom knjiga.\nAutor: Luka Pavićević (RA163/2024)",
                "About",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        private void Search_Click(object sender, RoutedEventArgs e)
        {
            string query = SearchTextBox.Text.Trim().ToLower();
            if (MainTabControl.SelectedItem == PosetiociTab)
            {
                Posetioci.Clear();
                foreach (var p in _posetilacController.GetAll())
                {
                    var adr = _adresaDAO.GetById(p.AdresaId);
                    string adrTekst = adr == null ? "" : $"{adr.Ulica} {adr.Broj}, {adr.Grad}";
                    var dto = PosetilacDTO.FromPosetilac(p, adrTekst);
                    if (string.IsNullOrEmpty(query) ||
                        dto.Prezime.ToLower().Contains(query) ||
                        dto.Ime.ToLower().Contains(query) ||
                        dto.BrojClanskeKarte.ToLower().Contains(query))
                    {
                        Posetioci.Add(dto);
                    }
                }
            }
        }
        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (Keyboard.Modifiers != ModifierKeys.Control)
                return;

            switch (e.Key)
            {
                case Key.N:
                    New_Click(sender, e);
                    e.Handled = true;
                    break;
                case Key.S:
                    Save_Click(sender, e);
                    e.Handled = true;
                    break;
                case Key.E:
                    Edit_Click(sender, e);
                    e.Handled = true;
                    break;
                case Key.D:
                    Delete_Click(sender, e);
                    e.Handled = true;
                    break;
            }
        }

    }
}
