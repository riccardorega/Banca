namespace Banca.Transazioni.Business.Abstraction;

public interface IBonificiObserver
{
    IObserver<int> NuovoBonfico { get; }
}
