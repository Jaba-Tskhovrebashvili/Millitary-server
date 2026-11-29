using Microsoft.EntityFrameworkCore;
using MillitaryService.Data;
using MillitaryService.Models;
using MillitaryService.Repositories.Interfaces;

namespace MillitaryService.Repositories.Implementations
{
    public class LeaveRequestsRepository: ILeaveRequestsRepository
    {
        private readonly LibraryDbContext _context;
        public LeaveRequestsRepository(LibraryDbContext context) {
         this._context= context;
        }

        public async Task AddAsync(LeaveRequests leaveRequests)
        {
            await _context.LeaveRequests.AddAsync(leaveRequests);
        }

        public async Task<List<LeaveRequests>> GetLeaveRequests(int personnelId)
        {
            return await _context.LeaveRequests
                         .Where(x => x.PersonnelId == personnelId)
                         .Include(x => x.Status)
                         .OrderByDescending(x => x.RequestDate)
                         .ToListAsync();
        }

        public void UpdateAsync(LeaveRequests leaveRequests)
        {
            _context.LeaveRequests.Update(leaveRequests);
        }
    }
}
