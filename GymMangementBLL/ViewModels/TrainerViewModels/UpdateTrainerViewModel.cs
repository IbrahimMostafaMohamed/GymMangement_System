using GymMangementDAL.Entities.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementBLL.ViewModels.TrainerViewModels
{
    public class UpdateTrainerViewModel
    {
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public Specialties Specialties { get; set; }
        public int BuildingNumber { get; set; }
        public string Street { get; set; } = null!;
        public string City { get; set; } = null!;
    }
}
