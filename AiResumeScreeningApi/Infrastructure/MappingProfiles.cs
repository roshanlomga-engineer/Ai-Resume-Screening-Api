using AiResumeScreening.Api.Dtos;
using AiResumeScreeningApi.Dtos;
using AiResumeScreeningApi.Models;
using AutoMapper;

namespace AiResumeScreening.Api.Infrastructure
{
    public class MappingProfiles:Profile
    {
        /// <summary>
        /// What is the use of this class
        /// It automation DI, not just registration.
        /// </summary>
        public MappingProfiles()
        {
            CreateMap<JobSpResult, JobReadDto>();
            CreateMap<Job, JobReadDto>();
            CreateMap<Countries, CountryReadDto>();
            CreateMap<States, StateReadDto>();
            CreateMap<Cities, CityReadDto>();
            CreateMap<Departments, DepartmentReadDto>();
            CreateMap<EmploymentTypes, EmploymentTypeReadDto>();
            CreateMap<Skills, SkillsReadDto>();
            CreateMap<Skills, SkillsCreateDto>();
            CreateMap<SkillsCreateDto, Skills>();
            CreateMap<Users, UsersReadDto>();
        }

    }
}
