namespace Banca.Transazioni.Shared;

/// <summary>
/// Costanti per gli stati del ciclo di vita di un bonifico.
/// </summary>
public static class StatiBonifico
{
    public const string InElaborazione = "InElaborazione";
    public const string Eseguito = "Eseguito";
    public const string Rifiutato = "Rifiutato";

    public static bool IsValid(string stato) =>
        stato is InElaborazione or Eseguito or Rifiutato;
}
