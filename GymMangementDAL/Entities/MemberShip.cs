using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementDAL.Entities
{
    public class MemberShip : BaseEntity  
    {
        [ForeignKey(nameof(Member))]
        public int MemberId { get; set; }
        public Member Member { get; set; } = null!;

        [ForeignKey(nameof(Plan))]
        public int PlanId { get; set; }
        public Plan Plan { get; set; } = null!;
        //public DateTime StartDate { get; set; }
        // StartDate = createdAt
        public DateTime EndDate { get; set; }
        public string Status
        {
            get
            {
                if (EndDate < DateTime.Now) return "Expired";
                else return "Active";
            }
        }

    }
}
