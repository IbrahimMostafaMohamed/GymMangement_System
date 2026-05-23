using GymMangementDAL.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementDAL.Entities
{
    public class Trainer : GymUser
    {
        public Specialties Specialties { get; set; }

        // HireDate == CreatedAt Of BaseEntity

        public ICollection<Session>? Sessions { get; set; }

    }
}
