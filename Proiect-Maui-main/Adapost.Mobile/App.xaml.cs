using SQLite;
using SQLiteNetExtensions.Attributes; // Pentru relatii (Lab 9)

namespace Adapost.Mobile
{
    // --- MODELUL (Lab 8 & 9 & 10) ---
    public class Animal
    {
        [PrimaryKey, AutoIncrement]
        public int ID { get; set; }
        public string Nume { get; set; }
        public string Rasa { get; set; }     // Selectat din lista (Lab 9)
        public string Adresa { get; set; }   // Locatia (Lab 10)
        public double Lat { get; set; }      // Coordonate
        public double Long { get; set; }
    }

    // --- BAZA DE DATE (Lab 8) ---
    public class AnimalDatabase
    {
        readonly SQLiteAsyncConnection _db;
        public AnimalDatabase(string dbPath)
        {
            _db = new SQLiteAsyncConnection(dbPath);
            _db.CreateTableAsync<Animal>().Wait();
        }
        public Task<List<Animal>> GetAnimalsAsync() => _db.Table<Animal>().ToListAsync();
        public Task<int> SaveAnimalAsync(Animal a) => a.ID != 0 ? _db.UpdateAsync(a) : _db.InsertAsync(a);
        public Task<int> DeleteAnimalAsync(Animal a) => _db.DeleteAsync(a);
    }

    public partial class App : Application
    {
        static AnimalDatabase database;
        public static AnimalDatabase Database
        {
            get
            {
                if (database == null)
                    database = new AnimalDatabase(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Animale.db3"));
                return database;
            }
        }
        public App()
        {
            InitializeComponent();
            MainPage = new AppShell();
        }
    }
}