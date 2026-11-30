namespace Banca.Transazioni.Business.Abstraction;

public interface IbonificiObservable
{
    IObservable<int> NuovoBonifico { get; }
}
