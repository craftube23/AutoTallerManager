using AutoMapper;
using AutoTallerManager.Application.DTOs;
using AutoTallerManager.Domain.Entities;

namespace AutoTallerManager.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        // Cliente
        CreateMap<Cliente, ClienteDto>().ReverseMap();
        CreateMap<CrearClienteDto, Cliente>();

        // Vehiculo
        CreateMap<Vehiculo, VehiculoDto>().ReverseMap();
        CreateMap<CrearVehiculoDto, Vehiculo>();

        // OrdenServicio
        CreateMap<OrdenServicio, OrdenServicioDto>().ReverseMap();
        CreateMap<CrearOrdenServicioDto, OrdenServicio>();

        // Repuesto
        CreateMap<Repuesto, RepuestoDto>().ReverseMap();
        CreateMap<CrearRepuestoDto, Repuesto>();

        // DetalleOrden
        CreateMap<DetalleOrden, DetalleOrdenDto>()
            .ForMember(dest => dest.Subtotal, opt => opt.MapFrom(src => src.Subtotal));

        // Factura
        CreateMap<Factura, FacturaDto>()
            .ForMember(dest => dest.Total, opt => opt.MapFrom(src => src.Total));

        // Usuario
        CreateMap<Usuario, UsuarioDto>();
        CreateMap<CrearUsuarioDto, Usuario>()
            .ForMember(dest => dest.PasswordHash, opt => opt.Ignore());
    }
}