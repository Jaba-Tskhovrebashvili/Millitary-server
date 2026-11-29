using MillitaryService.Models;

namespace MillitaryService.Repositories.Interfaces
{
    public interface ILeaveRequestsRepository
    {
        Task AddAsync(LeaveRequests leaveRequests);
        Task<List<LeaveRequests>> GetLeaveRequests(int personnelId);
        void UpdateAsync(LeaveRequests leaveRequests);
    }
}
