using MillitaryService.DTOs;
using MillitaryService.Models;
using MillitaryService.Repositories.Interfaces;
using MillitaryService.Services.Interfaces;

namespace MillitaryService.Services.Implementations
{
    public class LeaveRequestsService: ILeaveRequestsService
    {
        private readonly IUnitOfWork _unitOfWork;
        public  LeaveRequestsService(IUnitOfWork unitOfWork)
        {
            this._unitOfWork=unitOfWork;
        }

        public async Task AddAsync(LeaveRequestsDto newLeaveRequests)
        {
            var person = await _unitOfWork.PersonnelRepository.GetByIdAsync((int)newLeaveRequests.PersonnelId);
            if (person is null || !person.IsActive)
                throw new NotFoundException("პერსონალი ვერ მოიძებნა");

            var createLeaveRequest = new LeaveRequests {
                PersonnelId = newLeaveRequests.PersonnelId,
                StartDate = newLeaveRequests.StartDate,
                EndDate=newLeaveRequests.EndDate,
                Reason = newLeaveRequests.Reason,
                StatusId = newLeaveRequests.StatusId,
                RequestDate = newLeaveRequests.RequestDate
            };

            await this._unitOfWork.leaveRequestsRepository.AddAsync(createLeaveRequest);
            await this._unitOfWork.SaveChangesAsync();
        }

        public async Task<List<LeaveRequests>> GetLeaveRequests(int personnelId)
        {
            var leaveRequests = await _unitOfWork.leaveRequestsRepository.GetLeaveRequests(personnelId);
            return leaveRequests;
        }

        public async Task UpdateAsync(LeaveRequestsDto leaveRequestsDto, int id)
        {
            var leaveRequests = new LeaveRequests { 
                Id = id,
                PersonnelId= leaveRequestsDto.PersonnelId,
                StartDate= leaveRequestsDto.StartDate,
                EndDate= leaveRequestsDto.EndDate,
                Reason= leaveRequestsDto.Reason,
                StatusId= leaveRequestsDto.StatusId,
                RequestDate = leaveRequestsDto.RequestDate
            };

            _unitOfWork.leaveRequestsRepository.UpdateAsync(leaveRequests);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
