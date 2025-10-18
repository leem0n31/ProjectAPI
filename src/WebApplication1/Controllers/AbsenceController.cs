using BusinessLogic.Interfaces;
using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AbsenceController : ControllerBase
    {
        private IAbsenceService _absenceService;
        public AbsenceController(IAbsenceService absenceService)
        {
            _absenceService = absenceService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _absenceService.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _absenceService.GetById(id));
        }

        [HttpPost]
        public async Task<IActionResult> Add(Пропуски absence)
        {
            await _absenceService.Create(absence);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(Пропуски absence)
        {
            await _absenceService.Update(absence);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            await _absenceService.Delete(id);
            return Ok();
        }
    }
}