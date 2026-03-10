using AutoMapper;
using KRT.Bank.Application.DTOs;
using KRT.Bank.Domain.Entities;


namespace KRT.Bank.Application.Mappings
{
    public class AccountProfile : Profile
    {
        public AccountProfile()
        {
            CreateMap<Account, AccountResponse>()
                .ForMember(dest => dest.Cpf, opt => opt.MapFrom(src => src.Cpf.Value));
        }
    }
}
