using Microsoft.Extensions.DependencyInjection;
using System.Reactive.Subjects;
using Banca.Transazioni.Business.Abstraction;

namespace Banca.Transazioni.Business;

[method: ActivatorUtilitiesConstructor]
public class Subject() : ISubject
{
    private Subject<int> nuovoBonifico { get; } = new Subject<int>();

    

    IObservable<int> IbonificiObservable.NuovoBonifico => nuovoBonifico;

    IObserver<int> IBonificiObserver.NuovoBonfico => nuovoBonifico;
}
