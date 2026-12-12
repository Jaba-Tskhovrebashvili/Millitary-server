using MillitaryService.Models;
using MillitaryService.Repositories.Interfaces;
using MillitaryService.Services.Implementations;
using Moq;

namespace MillitaryService.Tests.Services
{
    public class MilitaryUnitsServiceTests
    {
        private readonly Mock<IUnitOfWork> _uow = new();
        private readonly Mock<IMilitaryUnitsRepository> _repo = new();
        private readonly MilitaryUnitsService _service;

        public MilitaryUnitsServiceTests()
        {
            _uow.Setup(u => u.MilitaryUnitsRepository).Returns(_repo.Object);
            _service = new MilitaryUnitsService(_uow.Object);
        }

        [Theory]
        [InlineData(0, 0)]
        [InlineData(15, 1)]
        [InlineData(16, 2)]
        [InlineData(30, 2)]
        [InlineData(31, 3)]
        public async Task GetMilitaryUnits_CalculatesTotalPages(int count, int expectedPages)
        {
            _repo.Setup(r => r.SearchAsync(It.IsAny<string?>(), It.IsAny<int>(), 15))
                 .ReturnsAsync((new List<MilitaryUnits>(), count));

            var result = await _service.GetMilitaryUnits("", 1);

            Assert.Equal(expectedPages, result.totalPages);
            Assert.Equal(count, result.count);
        }

        [Fact]
        public async Task GetMilitaryUnits_ReturnsItemsFromRepository()
        {
            var units = new List<MilitaryUnits>
            {
                new() { Id = 1, Name = "Alpha" },
                new() { Id = 2, Name = "Bravo" }
            };
            _repo.Setup(r => r.SearchAsync("a", 2, 15)).ReturnsAsync((units, 2));

            var result = await _service.GetMilitaryUnits("a", 2);

            Assert.Same(units, result.militaryUnits);
        }
    }
}