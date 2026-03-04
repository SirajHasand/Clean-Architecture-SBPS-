using AutoMapper;

namespace Afmis.Common.Mappings
{
    public class IMapper<T>
    {
        void Mapping(Profile profile) => profile.CreateMap(typeof(T), GetType());   
    }
}