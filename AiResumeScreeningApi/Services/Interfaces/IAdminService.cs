using AiResumeScreening.Api.Dtos;
using AiResumeScreeningApi.Dtos;

namespace AiResumeScreeningApi.Services.Interfaces
{
    public interface IAdminService
    {
        Task<CountryCreateDto> CreateCountriesAsync(CountryCreateDto dto);
        Task<IEnumerable<CountryReadDto>> GetAllCountriesAsync();
        Task<IEnumerable<StateReadDto>> GetAllStatesByCountryAsync(int countryId);
        Task<IEnumerable<CityReadDto>> GetAllCitiesByStateAsync(int stateId);
        Task<IEnumerable<DepartmentReadDto>> GetAllDepartmentsAsync();
        Task<IEnumerable<EmploymentTypeReadDto>> GetAllEmploymentTypesAsync();
    }
}
