using MillitaryService.DTOs;
using MillitaryService.Models;
using MillitaryService.Repositories.Interfaces;
using MillitaryService.Services.Interfaces;

namespace MillitaryService.Services.Implementations
{
    public class PersonnelAssignmentsService: IPersonnelAssignmentsService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<PersonnelService> _logger;

        public PersonnelAssignmentsService(IUnitOfWork unitOfWork, ILogger<PersonnelService> logger)
        {
            this._unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task AddAssignmentAsync(PersonnelAssignmentsDto newAssignment)
        {

            var person = await _unitOfWork.PersonnelRepository.GetByIdAsync((int)newAssignment.PersonnelId);
            if (person is null)
                throw new NotFoundException("პირადი შემადგენლობის წევრი ვერ მოიძებნა");

            if (!person.IsActive)
                throw new BadRequestException("დეაქტივირებულ პირს დანიშვნა ვერ მიეცემა");
            
            if(person.EnlistmentDate>newAssignment.StartDate)
                throw new BadRequestException("დაფიქსირდა შეცდომა");


            if (await _unitOfWork.MilitaryUnitsRepository.GetByIdAsync((int)newAssignment.MilitaryUnitId) is null)
                throw new NotFoundException("სამხედრო ნაწილი ვერ მოიძებნა");

            if (await _unitOfWork.positionsRepository.GetByIdAsync((int)newAssignment.PositionId) is null)
                throw new NotFoundException("თანამდებობა ვერ მოიძებნა");

            var currentAssignment =
                await _unitOfWork.personnelAssignmentsRepository.GetCurrentAssignmentAsync(newAssignment.PersonnelId);

            if (currentAssignment != null && newAssignment.StartDate < currentAssignment.StartDate)
                throw new BadRequestException("ახალი დანიშვნა მიმდინარეზე ადრე ვერ დაიწყება");

            if (currentAssignment != null)
                {
                    currentAssignment.IsCurrent = false;
                    currentAssignment.EndDate = newAssignment.StartDate;

                    this._unitOfWork.personnelAssignmentsRepository.Update(currentAssignment);
                }


            var newPersonnelAssaign = new PersonnelAssignments
                {
                 PersonnelId = newAssignment.PersonnelId,
                 MilitaryUnitId=newAssignment.MilitaryUnitId,
                 PositionId=newAssignment.PositionId,
                 StartDate = newAssignment.StartDate,
                 EndDate = null,
                 IsCurrent=true
                };

                await _unitOfWork.personnelAssignmentsRepository.AddAsync(newPersonnelAssaign);

                await _unitOfWork.SaveChangesAsync();

        }

        public async Task<List<PersonnelAssignments>> GetPersonnelAssignments(int personnelId)
        {
            return await this._unitOfWork.personnelAssignmentsRepository.GetPersonnelAssignments(personnelId);
        }

        public async Task UpdatePersonnelAssignments(PersonnelAssignmentsDto personnelAssaign, int assignmentId)
        {

            var assignment = await _unitOfWork.personnelAssignmentsRepository.GetByIdAsync(assignmentId);
            _logger.LogInformation("Assignment: {@Assignment}", assignment);

            if (assignment is null || assignment.PersonnelId != personnelAssaign.PersonnelId)
                throw new NotFoundException("დანიშვნა ვერ მოიძებნა");

            if (personnelAssaign.EndDate is not null && personnelAssaign.EndDate < personnelAssaign.StartDate)
                throw new BadRequestException("დასრულების თარიღი დაწყებამდე ვერ იქნება");
            if (assignment.IsCurrent && personnelAssaign.EndDate is not null)
                throw new BadRequestException("მიმდინარე დანიშვნას დასრულების თარიღი ვერ ექნება");

            if (await _unitOfWork.MilitaryUnitsRepository.GetByIdAsync((int)personnelAssaign.MilitaryUnitId) is null)
                throw new NotFoundException("სამხედრო ნაწილი ვერ მოიძებნა");

            if (await _unitOfWork.positionsRepository.GetByIdAsync((int)personnelAssaign.PositionId) is null)
                throw new NotFoundException("თანამდებობა ვერ მოიძებნა");

            assignment.PersonnelId = personnelAssaign.PersonnelId;
            assignment.MilitaryUnitId = personnelAssaign.MilitaryUnitId;
            assignment.PositionId = personnelAssaign.PositionId;
            assignment.StartDate = personnelAssaign.StartDate;
            assignment.EndDate = personnelAssaign.EndDate;
            assignment.IsCurrent = personnelAssaign.IsCurrent;

            _unitOfWork.personnelAssignmentsRepository.Update(assignment);
            await this._unitOfWork.SaveChangesAsync();
        }


    }
}
