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

        // Ads (Size.Name -> SizeName וכו' ממופה אוטומטית לפי שם)
        CreateMap<Ad, AdDto>();
        CreateMap<AdPostDto, Ad>();
        CreateMap<AdUpdateDto, Ad>();

        // AdStatusHistory
        CreateMap<AdStatusHistory, AdStatusHistoryDto>()
            .ForMember(d => d.ChangedByName, o => o.MapFrom(s => s.ChangedByUser.FullName));
        CreateMap<AdStatusHistoryPostDto, AdStatusHistory>();

        // Files
        CreateMap<FileRecord, FileDto>()
            .ForMember(d => d.UploadedByName, o => o.MapFrom(s => s.UploadedByUser.FullName));
        CreateMap<FilePostDto, FileRecord>();
        CreateMap<FileUpdateDto, FileRecord>();

        // Threads
        CreateMap<MessageThread, ThreadDto>();
        CreateMap<MessageThread, ThreadDetailsDto>();
        CreateMap<ThreadPostDto, MessageThread>();

        // Messages
        CreateMap<Message, MessageDto>()
            .ForMember(d => d.SenderName, o => o.MapFrom(s => s.Sender.FullName));
        CreateMap<MessagePostDto, Message>();
        CreateMap<MessageUpdateDto, Message>();
    }
}