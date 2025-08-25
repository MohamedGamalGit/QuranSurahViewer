using ForTest.Data.Models;
using ForTest.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ForTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]

    public class ProjectsController : ControllerBase
    {
        public IRepository<Project> _projectRepository { get; set; }
        public ProjectsController(IRepository<Project> projectRepository)
        {
            _projectRepository = projectRepository;
        }

        [HttpPost,Route("AddProject")]
        public async Task<IActionResult> Add(Project project)
        {
            try
            {
                var result = _projectRepository.Add(project);
                return Ok(result);
            }
            catch (Exception ex)
            {

                throw;
            }
            
        }
        [HttpGet, Route("GetAllProjects")]
        public async Task<IActionResult> GetAllProjects()
        {
            try
            {
                var employees = _projectRepository.GetAll();
                return Ok(employees);
            }
            catch (Exception ex)
            {

                throw;
            }

        }
    }
}
