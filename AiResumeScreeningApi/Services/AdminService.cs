using AiResumeScreeningApi.Dtos;
using AiResumeScreeningApi.Repositories.Interfaces;
using AiResumeScreeningApi.Services.Interfaces;
using AutoMapper;

namespace AiResumeScreeningApi.Services
{
    public class AdminService(IAdminRepository repo, IMapper mapper) : Interfaces.IAdminService
    {
        public Task<CountryCreateDto> CreateCountriesAsync(CountryCreateDto dto)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<CountryReadDto>> GetAllCountriesAsync()
        {
            var countries = await repo.GetAllCountryAsync();
            return countries.Select(j => mapper.Map<CountryReadDto>(j));
        }
        public async Task<IEnumerable<StateReadDto>> GetAllStatesByCountryAsync(int countryId)
        {
            var states = await repo.GetStatesByCountryAsync(countryId);
            return states.Select(j => mapper.Map<StateReadDto>(j));
        }
        public async Task<IEnumerable<CityReadDto>> GetAllCitiesByStateAsync(int stateId)
        {
            var cities = await repo.GetCitiesByStateAsync(stateId);
            return cities.Select(j => mapper.Map<CityReadDto>(j));
        }

        public async Task<IEnumerable<DepartmentReadDto>> GetAllDepartmentsAsync()
        {
            var departments = await repo.GetAllDepartmentsAsync();
            return departments.Select(j => mapper.Map<DepartmentReadDto>(j));
        }

        public async Task<IEnumerable<EmploymentTypeReadDto>> GetAllEmploymentTypesAsync()
        {
            var employmentTypes = await repo.GetAllEmploymentTypesAsync();
            return employmentTypes.Select(j => mapper.Map<EmploymentTypeReadDto>(j));
        }
    }
}
