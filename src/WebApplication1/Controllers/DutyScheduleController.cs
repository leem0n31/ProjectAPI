using BusinessLogic.Interfaces;
using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DutyScheduleController : ControllerBase
    {
        private IDutyScheduleService _dutyScheduleService;
        public DutyScheduleController(IDutyScheduleService dutyScheduleService)
        {
            _dutyScheduleService = dutyScheduleService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _dutyScheduleService.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _dutyScheduleService.GetById(id));
        }

        [HttpPost]
        public async Task<IActionResult> Add(РасписаниеДежурств dutySchedule)
        {
            await _dutyScheduleService.Create(dutySchedule);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(РасписаниеДежурств dutySchedule)
        {
            await _dutyScheduleService.Update(dutySchedule);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            await _dutyScheduleService.Delete(id);
            return Ok();
        }
    }
}