using ForTest.Data.Models;
using ForTest.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ForTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SurahQuranController : ControllerBase
    {
        public IRepository<SurahQuran> _surahQuranRepository { get; set; }
        public SurahQuranController(IRepository<SurahQuran> surahQuranRepository)
        {
            _surahQuranRepository = surahQuranRepository;
        }
        [HttpPost, Route("AddSurah")]
        public async Task<IActionResult> Add(SurahQuran project)
        {
            try
            {
                var result = _surahQuranRepository.Add(project);
                return Ok(result);
            }
            catch (Exception ex)
            {

                throw;
            }

        }
        [HttpGet, Route("GetAllSurahs")]
        public async Task<IActionResult> GetAllProjects()
        {
            try
            {
                var employees = _surahQuranRepository.GetAll();
                return Ok(employees);
            }
            catch (Exception ex)
            {

                throw;
            }

        }
        [HttpGet, Route("GetById")]
        public async Task<IActionResult> GetAllTaskById(int Id)
        {
            try
            {
                var tasks = _surahQuranRepository.Get(Id);
                return Ok(tasks);
            }
            catch (Exception ex)
            {

                throw;
            }

        }
    }
}
