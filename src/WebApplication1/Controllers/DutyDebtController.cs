using BusinessLogic.Interfaces;
using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DutyDebtController : ControllerBase
    {
        private IDutyDebtService _dutyDebtService;
        public DutyDebtController(IDutyDebtService dutyDebtService)
        {
            _dutyDebtService = dutyDebtService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _dutyDebtService.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _dutyDebtService.GetById(id));
        }

        [HttpPost]
        public async Task<IActionResult> Add(ДолгиПоДежурствам dutyDebt)
        {
            await _dutyDebtService.Create(dutyDebt);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(ДолгиПоДежурствам dutyDebt)
        {
            await _dutyDebtService.Update(dutyDebt);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            await _dutyDebtService.Delete(id);
            return Ok();
        }
    }
}