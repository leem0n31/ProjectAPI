using BusinessLogic.Interfaces;
using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudyGroupController : ControllerBase
    {
        private IStudyGroupService _studyGroupService;
        public StudyGroupController(IStudyGroupService studyGroupService)
        {
            _studyGroupService = studyGroupService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _studyGroupService.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _studyGroupService.GetById(id));
        }

        [HttpPost]
        public async Task<IActionResult> Add(УчебныеГруппы studyGroup)
        {
            await _studyGroupService.Create(studyGroup);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(УчебныеГруппы studyGroup)
        {
            await _studyGroupService.Update(studyGroup);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            await _studyGroupService.Delete(id);
            return Ok();
        }
    }
}