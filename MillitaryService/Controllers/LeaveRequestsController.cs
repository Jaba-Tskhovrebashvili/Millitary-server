using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MillitaryService.DTOs;
using MillitaryService.Services.Implementations;
using MillitaryService.Services.Interfaces;

namespace MillitaryService.Controllers
{
    [Route("api/leave")]
    [ApiController]
    public class LeaveRequestsController : Controller
    {
        private readonly ILeaveRequestsService _leaveRequestsService;
        public LeaveRequestsController(ILeaveRequestsService leaveRequestsService)
        {
            this._leaveRequestsService=leaveRequestsService;
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Get(int id)
        {
            var leaveRequests = await _leaveRequestsService.GetLeaveRequests(id);
            return StatusCode(200, new { success = true, leaveRequests });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> PersonnelRegister([FromBody] LeaveRequestsDto leaveRequest)
        {
            await _leaveRequestsService.AddAsync(leaveRequest);
            return StatusCode(200, new { success = true, message = "შვებულების მოთხოვნა წარმატებით დაემატა" });
        }

        [HttpPut("{id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update([FromBody] LeaveRequestsDto leaveRequest, int id)
        {
            await _leaveRequestsService.UpdateAsync(leaveRequest, id);
            return StatusCode(200, new { success = true, message = "შვებულების სტატუსი წარმატებით შეიცვალა" });
        }
    }
}
