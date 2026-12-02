using AutoMapper;
using Banca.Transazioni.Repository.Model;
using Banca.Transazioni.Shared;
using System.Diagnostics.CodeAnalysis;

namespace Banca.Transazioni.Business.Profiles;

/// <summary>
/// Marker per <see cref="AutoMapper"/>.
/// </summary>
public sealed class AssemblyMarker
{
    AssemblyMarker() { }
}

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
public class TransazioniProfile : Profile
{
    public TransazioniProfile()
    {
        CreateMap<InsertBonificoDto, Bonifico>();
        CreateMap<Bonifico, InsertBonificoDto>();
        CreateMap<Bonifico, BonificoDto>();
        CreateMap<BonificoDto, Bonifico>();
        CreateMap<EsitoBonificoDto, EsitoBonificoDto>();
    }
}