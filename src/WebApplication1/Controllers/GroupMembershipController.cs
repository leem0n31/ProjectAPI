using BusinessLogic.Interfaces;
using DataAccess.Models;
using Microsoft.AspNetCore.Mvc;

namespace BackendApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class GroupMembershipController : ControllerBase
    {
        private IGroupMembershipService _groupMembershipService;
        public GroupMembershipController(IGroupMembershipService groupMembershipService)
        {
            _groupMembershipService = groupMembershipService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _groupMembershipService.GetAll());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            return Ok(await _groupMembershipService.GetById(id));
        }

        [HttpPost]
        public async Task<IActionResult> Add(ЧленствоВгруппах groupMembership)
        {
            await _groupMembershipService.Create(groupMembership);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Update(ЧленствоВгруппах groupMembership)
        {
            await _groupMembershipService.Update(groupMembership);
            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            await _groupMembershipService.Delete(id);
            return Ok();
        }
    }
}