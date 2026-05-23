using GymMangementBLL.ViewModels.MemberViewModels;
using GymMangementDAL.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementBLL.Services.Interfaces
{
    public interface IMemberService 
    {
        // GetAll Members
        Task<IEnumerable<MemberViewModel>> GetAllMembersAsync();

        Task<bool> CreateMemberAsync(CreateMemberViewModel createdMember);

        Task<MemberViewModel?> GetMemberByIdAsync(int id);

        Task<HealthRecordViewModel?> GetMemberHealthRecordDetailsByIdAsync(int id);

        Task<MemberToUpdateViewModel?> GetMemberToUpdateByIdAsync(int id);
        
        Task<bool> UpdateMemberDetails(int  id, MemberToUpdateViewModel UpdatedMember);

        Task<bool> RemoveMemberAsync(int MemberId);



    }
}
