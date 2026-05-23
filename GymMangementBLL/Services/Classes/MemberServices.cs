using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.MemberViewModels;
using GymMangementDAL.Data.Contexts;
using GymMangementDAL.Entities;
using GymMangementDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementBLL.Services.Classes
{
    public class MemberServices : IMemberService 
    {
        private readonly IUnitOfWork _unitOfWork;

        public MemberServices(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<IEnumerable<MemberViewModel>> GetAllMembersAsync()
        {
            var Members = await _unitOfWork.GetRepository<Member>().GetAllAsync();
            if (Members is null || !Members.Any()) return [];
            // Manual Mapping Member To MemberViewModel
            var MemberViewModels = Members.Select(M => new MemberViewModel
            {
                Id = M.Id,
                Name = M.Name,
                Email = M.Email,
                Phone = M.Phone,
                Photo = M.Photo,
                Gender = M.Gender.ToString()
            });
            return MemberViewModels;
        }

        public async Task<MemberViewModel?> GetMemberByIdAsync(int id)
        {
            var Member = await _unitOfWork.GetRepository<Member>().GetById(id);
            if (Member is null) return null;
            var MemberViewModel = new MemberViewModel()
            {
                Id = Member.Id,
                Name = Member.Name,
                Email = Member.Email,
                Address = $"{Member.Address.BuildingNumber} - {Member.Address.Street} - {Member.Address.City}",
                Phone = Member.Phone,
                Photo = Member.Photo,
                Gender = Member.Gender.ToString(),
                DateOfBirth = Member.DateOfBirth.ToShortDateString(),

                //MemberShipStartDate = Member.MemberShipStartDate.ToString("yyyy-MM-dd"),

            };
            var ActiveMemberShip = (await _unitOfWork.GetRepository<MemberShip>().GetAllAsync(M => M.MemberId == Member.Id && M.Status == "Active")
                                                        ).FirstOrDefault();
            if (ActiveMemberShip is not null)
            {
                MemberViewModel.MemberShipStartDate = ActiveMemberShip.CreatedAt.ToShortDateString();
                MemberViewModel.MemberShipEndDate = ActiveMemberShip.EndDate.ToShortDateString();
                var Plan = await _unitOfWork.GetRepository<Plan>().GetById(ActiveMemberShip.PlanId);
                if (Plan is not null)
                    MemberViewModel.PlanName = Plan.Name;
            }
            return MemberViewModel;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel createdMember)
        {
            try
            {
                // Check If The Email Exists
                // Check If The Phone Exists
                if (await IsEmailExists(createdMember.Email) || await IsPhoneExists(createdMember.Phone))
                    return false;
                //If Any Of Them Exists Return False
                //Else Create The Member And Return True if Created Successfully
                var member = new Member
                {
                    Photo = createdMember.PhotoFile,
                    Name = createdMember.Name,
                    Email = createdMember.Email,
                    Phone = createdMember.Phone,
                    Gender = createdMember.Gender,
                    DateOfBirth = createdMember.DateOfBirth,
                    Address = new Address
                    {
                        BuildingNumber = createdMember.BuildingNumber,
                        Street = createdMember.Street,
                        City = createdMember.City
                    },
                    HealthRecord = new HealthRecord
                    {
                        Height = createdMember.HealthRecordViewModel.Height,
                        Weight = createdMember.HealthRecordViewModel.Weight,
                        Note = createdMember.HealthRecordViewModel.Note,
                        BloodType = createdMember.HealthRecordViewModel.BloodType
                    }
                };
                await _unitOfWork.GetRepository<Member>().Add(member);
                return await _unitOfWork.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error: {ex.Message}");
                if (ex.InnerException != null)
                    System.Diagnostics.Debug.WriteLine($"Inner: {ex.InnerException.Message}");

                return false;
            }

        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordDetailsByIdAsync(int id)
        {
            var MemberHealthRecord = await _unitOfWork.GetRepository<Member>().GetById(id);
            if (MemberHealthRecord is null) return null;

            return new HealthRecordViewModel
            {
                Height = MemberHealthRecord.HealthRecord.Height,
                Weight = MemberHealthRecord.HealthRecord.Weight,
                BloodType = MemberHealthRecord.HealthRecord.BloodType,
                Note = MemberHealthRecord.HealthRecord.Note
            };

        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateByIdAsync(int id)
        {
            var member = await _unitOfWork.GetRepository<Member>().GetById(id);
            if (member is null) return null;

            return new MemberToUpdateViewModel
            {
                Name = member.Name,
                Email = member.Email,
                Phone = member.Phone,
                Photo = member.Photo!,
                BuildingNumber = member.Address.BuildingNumber,
                Street = member.Address.Street,
                City = member.Address.City,
            };
        }

        public async Task<bool> UpdateMemberDetails(int id, MemberToUpdateViewModel UpdatedMember)
        {
            try
            {
                // Check If The Email Exists
                // Check If The Phone Exists
                var emailExists = await _unitOfWork.GetRepository<Member>()
                    .GetAllAsync(M => M.Email == UpdatedMember.Email && M.Id != id);
                var phoneExists = await _unitOfWork.GetRepository<Member>()
                    .GetAllAsync(M => M.Phone == UpdatedMember.Phone && M.Id != id);

                if (emailExists.Any() || phoneExists.Any())
                    return false; 

                var member = await _unitOfWork.GetRepository<Member>().GetById(id);
                if (member is null) return false;

                member.Email = UpdatedMember.Email;
                member.Phone = UpdatedMember.Phone;
                member.Address.BuildingNumber = UpdatedMember.BuildingNumber;
                member.Address.Street = UpdatedMember.Street;
                member.Address.City = UpdatedMember.City;
                member.UpdatedAt = DateTime.Now;
                await _unitOfWork.GetRepository<Member>().Update(member);
                return await _unitOfWork.SaveChangesAsync() > 0;
            }
            catch
            {
                return false;
            }


        }

        public async Task<bool> RemoveMemberAsync(int MemberId)
        {
            var MemberRepo = _unitOfWork.GetRepository<Member>();

            var Member = await MemberRepo.GetById(MemberId);
            if (Member is null) return false;

            var SessionsIds = (await _unitOfWork.GetRepository<MemberSession>()
                .GetAllAsync(X => X.MemberId == MemberId)).Select(X =>X.SessionId);

            var HasFeatureSessions = (await _unitOfWork.GetRepository<Session>()
                .GetAllAsync(X => SessionsIds.Contains(X.Id) && X.StartDate > DateTime.Now)).Any();

            if (HasFeatureSessions) return false;

            var MemberShips = await _unitOfWork.GetRepository<MemberShip>().GetAllAsync(X => X.MemberId == MemberId);
            try
            {
                if (MemberShips.Any())
                    foreach (var memberShip in MemberShips)
                        await _unitOfWork.GetRepository<MemberShip>().Delete(memberShip);

                await MemberRepo.Delete(Member);
                return await _unitOfWork.SaveChangesAsync() > 0;
            }
            catch(Exception)
            {
                //throw new Exception($"Error: {ex.Message} \n Inner: {ex.InnerException?.Message}");
                return false;
            }


        }
        
        


        #region Helper Methods
        private async Task<bool> IsEmailExists(string email)
        {
            return (await _unitOfWork.GetRepository<Member>().GetAllAsync(M => M.Email == email)).Any();
        }
        private async Task<bool> IsPhoneExists(string phone)
        {
            return (await _unitOfWork.GetRepository<Member>().GetAllAsync(M => M.Phone == phone)).Any();
        }
        #endregion
    }
}
