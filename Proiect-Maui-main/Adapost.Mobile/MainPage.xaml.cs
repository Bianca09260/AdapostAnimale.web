using Plugin.LocalNotification;

namespace Adapost.Mobile
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            // Incarca datele cand deschizi aplicatia
            listView.ItemsSource = await App.Database.GetAnimalsAsync();
        }

        // SALVARE (CRUD)
        async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NumeEntry.Text) || RasaPicker.SelectedIndex == -1)
            {
                await DisplayAlert("Eroare", "Completeaza numele si rasa!", "OK");
                return;
            }

            var animal = new Animal
            {
                Nume = NumeEntry.Text,
                Rasa = RasaPicker.SelectedItem.ToString(),
                Adresa = AdresaEntry.Text,
                // Coordonate hardcodate pt demo (Cluj) - Lab 10
                Lat = 46.7712,
                Long = 23.6236
            };

            await App.Database.SaveAnimalAsync(animal);
            listView.ItemsSource = await App.Database.GetAnimalsAsync(); // Refresh lista

            NumeEntry.Text = "";
            AdresaEntry.Text = "";
        }

        // STERGERE (CRUD)
        async void OnDeleteClicked(object sender, EventArgs e)
        {
            if (listView.SelectedItem is Animal a)
            {
                await App.Database.DeleteAnimalAsync(a);
                listView.ItemsSource = await App.Database.GetAnimalsAsync();
            }
        }

        // LAB 10: HARTA + NOTIFICARE
        async void OnItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem is Animal animal)
            {
                bool vreiHarta = await DisplayAlert("Optiuni", $"Vezi harta pentru {animal.Nume}?", "Da (Harta)", "Nu");

                if (vreiHarta)
                {
                    // 1. Deschide Harta
                    var loc = new Location(animal.Lat, animal.Long);
                    var options = new MapLaunchOptions { Name = animal.Nume };
                    await Map.OpenAsync(loc, options);

                    // 2. Trimite Notificare
                    var request = new NotificationRequest
                    {
                        NotificationId = 100 + animal.ID,
                        Title = "Vizită Adăpost",
                        Description = $"Nu uita programarea la {animal.Nume}!",
                        Schedule = new NotificationRequestSchedule { NotifyTime = DateTime.Now.AddSeconds(3) }
                    };
                    await LocalNotificationCenter.Current.Show(request);
                }
                listView.SelectedItem = null; // Deselecteaza
            }
        }
    }
}