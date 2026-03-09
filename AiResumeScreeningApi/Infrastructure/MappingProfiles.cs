using AiResumeScreening.Api.Dtos;
using AiResumeScreeningApi.Models;
using AutoMapper;

namespace AiResumeScreening.Api.Infrastructure
{
    public class MappingProfiles:Profile
    {
        /// <summary>
        /// What is the use of this class
        /// 
        /// </summary>
        public MappingProfiles()
        {
            CreateMap<Job, JobReadDto>();
        }

    }
}
