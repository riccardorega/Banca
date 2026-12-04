using System.ComponentModel.DataAnnotations;

namespace Banca.Conti.Shared;



public class ContoDto
{
    public string Iban { get; set; } = string.Empty;
    public decimal Importo { get; set; }
    public string CodiceFiscaleCliente { get; set; } = string.Empty;
}


