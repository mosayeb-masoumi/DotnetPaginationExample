using AutoMapper;
using PaginationExample.Dtos;
using PaginationExample.Entities;

namespace PaginationExample.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>();
            CreateMap<Job, JobDto>();

            CreateMap<UserCreateDto, User>();
            CreateMap<JobCreateDto, Job>();  
            CreateMap<UserUpdateDto, User>();
        }
    }
}
