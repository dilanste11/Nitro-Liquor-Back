using AutoMapper;
using NitroLiquor.API.DTOs.Categories;
using NitroLiquor.API.DTOs.Movements;
using NitroLiquor.API.DTOs.PaymentForms;
using NitroLiquor.API.DTOs.Products;
using NitroLiquor.API.DTOs.ProductTaxes;
using NitroLiquor.API.DTOs.Providers;
using NitroLiquor.API.DTOs.Roles;
using NitroLiquor.API.DTOs.UserAddresses;
using NitroLiquor.API.DTOs.Users;
using NitroLiquor.API.Models;

namespace NitroLiquor.API.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Creamos un mapa bidireccional entre el Modelo de BD y el DTO
            CreateMap<ProductCategory, CategoryResponseDTO>().ReverseMap();
            // Mapeos para Categorías
            CreateMap<ProductCategory, CategoryResponseDTO>().ReverseMap();
            CreateMap<CategoryCreateDTO, ProductCategory>();
            CreateMap<CategoryUpdateDTO, ProductCategory>();
            // Mapeos para Proveedores
            CreateMap<Supplier, ProviderResponseDTO>().ReverseMap();
            CreateMap<ProviderCreateDTO, Supplier>();
            CreateMap<ProviderUpdateDTO, Supplier>();
            // Mapeos para Usuarios
            CreateMap<User, UserResponseDTO>().ReverseMap();
            CreateMap<UserCreateDTO, User>();
            CreateMap<UserUpdateDTO, User>();
            // Mapeos para Productos
            CreateMap<Product, ProductResponseDTO>().ReverseMap();
            // Mapeos para ProductTax (Impuestos)
            CreateMap<ProductTax, ProductTaxResponseDTO>().ReverseMap();
            CreateMap<ProductTaxCreateDTO, ProductTax>();
            CreateMap<ProductTaxUpdateDTO, ProductTax>();
            // Mapeos para UserAddress (Direcciones de clientes)
            CreateMap<UserAddress, UserAddressResponseDTO>().ReverseMap();
            CreateMap<UserAddressCreateDTO, UserAddress>();
            CreateMap<UserAddressUpdateDTO, UserAddress>();
            //Mapeos para Roles
            CreateMap<Rol, RoleResponseDTO>();
            CreateMap<RoleCreateDTO, Rol>();
            //Mapeos para movimientos
            CreateMap<MovementCreateDTO, Movement>()
                .ForMember(dest => dest.MovementDetails, opt => opt.MapFrom(src => src.Details));
            CreateMap<MovementDetailCreateDTO, MovementDetail>();
            CreateMap<Movement, MovementResponseDTO>()
                .ForMember(dest => dest.Details, opt => opt.MapFrom(src => src.MovementDetails));
            CreateMap<MovementDetail, MovementDetailResponseDTO>()
                .ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.Name));
            // Mapeos para metodos de pago
            CreateMap<PaymentForm, PaymentFormResponseDTO>();
            CreateMap<PaymentFormCreateDTO, PaymentForm>();

            CreateMap<ProductCreateDTO, Product>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore()); // Lo llenamos manualmente con Cloudinary

            CreateMap<ProductUpdateDTO, Product>()
                .ForMember(dest => dest.ImageUrl, opt => opt.Ignore());

        }
    }
}