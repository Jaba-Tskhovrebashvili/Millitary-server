using MillitaryService.DTOs;
using MillitaryService.Models;

namespace MillitaryService.Services.Interfaces
{
    public interface ILeaveRequestsService
    {
        Task AddAsync(LeaveRequestsDto newLeaveRequests);
        Task<List<LeaveRequests>> GetLeaveRequests(int personnelId);
        Task UpdateAsync(LeaveRequestsDto leaveRequestsDto, int id);
    }
}
