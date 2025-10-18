using BusinessLogic.Interfaces;
using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ReplacementRequestController : ControllerBase
    {
        private IReplacementRequestService _replacementRequestService;
        public ReplacementRequestController(IReplacementRequestService replacementRequestService)
        {
            _replacementRequestService = replacementRequestService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _replacementRequestService.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _replacementRequestService.GetById(id));
        }

        [HttpPost]
        public async Task<IActionResult> Add(ЗапросыНаЗамену replacementRequest)
        {
            await _replacementRequestService.Create(replacementRequest);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(ЗапросыНаЗамену replacementRequest)
        {
            await _replacementRequestService.Update(replacementRequest);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            await _replacementRequestService.Delete(id);
            return Ok();
        }
    }
}