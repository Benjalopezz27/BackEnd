using AutoMapper;
using tp2_BackEnd.Dtos;
using tp2_BackEnd.Modelos;

namespace tp2_BackEnd.Mapping
{
    public static class MappingConfiguration
    {
        public static MapperConfiguration RegisterMaps()
        {
            var mappingConfig = new MapperConfiguration(config =>
                {
                    config.CreateMap<ArticuloDto, Articulo>();
                    config.CreateMap<Articulo, ArticuloDto>();
                });
            return mappingConfig;
        }
    }
}
