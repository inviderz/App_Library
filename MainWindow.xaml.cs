using System;
using System.Linq;
using System.Windows;
using BibliotekaProjekt;

namespace App_Library
{
    public partial class MainWindow : Window
    {
        private BibliotekaContext _context = new BibliotekaContext();

        public MainWindow()
        {
            InitializeComponent();
            _context.Database.EnsureCreated();
            Odswiez();
        }

        private void Odswiez()
        {
            // Odświeżanie listy książek z bazy danych
            dgKsiazki.ItemsSource = _context.Ksiazki.ToList();
        }

        // Dodawanie nowej książki do bazy (bez rezerwacji)
        private void BtnDodaj_Click(object sender, RoutedEventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtTytul.Text) && !string.IsNullOrWhiteSpace(txtAutor.Text))
            {
                var nowa = new Ksiazka
                {
                    Tytul = txtTytul.Text,
                    Autor = txtAutor.Text,
                    CzyZarezerwowana = false
                };

                _context.Ksiazki.Add(nowa);
                _context.SaveChanges();

                txtTytul.Clear();
                txtAutor.Clear();
                Odswiez();
                MessageBox.Show("Książka dodana do bazy.");
            }
            else
            {
                MessageBox.Show("Podaj tytuł i autora książki!");
            }
        }

        // Rezerwowanie wybranej książki
        private void BtnRezerwuj_Click(object sender, RoutedEventArgs e)
        {
            if (dgKsiazki.SelectedItem is Ksiazka wybrana)
            {
                // Sprawdzenie czy wypełniono dane osoby rezerwującej
                if (string.IsNullOrWhiteSpace(txtOsoba.Text))
                {
                    MessageBox.Show("Wpisz imię i nazwisko osoby rezerwującej!");
                    return;
                }

                wybrana.CzyZarezerwowana = true;
                wybrana.DataRezerwacji = DateTime.Now;
                wybrana.DataZwrotu = DateTime.Now.AddDays(14);
                wybrana.KtoRezerwuje = txtOsoba.Text;
                wybrana.Adres = txtAdres.Text;

                _context.SaveChanges();

                // Czyszczenie pól po rezerwacji
                txtOsoba.Clear();
                txtAdres.Clear();

                Odswiez();
                MessageBox.Show($"Zarezerwowano dla: {wybrana.KtoRezerwuje} do {wybrana.DataZwrotu?.ToShortDateString()}");
            }
            else
            {
                MessageBox.Show("Wybierz książkę z listy!");
            }
        }

        // Odwołanie rezerwacji (czyszczenie wszystkich pól rezerwacji)
        private void BtnOdwolaj_Click(object sender, RoutedEventArgs e)
        {
            if (dgKsiazki.SelectedItem is Ksiazka wybrana)
            {
                wybrana.CzyZarezerwowana = false;
                wybrana.DataRezerwacji = null;
                wybrana.DataZwrotu = null;
                wybrana.KtoRezerwuje = null;
                wybrana.Adres = null;

                _context.SaveChanges();
                Odswiez();
                MessageBox.Show("Rezerwacja odwołana.");
            }
            else
            {
                MessageBox.Show("Wybierz książkę z listy!");
            }
        }
    }
}