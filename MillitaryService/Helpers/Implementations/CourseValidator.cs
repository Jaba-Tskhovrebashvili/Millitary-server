using MillitaryService.DTOs;
using MillitaryService.Helpers.Interfaces;
using MillitaryService.Models;

namespace MillitaryService.Helpers.Implementations
{
    public class CourseValidator : ICourseValidator
    {
        private const int NameMinLength = 2;
        private const int NameMaxLength = 100;
        private const int DescriptionMaxLength = 1000;
        private const int MinDurationInWeeks = 1;
        private const int MaxDurationInWeeks = 104;

        public void ValidateCourse(CoursesDto course)
        {
            if (string.IsNullOrWhiteSpace(course.Name) ||
                course.Name.Trim().Length is < NameMinLength or > NameMaxLength)
                throw new BadRequestException($"კურსის სახელი უნდა შეიცავდეს {NameMinLength}-დან {NameMaxLength} სიმბოლომდე");

            if (course.Description is not null && course.Description.Length > DescriptionMaxLength)
                throw new BadRequestException($"აღწერა არ უნდა აღემატებოდეს {DescriptionMaxLength} სიმბოლოს");

            if (course.DurationInWeeks is < MinDurationInWeeks or > MaxDurationInWeeks)
                throw new BadRequestException($"კურსის ხანგრძლივობა უნდა იყოს {MinDurationInWeeks}-დან {MaxDurationInWeeks} კვირამდე");
        }

        public void ValidatePersonnelCourse(PersonnelCoursesDto enrolment)
        {
            if (enrolment.PersonnelId <= 0)
                throw new BadRequestException("პერსონალის არჩევა აუცილებელია!");

            if (enrolment.CourseId <= 0)
                throw new BadRequestException("კურსის არჩევა აუცილებელია!");

            if (enrolment.EnrollmentDate == default)
                throw new BadRequestException("ჩარიცხვის თარიღი აუცილებელია!");

            if (enrolment.Result is not null && !Enum.IsDefined(enrolment.Result.Value))
                throw new BadRequestException("კურსის შედეგი არასწორია!");

            var isFinished = enrolment.Result is CourseResult.SuccessfullyCompleted or CourseResult.Failed;

            if (enrolment.CompletionDate is null)
            {
                if (isFinished)
                    throw new BadRequestException("დასრულებულ კურსს უნდა ჰქონდეს დასრულების თარიღი");
                return;
            }

            if (!isFinished)
                throw new BadRequestException("დაუსრულებელ კურსს არ უნდა ჰქონდეს დასრულების თარიღი");

            if (enrolment.CompletionDate.Value.Date < enrolment.EnrollmentDate.Date)
                throw new BadRequestException("დასრულების თარიღი ჩარიცხვის თარიღამდე ვერ იქნება");

            if (enrolment.CompletionDate.Value.Date > DateTime.Today)
                throw new BadRequestException("დასრულების თარიღი მომავალში ვერ იქნება");
        }
    }
}