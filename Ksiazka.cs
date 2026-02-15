public class Ksiazka
{
    public int Id { get; set; }
    public string Tytul { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public bool CzyZarezerwowana { get; set; }
    public DateTime? DataRezerwacji { get; set; }
    public DateTime? DataZwrotu { get; set; }

    // NOWE POLA
    public string? KtoRezerwuje { get; set; }
    public string? Adres { get; set; }
}
