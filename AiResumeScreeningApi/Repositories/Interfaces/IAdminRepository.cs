using AiResumeScreeningApi.Dtos;
using AiResumeScreeningApi.Models;

namespace AiResumeScreeningApi.Repositories.Interfaces
{
    public interface IAdminRepository
    {
        Task<List<Countries>> GetAllCountryAsync();
        Task<List<Departments>> GetAllDepartmentsAsync();
        Task<List<EmploymentTypes>> GetAllEmploymentTypesAsync();
        Task<List<States>> GetStatesByCountryAsync(int countryId);
        Task<List<Cities>> GetCitiesByStateAsync(int stateId);
    }
}
