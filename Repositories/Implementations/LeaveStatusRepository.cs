using Microsoft.EntityFrameworkCore;
using MillitaryService.Data;
using MillitaryService.Models;
using MillitaryService.Repositories.Interfaces;

namespace MillitaryService.Repositories.Implementations
{
    public class LeaveStatusRepository: ILeaveStatusRepository
    {
        private readonly LibraryDbContext _context;
        public LeaveStatusRepository(LibraryDbContext context) { 
         this._context= context;
        }

        public async Task<List<LeaveStatus>> Get()
        {
            return await this._context.LeaveStatus.ToListAsync();  
        }
    }
}
