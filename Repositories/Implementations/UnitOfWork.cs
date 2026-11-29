using MillitaryService.Data;
using MillitaryService.Repositories.Interfaces;

namespace MillitaryService.Repositories.Implementations
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly LibraryDbContext _context;
        public IAdminRepository AdminRepository { get; }
        public IPersonnelRepository PersonnelRepository { get; }
        public IRankRepository RankRepository { get; }
        public ICourseRepository CourseRepository { get; }
        public IMilitaryUnitsRepository MilitaryUnitsRepository { get; }
        public IPersonnelAssignmentsRepository personnelAssignmentsRepository { get; }
        public IPositionsRepository positionsRepository { get; }
        public IPersonnelCoursesRepository personnelCoursesRepository { get; }
        public ILeaveRequestsRepository leaveRequestsRepository { get; }
        public ILeaveStatusRepository leaveStatusRepository { get; }
        public UnitOfWork(
            LibraryDbContext context,
            IAdminRepository adminRepository,
            IPersonnelRepository personnelRepository,
            IRankRepository rankRepository,
            ICourseRepository courseRepository,
            IMilitaryUnitsRepository militaryUnitsRepository,
            IPersonnelAssignmentsRepository personnelAssignmentsRepository,
            IPositionsRepository positionsRepository,
            IPersonnelCoursesRepository personnelCoursesRepository,
            ILeaveRequestsRepository leaveRequestsRepository,
            ILeaveStatusRepository leaveStatusRepository)
        {
            this._context = context;
            this.AdminRepository = adminRepository;
            this.PersonnelRepository = personnelRepository;
            this.RankRepository = rankRepository;
            this.CourseRepository = courseRepository;
            this.MilitaryUnitsRepository = militaryUnitsRepository;
            this.personnelAssignmentsRepository = personnelAssignmentsRepository;
            this.positionsRepository = positionsRepository;
            this.personnelCoursesRepository = personnelCoursesRepository;
            this.leaveRequestsRepository = leaveRequestsRepository;
            this.leaveStatusRepository = leaveStatusRepository;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

    }
}
