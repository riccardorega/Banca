namespace Banca.Conti.Repository.Model;

public class Cliente
{
    public string CodiceFiscale { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string Cognome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Telefono { get; set; } = string.Empty;

    public virtual ICollection<Conto> Conti { get; set; } = new List<Conto>();
}
