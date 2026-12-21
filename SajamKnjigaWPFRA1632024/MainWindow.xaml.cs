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
using SajamKnjigaWPFRA1632024.Services;

namespace SajamKnjigaWPFRA1632024
{
    public partial class MainWindow : Window, IObserver
    {
        private readonly PosetilacDAO _posetilacDAO = new PosetilacDAO();
        private readonly AdresaDAO _adresaDAO = new AdresaDAO();
        private readonly AutorDAO _autorDAO = new AutorDAO();
        private readonly KnjigaDAO _knjigaDAO = new KnjigaDAO();

        private readonly PosetilacController _posetilacController;
        private readonly AutorController _autorController;
        private readonly KnjigaController _knjigaController;
        private readonly DispatcherTimer _clockTimer;

        public ObservableCollection<PosetilacDTO> Posetioci { get; } = new ObservableCollection<PosetilacDTO>();
        public ObservableCollection<AutorDTO> Autori { get; } = new ObservableCollection<AutorDTO>();
        public ObservableCollection<KnjigaDTO> Knjige { get; } = new ObservableCollection<KnjigaDTO>();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;

            _posetilacController = new PosetilacController(_posetilacDAO);
            _autorController = new AutorController(_autorDAO);
            _knjigaController = new KnjigaController(_knjigaDAO);

            _posetilacController.Subscribe(this);
            _autorController.Subscribe(this);
            _knjigaController.Subscribe(this);

