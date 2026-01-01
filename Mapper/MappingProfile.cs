using AutoMapper;
using JwtAuth.Dto;
using JwtAuth.Entities;

//--- IGNORE ---
//--- END IGNORE ---
namespace JwtAuth.Mapper
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>();
        }
    }
}