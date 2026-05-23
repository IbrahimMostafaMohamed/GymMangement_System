using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementDAL.Entities
{
    public class MemberSession : BaseEntity  
    {
        [ForeignKey(nameof(Member))]
        public int MemberId { get; set; }
        [ForeignKey(nameof(Session))]
        public int SessionId { get; set; }
        public Member Member { get; set; } = null!;
        public Session Session { get; set; } = null!;

        public bool IsAttended { get; set; }

        // BookingDate == CreatedAt Of BaseEntity


    }
}
