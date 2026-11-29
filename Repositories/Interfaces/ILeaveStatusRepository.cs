using MillitaryService.Models;

namespace MillitaryService.Repositories.Interfaces
{
    public interface ILeaveStatusRepository
    {
        Task<List<LeaveStatus>> Get();
    }
}
