using Microsoft.CodeAnalysis.FlowAnalysis;
using MillitaryService.DTOs;
using MillitaryService.Helpers.Interfaces;
using System.Net.Mail;
using System.Text.RegularExpressions;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace MillitaryService.Helpers.Implementations
{
    public class PersonnelHelper: IPersonnelHelper
    {
        public PersonnelHelper() { }
        private const int MaxEmailLength = 254;


        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email) || email.Length > MaxEmailLength)
             return false;
           
            if (!MailAddress.TryCreate(email, out var address) || address.Address != email.Trim())
             return false;
            
            var host = address.Host;
            var lastDot = host.LastIndexOf('.');
             return lastDot > 0 && lastDot < host.Length - 1;
        }

        public async Task<PersonnelDto> PersonnelValidate(PersonnelDto personnel)
        {
            DateTime today = DateTime.Today;


                if (string.IsNullOrWhiteSpace(personnel.Email) || !IsValidEmail(personnel.Email)) 
                {
                    throw new BadRequestException("მეილი არავალიდურია");
                }

                if (string.IsNullOrWhiteSpace(personnel.Name) || personnel.Name.Trim().Length is < 2 or > 50)
                {
                    throw new BadRequestException("სახელი უნდა შეიცავდეს 2-დან 50 სიმბოლომდე");
                }

                if (string.IsNullOrWhiteSpace(personnel.Surname) || personnel.Surname.Trim().Length is < 2 or > 50)
                {
                    throw new BadRequestException("გვარი უნდა შეიცავდეს 2-დან 50 სიმბოლომდე");
                }

                if (personnel.PersonalNumber is null || personnel.PersonalNumber.Length != 11 || !personnel.PersonalNumber.All(char.IsDigit))
                {
                    throw new BadRequestException("პირადი ნომერი უნდა შეადგენდეს 11 სიმბოლოს!");
                }

                if (personnel.DateOfBirth == default)
                {
                    throw new BadRequestException("დაბადების თარიღი აუცილებელია!");
                }

                int age = today.Year - personnel.DateOfBirth.Year;
                if (personnel.DateOfBirth.Month > today.Month || (personnel.DateOfBirth.Month == today.Month && personnel.DateOfBirth.Day > today.Day))
                {
                    age--;
                }

                if (age < 18)
                {
                    throw new BadRequestException("პერსონალი უნდა იყოს სრულწლოვანი");
                }

                if (personnel.RankId <= 0)
                {
                    throw new BadRequestException("რანგის არჩევა აუცილებელია!");
                }
                if (!string.IsNullOrWhiteSpace(personnel.PhoneNumber) &&
                    (personnel.PhoneNumber.Length < 4 || personnel.PhoneNumber.Length > 50))
                {
                    throw new BadRequestException("ტელეფონის ნომერი უნდა შეიცავდეს 4-დან 50 სიმბოლომდე!");
                }
                if (personnel.EnlistmentDate == default)
                {
                    throw new BadRequestException("გაწვევის თარიღი აუცილებელია!");
                }
                if (personnel.EnlistmentDate > DateTime.Today || personnel.EnlistmentDate < personnel.DateOfBirth)
                {
                    throw new BadRequestException("გაწვევის თარიღი არასწორია!");
                }
                

            return personnel;

        }
    }
}
