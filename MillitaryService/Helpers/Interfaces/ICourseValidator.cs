using MillitaryService.DTOs;

namespace MillitaryService.Helpers.Interfaces
{
    public interface ICourseValidator
    {
        void ValidateCourse(CoursesDto course);
        void ValidatePersonnelCourse(PersonnelCoursesDto enrolment);
    }
}