            LocalizationService.LanguageChanged += OnLanguageChanged;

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
            PosetiociGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColCardNumber"), Binding = new Binding("BrojClanskeKarte") });
            PosetiociGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColFirstName"), Binding = new Binding("Ime") });
            PosetiociGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColLastName"), Binding = new Binding("Prezime") });
            PosetiociGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColAddress"), Binding = new Binding("AdresaPrikaz"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            PosetiociGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColStatus"), Binding = new Binding("Status") });

            AutoriGrid.Columns.Clear();
            AutoriGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColFirstName"), Binding = new Binding("Ime") });
            AutoriGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColLastName"), Binding = new Binding("Prezime") });
            AutoriGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColIdCard"), Binding = new Binding("BrojLicneKarte") });
            AutoriGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColBirthDate"), Binding = new Binding("DatumRodjenja") });
            AutoriGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColEmail"), Binding = new Binding("Email"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });

            KnjigeGrid.Columns.Clear();
            KnjigeGrid.Columns.Add(new DataGridTextColumn { Header = "ISBN", Binding = new Binding("ISBN") });
            KnjigeGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColTitle"), Binding = new Binding("Naziv"), Width = new DataGridLength(1, DataGridLengthUnitType.Star) });
            KnjigeGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColPrice"), Binding = new Binding("Cena") });
            KnjigeGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColYear"), Binding = new Binding("GodinaIzdanja") });
            KnjigeGrid.Columns.Add(new DataGridTextColumn { Header = LocalizationService.GetString("ColGenre"), Binding = new Binding("Zanr") });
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

            Autori.Clear();
            foreach (var a in _autorController.GetAll())
            {
                Autori.Add(AutorDTO.FromAutor(a));
            }

            Knjige.Clear();
            foreach (var k in _knjigaController.GetAll())
            {
                Knjige.Add(KnjigaDTO.FromKnjiga(k));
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
            {
                string appTitle = LocalizationService.GetString("AppTitle");
                string tabText = selected.Header?.ToString() ?? "";
                StatusAppAndTab.Content = $"{appTitle} - {tabText}";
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

        private void New_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == PosetiociTab)
            {
                var dialog = new View.PosetilacDialog(jeIzmena: false) { Owner = this };
                if (dialog.ShowDialog() == true)
                    _posetilacController.Add(dialog.PosetilacData.ToPosetilac());
            }
            else if (MainTabControl.SelectedItem == AutoriTab)
            {
                var dialog = new View.AutorDialog(jeIzmena: false) { Owner = this };
                if (dialog.ShowDialog() == true)
                    _autorController.Add(dialog.AutorData.ToAutor());
            }
            else if (MainTabControl.SelectedItem == KnjigeTab)
            {
                var dialog = new View.KnjigaDialog(jeIzmena: false) { Owner = this };
                if (dialog.ShowDialog() == true)
                    _knjigaController.Add(dialog.KnjigaData.ToKnjiga());
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == PosetiociTab && PosetiociGrid.SelectedItem is PosetilacDTO selectedPosetilac)
            {
                var dialog = new View.PosetilacDialog(selectedPosetilac, jeIzmena: true) { Owner = this };
                if (dialog.ShowDialog() == true)
                {
                    var izmenjen = dialog.PosetilacData.ToPosetilac();
                    izmenjen.Id = selectedPosetilac.Id;
                    _posetilacController.UpdatePosetilac(izmenjen);
                }
            }
            else if (MainTabControl.SelectedItem == AutoriTab && AutoriGrid.SelectedItem is AutorDTO selectedAutor)
            {
                var dialog = new View.AutorDialog(selectedAutor, jeIzmena: true) { Owner = this };
                if (dialog.ShowDialog() == true)
                {
                    var izmenjen = dialog.AutorData.ToAutor();
                    izmenjen.Id = selectedAutor.Id;
                    _autorController.UpdateAutor(izmenjen);
                }
            }
            else if (MainTabControl.SelectedItem == KnjigeTab && KnjigeGrid.SelectedItem is KnjigaDTO selectedKnjiga)
            {
                var dialog = new View.KnjigaDialog(selectedKnjiga, jeIzmena: true) { Owner = this };
                if (dialog.ShowDialog() == true)
                {
                    var izmenjena = dialog.KnjigaData.ToKnjiga();
                    izmenjena.Id = selectedKnjiga.Id;
                    _knjigaController.UpdateKnjiga(izmenjena);
                }
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            if (MainTabControl.SelectedItem == PosetiociTab && PosetiociGrid.SelectedItem is PosetilacDTO selectedPosetilac)
            {
                var result = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete posetioca?",
                    "Brisanje posetioca",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                    _posetilacController.Delete(selectedPosetilac.Id);
            }
            else if (MainTabControl.SelectedItem == AutoriTab && AutoriGrid.SelectedItem is AutorDTO selectedAutor)
            {
                var result = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete autora?",
                    "Brisanje autora",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                    _autorController.Delete(selectedAutor.Id);
            }
            else if (MainTabControl.SelectedItem == KnjigeTab && KnjigeGrid.SelectedItem is KnjigaDTO selectedKnjiga)
            {
                var result = MessageBox.Show(
                    "Da li ste sigurni da želite da obrišete knjigu?",
                    "Brisanje knjige",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                    _knjigaController.Delete(selectedKnjiga.Id);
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

        private void SetSerbian_Click(object sender, RoutedEventArgs e) => LocalizationService.SetLanguage("sr-RS");
        private void SetEnglish_Click(object sender, RoutedEventArgs e) => LocalizationService.SetLanguage("en-US");

        private void OnLanguageChanged()
        {
            ConfigureColumns();
            UpdateStatusTabName();
        }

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
            else if (MainTabControl.SelectedItem == AutoriTab)
            {
                Autori.Clear();
                foreach (var a in _autorController.GetAll())
                {
                    var dto = AutorDTO.FromAutor(a);
                    if (string.IsNullOrEmpty(query) ||
                        dto.Prezime.ToLower().Contains(query) ||
                        dto.Ime.ToLower().Contains(query))
                    {
                        Autori.Add(dto);
                    }
                }
            }
            else if (MainTabControl.SelectedItem == KnjigeTab)
            {
                Knjige.Clear();
                foreach (var k in _knjigaController.GetAll())
                {
                    var dto = KnjigaDTO.FromKnjiga(k);
                    if (string.IsNullOrEmpty(query) ||
                        dto.Naziv.ToLower().Contains(query) ||
                        dto.ISBN.ToLower().Contains(query))
                    {
                        Knjige.Add(dto);
                    }
                }
            }
        }
    }
}
