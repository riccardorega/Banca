namespace Banca.Transazioni.Shared;

/// <summary>
/// Costanti per gli stati del ciclo di vita di un bonifico.
/// </summary>
public enum StatiBonifico
{
    InElaborazione= 0,
    Eseguito = 1,
    Rifiutato =2 
}