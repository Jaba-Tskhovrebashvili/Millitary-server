using MillitaryService.DTOs;
using MillitaryService.Models;
using MillitaryService.Repositories.Interfaces;
using MillitaryService.Services.Implementations;
using Moq;
using System;
using System.Collections.Generic;
using System.Text;

namespace MillitaryService.Tests.Services
{
    public class PersonnelCoursesServiceTests
    {
        private readonly Mock<IUnitOfWork> _uow = new();
        private readonly Mock<IPersonnelRepository> _personnelRepo = new();
        private readonly Mock<IPersonnelCoursesRepository> _coursesRepo = new();
        private readonly PersonnelCoursesService _service;

        public PersonnelCoursesServiceTests()
        {
            _uow.Setup(u => u.PersonnelRepository).Returns(_personnelRepo.Object);
            _uow.Setup(u => u.personnelCoursesRepository).Returns(_coursesRepo.Object);

            _service = new PersonnelCoursesService(_uow.Object);
        }

        private static PersonnelCoursesDto Dto() => new()
        {
            PersonnelId = 5,
            CourseId = 2,
            EnrollmentDate = new DateTime(2026, 1, 10)
        };

        [Fact]
        public async Task AddAsync_person_not_found_throws()
        {
            _personnelRepo.Setup(r => r.GetByIdAsync(5)).ReturnsAsync((Personnel?)null);

            await Assert.ThrowsAsync<NotFoundException>(() => _service.AddAsync(Dto()));
        }
    }
}
