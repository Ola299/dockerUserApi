using AutoMapper;
using UserTaskApi.Models;

namespace UserTaskApi.Mappings   // ? wa¿na przestrzeñ nazw
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            CreateMap<User, UserDto>();
        }
    }
}

