using ForTest.Data.Models;
using ForTest.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ForTest.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksController : ControllerBase
    {
        public IRepository<PTask> _taskRepository { get; set; }
        public TasksController(IRepository<PTask> taskRepository)
        {
            _taskRepository = taskRepository;
        }

        [HttpPost, Route("AddTask")]
        public async Task<IActionResult> Add(PTask task)
        {
            try
            {
                var result = _taskRepository.Add(task);
                return Ok(result);
            }
            catch (Exception ex)
            {

                throw;
            }

        }
        [HttpPost, Route("EditTask")]
        public async Task<IActionResult> EditTask(PTask task)
        {
            try
            {
                _taskRepository.Edit(task);
                return Ok();
            }
            catch (Exception ex)
            {

                throw;
            }

        }
        [HttpGet, Route("GetAllTasksByProjectId")]
        public async Task<IActionResult> EditTask(int Id)
        {
            try
            {
                var tasks = _taskRepository.GetAll().Where(x=>x.ProjectId==Id).ToList();
                return Ok(tasks);
            }
            catch (Exception ex)
            {

                throw;
            }

        }
        [HttpGet, Route("GetAllTasks")]
        public async Task<IActionResult> GetAllTasks()
        {
            try
            {
                var tasks = _taskRepository.GetAll();
                return Ok(tasks);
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
                var tasks = _taskRepository.Get(Id);
                return Ok(tasks);
            }
            catch (Exception ex)
            {

                throw;
            }

        }
    }
}
