using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MillitaryService.Services.Implementations;
using MillitaryService.Services.Interfaces;

namespace MillitaryService.Controllers
{
    [Route("api/leave-status")]
    [ApiController]
    public class LeaveStatusController : Controller
    {
        private readonly ILeaveStatusService _leaveStatusService;

        public LeaveStatusController(ILeaveStatusService leaveStatusService)
        {
            this._leaveStatusService = leaveStatusService;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Get()
        {
            var leaveStatus = await this._leaveStatusService.GetLeaveStatus();
            return StatusCode(200, new { success = true, leaveStatus });
        }
    }
}
