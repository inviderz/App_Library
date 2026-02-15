using Microsoft.EntityFrameworkCore;

namespace BibliotekaProjekt
{
    public class BibliotekaContext : DbContext
    {
        // Ta linia mówi bazie, że ma stworzyć tabelę na podstawie klasy Ksiazka
        public DbSet<Ksiazka> Ksiazki { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            // Tutaj definiujemy, że używamy SQLite i plik będzie się nazywał Library.db
            options.UseSqlite("Data Source=Library.db");
        }
    }
}
