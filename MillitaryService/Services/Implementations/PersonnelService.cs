using MillitaryService.DTOs;
using MillitaryService.Helpers.Interfaces;
using MillitaryService.Models;
using MillitaryService.Repositories.Interfaces;
using MillitaryService.Services.Interfaces;
using static Org.BouncyCastle.Asn1.Cmp.Challenge;

namespace MillitaryService.Services.Implementations
{
    public class PersonnelService: IPersonnelService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPersonnelHelper _personnelHelper;
        
        public PersonnelService(IUnitOfWork unitOfWork, IPersonnelHelper personnelHelper)
        {
            this._unitOfWork = unitOfWork;
            this._personnelHelper = personnelHelper;
        }

        public async Task<GetPersonelsDto>GetPersonnels(string? search, int page)
        {
                int pageSize = 15;

            if (page < 1)
                page = 1;

            var (Items, Count) = await _unitOfWork.PersonnelRepository
                    .GetPersonnels(search, page, pageSize);
                return new GetPersonelsDto
                {
                    Personnels = Items,
                    totalPages = (int)Math.Ceiling(Count / (double)pageSize),
                    count= Count
                };
        }


        public async Task<Personnel> PersonnelProfile(int PersonnelId)
        {
 
         return await this._unitOfWork.PersonnelRepository.GetByIdAsync(PersonnelId)
                ?? throw new NotFoundException("პერსონალი ვერ მოიძებნა");
            
        }


        public async Task<bool> PersonnelRegister(PersonnelDto personnelDto)
        {
                var personelHelper = await this._personnelHelper.PersonnelValidate(personnelDto);

                var findPersonByEmail= await this._unitOfWork.PersonnelRepository.ExistsByEmailAsync(personelHelper.Email);
                if (findPersonByEmail)
                {
                    throw new ConflictException("მსგავსი მეილით ექაუნთი უკვე არსებობს");
                }

                var findPersonByPersonNumber = await this._unitOfWork.PersonnelRepository.ExistsByPersNumberAsync(personelHelper.PersonalNumber);

                if (findPersonByPersonNumber)
                {
                    throw new ConflictException("მსგავსი პირადი ნომრით ექაუნთი უკვე არსებობს");
                }

                var personnel = new Personnel {
                Name= personelHelper.Name,
                Surname=personelHelper.Surname,
                Email=personelHelper.Email,
                PersonalNumber= personelHelper.PersonalNumber,
                DateOfBirth= personelHelper.DateOfBirth,
                RankId= personelHelper.RankId,
                PhoneNumber= personelHelper.PhoneNumber,
                EnlistmentDate= personelHelper.EnlistmentDate,
                IsActive =true
                };

                await this._unitOfWork.PersonnelRepository.AddAsync(personnel);
                await this._unitOfWork.SaveChangesAsync();
                return true;

        }

        public async Task<bool> PersonnelUpdate(PersonnelDto personnelDto, int personnelId)
        {
            var findPersonById = await this._unitOfWork.PersonnelRepository.GetByIdAsync(personnelId);
            if (findPersonById == null)
            {
                throw new NotFoundException("პირი ვერ მოიძებნა");
            }

            var personelHelper = await this._personnelHelper.PersonnelValidate(personnelDto);

            if (await this._unitOfWork.PersonnelRepository.ExistsByEmailExceptAsync(personelHelper.Email, personnelId))
            {
                throw new ConflictException("ამ ელ-ფოსტით პირი უკვე არსებობს");
            }

            if (await this._unitOfWork.PersonnelRepository.ExistsByPersNumberExceptAsync(personelHelper.PersonalNumber, personnelId))
            {
                throw new ConflictException("ამ პირადი ნომრით პირი უკვე არსებობს");
            }

            findPersonById.Name = personelHelper.Name;
            findPersonById.Surname = personelHelper.Surname;
            findPersonById.Email = personelHelper.Email;
            findPersonById.PersonalNumber = personelHelper.PersonalNumber;
            findPersonById.DateOfBirth = personelHelper.DateOfBirth;
            findPersonById.RankId = personelHelper.RankId;
            findPersonById.PhoneNumber = personelHelper.PhoneNumber;
            findPersonById.EnlistmentDate = personelHelper.EnlistmentDate;
            findPersonById.IsActive = true;

            //this._unitOfWork.PersonnelRepository.UpdateAsync(findPersonById);
                await this._unitOfWork.SaveChangesAsync();
                return true;

        }

        public async Task<bool> PersonnelRemove(int personnelId)
        {
                var personnel = await this._unitOfWork.PersonnelRepository.GetByIdAsync(personnelId)
                   ?? throw new NotFoundException("პერსონალი ვერ მოიძებნა");

            personnel.IsActive = false;

            await this._unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}
