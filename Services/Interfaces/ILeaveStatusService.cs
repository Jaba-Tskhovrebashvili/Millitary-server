using MillitaryService.Models;

namespace MillitaryService.Services.Interfaces
{
    public interface ILeaveStatusService
    {
        Task<List<LeaveStatus>> GetLeaveStatus();
    }
}
