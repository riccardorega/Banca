using AutoMapper;
using Banca.Transazioni.Repository.Model;
using Banca.Transazioni.Shared;
using System.Diagnostics.CodeAnalysis;

namespace Pagamenti.Business.Profiles;

/// <summary>
/// Marker per <see cref="AutoMapper"/>.
/// </summary>
public sealed class AssemblyMarker {
    AssemblyMarker() { }
}

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
public class InputFileProfile : Profile {
    public InputFileProfile() {
        CreateMap<InsertBonificoDto, Bonifico>();
        CreateMap<Bonifico, InsertBonificoDto>();
        CreateMap<InsertBonificoDto, Bonifico>();
        CreateMap<Bonifico, InsertBonificoDto>();
    }
}