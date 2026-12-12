using MillitaryService.DTOs;
using MillitaryService.Helpers.Implementations;
using MillitaryService.Helpers.Interfaces;
using MillitaryService.Models;
using MillitaryService.Repositories.Interfaces;
using MillitaryService.Services.Interfaces;

namespace MillitaryService.Services.Implementations
{
    public class PersonnelCoursesService: IPersonnelCoursesService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ICourseValidator _courseValidator;

        public PersonnelCoursesService(IUnitOfWork unitOfWork, ICourseValidator courseValidator)
        {
            this._unitOfWork = unitOfWork;
            this._courseValidator = courseValidator;
        }

        public async Task AddAsync(PersonnelCoursesDto newPersonnelCourses)
        {
            this._courseValidator.ValidatePersonnelCourse(newPersonnelCourses);
            var person = await _unitOfWork.PersonnelRepository.GetByIdAsync((int)newPersonnelCourses.PersonnelId);
            if (person is null || !person.IsActive)
                throw new NotFoundException("პერსონალი ვერ მოიძებნა");

            var createPersonnelCourses = new PersonnelCourses
             {
              PersonnelId=newPersonnelCourses.PersonnelId,
              CourseId=newPersonnelCourses.CourseId,
              EnrollmentDate=newPersonnelCourses.EnrollmentDate,
              CompletionDate = newPersonnelCourses.CompletionDate,
              Result = newPersonnelCourses.Result
             };

                await _unitOfWork.personnelCoursesRepository.AddAsync(createPersonnelCourses);

                await _unitOfWork.SaveChangesAsync();

        }

        public async Task<List<PersonnelCourses>> GetPersonnelCourses(int personnelId)
        {
                var personnelCourses = await _unitOfWork.personnelCoursesRepository.GetPersonnelCourses(personnelId);
                return personnelCourses;
        }

        public async Task UpdateAsync(PersonnelCoursesDto PersonnelCourses, int id)
        {
            this._courseValidator.ValidatePersonnelCourse(PersonnelCourses);
            var persCourses = new PersonnelCourses {
             Id = id,
             PersonnelId= PersonnelCourses.PersonnelId,
             CourseId= PersonnelCourses.CourseId,
             EnrollmentDate= PersonnelCourses.EnrollmentDate,
             CompletionDate = PersonnelCourses.CompletionDate,
             Result = PersonnelCourses.Result
            };

                _unitOfWork.personnelCoursesRepository.UpdateAsync(persCourses);
                await _unitOfWork.SaveChangesAsync();
        }
    }
}
