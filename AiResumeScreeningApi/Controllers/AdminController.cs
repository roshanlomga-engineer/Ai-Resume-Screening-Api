using AiResumeScreeningApi.Dtos;
using AiResumeScreeningApi.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AiResumeScreeningApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController(IAdminService adminService) : ControllerBase
    {
        [HttpGet("Countries")]
        public async Task<ActionResult<IEnumerable<CountryReadDto>>> GetCountries()
        {
            return Ok(await adminService.GetAllCountriesAsync());
        }
        /// <summary>
        /// use this method if we sent param in the route as below:
        /// .../api/Admin/States/2
        /// </summary>
        /// <param name="countryId"></param>
        /// <returns></returns>
        //[HttpGet("States/{countryId}")]
        //public async Task<ActionResult<IEnumerable<CountryReadDto>>> GetStatesByCountry(int countryId)
        //{
        //    return Ok(await adminService.GetAllStatesByCountryAsync(countryId));
        //}
        [HttpGet("States")] 
        public async Task<ActionResult<IEnumerable<CountryReadDto>>> GetStatesByCountry(int countryId)
        {
            // ASP.NET Core will automatically look for 'countryId' in the Query String
            return Ok(await adminService.GetAllStatesByCountryAsync(countryId));
        }
        /// <summary>
        /// use this method if we sent param in the route as below:
        /// .../api/Admin/Cities/2 
        /// </summary>
        /// <param name="stateId"></param>
        /// <returns></returns>
        //[HttpGet("Cities/{stateId}")]
        //public async Task<ActionResult<IEnumerable<CountryReadDto>>> GetCitiesByState(int stateId)
        //{
        //    return Ok(await adminService.GetAllCitiesByStateAsync(stateId));
        //}

        [HttpGet("Cities")]
        public async Task<ActionResult<IEnumerable<CountryReadDto>>> GetCitiesByState(int stateId)
        {
            return Ok(await adminService.GetAllCitiesByStateAsync(stateId));
        }

        [HttpGet("Departments")]
        public async Task<ActionResult<IEnumerable<CountryReadDto>>> GetAllDepartments()
        {
            return Ok(await adminService.GetAllDepartmentsAsync());
        }
        [HttpGet("Employmenttypes")]
        public async Task<ActionResult<IEnumerable<CountryReadDto>>> GetAllEmploymentTypes()
        {
            return Ok(await adminService.GetAllEmploymentTypesAsync());
        }
    }
}
