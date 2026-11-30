using AutoMapper;
using Banca.Conti.Repository.Model;
using Banca.Transazioni.Shared;
using System.Diagnostics.CodeAnalysis;

namespace Banca.Conti.Business.Profiles;

/// <summary>
/// Marker per <see cref="AutoMapper"/>.
/// </summary>
public sealed class AssemblyMarker {
    AssemblyMarker() { }
}

[DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicConstructors)]
public class InputFileProfile : Profile {
    public InputFileProfile() {
        CreateMap<BonificoDto, BonificoKafka>();
        CreateMap<BonificoKafka, BonificoDto>();
    }
}
