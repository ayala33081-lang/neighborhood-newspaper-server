using AutoMapper;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Mapping;

public class PartAProfile : Profile
{
    public PartAProfile()
    {
        // Users
        CreateMap<User, UserDto>();
        CreateMap<UserPostDto, User>();
        CreateMap<UserUpdateDto, User>();

        // CustomerProfiles
        CreateMap<CustomerProfile, CustomerProfileDto>();
        CreateMap<CustomerProfilePostDto, CustomerProfile>();
        CreateMap<CustomerProfileUpdateDto, CustomerProfile>();

        // Ads, AdStatusHistory, Files, Threads, Messages: יתווספו בהמשך
    }
}