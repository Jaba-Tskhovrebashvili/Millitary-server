using System;
using System.Collections.Generic;
using System.Text;
using MillitaryService.DTOs;
using MillitaryService.Helpers.Implementations;


namespace MillitaryService.Tests.Helpers
{
    public class PersonnelHelperTests
    {
        private readonly PersonnelHelper _helper = new();

        private static PersonnelDto ValidPersonnel() => new()
        {
            Name = "Giorgi",
            Surname = "Beridze",
            Email = "giorgi@mail.ge",
            PersonalNumber = "01001012345",
            DateOfBirth = DateTime.Today.AddYears(-25),
            RankId = 1,
            PhoneNumber = "555123456",
            EnlistmentDate = DateTime.Today.AddYears(-2),
            IsActive = true
        };
        private const string TooLong = "aaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaa";


        [Fact]
        public async Task Valid_personnel_passes()
        {
            var dto = ValidPersonnel();
            var result = await _helper.PersonnelValidate(dto);
            Assert.Same(dto, result);
        }

        [Theory]
        [InlineData("")]
        [InlineData("not-an-email")]
        [InlineData("a@b")]
        public async Task Invalid_email_throws(string email)
        {
            var dto = ValidPersonnel();
            dto.Email = email;

            var ex = await Assert.ThrowsAsync<BadRequestException>(() => _helper.PersonnelValidate(dto));
            Assert.Equal("მეილი არავალიდურია", ex.Message);
        }

        [Theory]
        [InlineData("123")]           // too short
        [InlineData("0100101234X")]   // 11 chars, but contains a letter
        [InlineData("010010123456")]  // 12 chars – too long
        public async Task Invalid_personal_number_throws(string number)
        {
            var dto = ValidPersonnel();
            dto.PersonalNumber = number;

            var ex = await Assert.ThrowsAsync<BadRequestException>(() => _helper.PersonnelValidate(dto));

            Assert.Equal("პირადი ნომერი უნდა შეადგენდეს 11 სიმბოლოს!", ex.Message);
        }

        [Fact]
        public async Task Under_18_throws()
        {
            var dto = ValidPersonnel();
            dto.DateOfBirth = DateTime.Today.AddYears(-18).AddDays(1);

            var ex = await Assert.ThrowsAsync<BadRequestException>(() => _helper.PersonnelValidate(dto));

            Assert.Equal("პერსონალი უნდა იყოს სრულწლოვანი", ex.Message);
        }


        [Fact]
        public async Task Exactly_18_today_passes()
        {
            var dto = ValidPersonnel();
            dto.DateOfBirth = DateTime.Today.AddYears(-18);
            dto.EnlistmentDate = DateTime.Today;  

            var result = await _helper.PersonnelValidate(dto);

            Assert.Same(dto, result);
        }

        [Theory]
        [InlineData("")]
        [InlineData("j")]
        [InlineData(TooLong)]
        public async Task Invalid_name_throws(string name)
        {
            var dto = ValidPersonnel();
            dto.Name = name;

            var ex = await Assert.ThrowsAsync<BadRequestException>(() => _helper.PersonnelValidate(dto));

            Assert.Equal("სახელი უნდა შეიცავდეს 2-დან 50 სიმბოლომდე", ex.Message);
        }

        [Theory]
        [InlineData("")]
        [InlineData("j")]
        [InlineData(TooLong)]
        public async Task Invalid_surname_throws(string surname)
        {
            var dto = ValidPersonnel();
            dto.Surname = surname;

            var ex = await Assert.ThrowsAsync<BadRequestException>(() => _helper.PersonnelValidate(dto));

            Assert.Equal("გვარი უნდა შეიცავდეს 2-დან 50 სიმბოლომდე", ex.Message);
        }


    }
}
