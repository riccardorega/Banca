namespace Banca.Conti.Repository.Model;

public class Conto
{
    public string Iban { get; set; } = string.Empty;
    public decimal Importo { get; set; }
    public string Stato { get; set; } = "Attivo";
    public string CodiceFiscaleCliente { get; set; } = string.Empty;

    public virtual Cliente? Cliente { get; set; }
}
