using AutoMapper;
using HMS.BLL.Dtos;
using HMS.DAL.Entities;

namespace HMS.BLL.Mapper
{
    public class CustomProfile : Profile
    {
        public CustomProfile()
        {
            CreateMap<Hospital, HospitalDto>().ReverseMap();
            CreateMap<Department, DepartmentDto>().ReverseMap();
        }
    }
}
