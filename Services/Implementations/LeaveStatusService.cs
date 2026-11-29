using MillitaryService.Models;
using MillitaryService.Repositories.Interfaces;
using MillitaryService.Services.Interfaces;

namespace MillitaryService.Services.Implementations
{
    public class LeaveStatusService: ILeaveStatusService
    {
        private readonly IUnitOfWork _unitOfWork;
        public  LeaveStatusService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<LeaveStatus>> GetLeaveStatus()
        {
            return await this._unitOfWork.leaveStatusRepository.Get();
        }
    }
}
