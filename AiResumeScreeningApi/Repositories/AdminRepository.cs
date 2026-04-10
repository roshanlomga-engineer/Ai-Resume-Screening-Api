using AiResumeScreening.Api.Infrastructure;
using AiResumeScreeningApi.Dtos;
using AiResumeScreeningApi.Models;
using AiResumeScreeningApi.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AiResumeScreeningApi.Repositories
{
    public class AdminRepository(AppDbContext db) :Interfaces.IAdminRepository
    {
        public async Task<List<Countries>> GetAllCountryAsync()
        {
            var countries = await db.Countries.FromSqlInterpolated($"Select * from Countries;").ToListAsync();
            return countries;
        }
        public async Task<List<States>> GetStatesByCountryAsync(int countryId)
        {
            var states = await db.States.FromSqlInterpolated($"Select * from States where countryId={countryId};").ToListAsync();
            return states;
        }
        public async Task<List<Cities>> GetCitiesByStateAsync(int stateId)
        {
            var cities = await db.Cities.FromSqlInterpolated($"Select * from Cities where stateId={stateId};").ToListAsync();
            return cities;
        }

        public async Task<List<Departments>> GetAllDepartmentsAsync()
        {
            var depatments = await db.Departments.FromSqlInterpolated($"Select * from Departments;").ToListAsync();
            return depatments;
        }

        public async Task<List<EmploymentTypes>> GetAllEmploymentTypesAsync()
        {
            var employmenttypes = await db.EmploymentTypes.FromSqlInterpolated($"Select * from Employmenttypes").ToListAsync();
            return employmenttypes;
        }
        
    }
}
