using BusinessLogic.Interfaces;
using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class RoleAssignmentController : ControllerBase
    {
        private IRoleAssignmentService _roleAssignmentService;
        public RoleAssignmentController(IRoleAssignmentService roleAssignmentService)
        {
            _roleAssignmentService = roleAssignmentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _roleAssignmentService.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _roleAssignmentService.GetById(id));
        }

        [HttpPost]
        public async Task<IActionResult> Add(НазначенияРолей roleAssignment)
        {
            await _roleAssignmentService.Create(roleAssignment);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(НазначенияРолей roleAssignment)
        {
            await _roleAssignmentService.Update(roleAssignment);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            await _roleAssignmentService.Delete(id);
            return Ok();
        }
    }
}