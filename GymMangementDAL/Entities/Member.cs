using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace GymMangementDAL.Entities
{
    public class Member : GymUser
    {
        // JoinDate == CreatedAt Of BaseEntity
        public string Photo { get; set; } = null!;
        public HealthRecord HealthRecord { get; set; } = null!;

        public ICollection<MemberShip> MemberShips { get; set; } = null!;

        public ICollection<MemberSession> MemberSessions { get; set; } = null!;

    }
}
