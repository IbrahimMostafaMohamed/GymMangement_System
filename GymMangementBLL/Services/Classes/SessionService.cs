using AutoMapper;
using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GymMangementBLL.Services.Interfaces;
using GymMangementBLL.ViewModels.SessionViewModels;
using GymMangementDAL.Entities;
using GymMangementDAL.Repositories.Classes;
using GymMangementDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementBLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var sessions = _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategory();
            if (!sessions.Any()) return [];
            //return sessions.Select(s => new SessionViewModel
            //{
            //Id = s.Id,
            //Description = s.Description,
            //StartDate = s.StartDate,
            //EndDate = s.EndDate,
            //Capacity = s.Capacity,
            //TrainerName = s.Trainer.Name,
            //CategoryName = s.SessionCategory.CategoryName,
            //AvilableSlots = s.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(s.Id)

            //});
            var MappedSessions = _mapper.Map<IEnumerable<Session>, IEnumerable<SessionViewModel>>(sessions);
            foreach (var session in MappedSessions)
            {
                session.AvilableSlots = session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id);
            }
            return MappedSessions;
        }

        public SessionViewModel? GetSessionById(int sessionId)
        {
            var Session = _unitOfWork.SessionRepository.GetSessionWithTrainerAndCategory(sessionId);
            if (Session == null) return null;

            var MappedSession = _mapper.Map<Session, SessionViewModel>(Session);
            MappedSession.AvilableSlots = Session.Capacity - _unitOfWork.SessionRepository.GetCountOfBookedSlots(Session.Id);

            return MappedSession;
        }
       
        public async Task<UpdateSessionViewModel?> GetSessionToUpdate(int sessionId)
        {
            var session = await _unitOfWork.SessionRepository.GetById(sessionId);
            if (!IsSessionAvilableForUpdating(session!)) return null;
            return _mapper.Map<UpdateSessionViewModel>(session);
        }

        public async Task<bool> UpdateSession(UpdateSessionViewModel UpdatedSession, int sessionId)
        {
            try
            {
                var Session = await _unitOfWork.SessionRepository.GetById(sessionId);
                if (!IsSessionAvilableForUpdating(Session!)) return false;
                if (!IsTrainerExist(UpdatedSession.TrainerId)) return false;
                if (!IsDateTimeValid(UpdatedSession.StartDate, UpdatedSession.EndDate)) return false;
                _mapper.Map(UpdatedSession, Session);

                Session!.UpdatedAt = DateTime.Now;
                await _unitOfWork.SessionRepository.Update(Session);
                return await _unitOfWork.SaveChangesAsync() > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Update Session Failed{ex}");
                return false;
            }
        }


        public async Task<bool> RemoveSession(int sessionId)
        {
            try
            {
                var Session = await _unitOfWork.SessionRepository.GetById(sessionId);
                if (!IsSessionAvilableForRemoving(Session!)) return false;

                await _unitOfWork.SessionRepository.Delete(Session!);
                return await _unitOfWork.SaveChangesAsync() > 0;

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Remove Session Failed{ex}");
                return false;
            }
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetAllTrainersForDropDown()
        {
            var trainers = await _unitOfWork.GetRepository<Trainer>().GetAllAsync();

            return trainers.Select(T => new TrainerSelectViewModel
            {
                Id = T.Id,
                Name = T.Name
            });
        }

        public async Task<IEnumerable<CategorySelectViewModel>> GetAllCategoriesForDropDown()
        {
            var categories = await _unitOfWork.GetRepository<Category>().GetAllAsync();

            return categories.Select(C => new CategorySelectViewModel
            {
                Id = C.Id,
                Name = C.CategoryName
            });
        }

        public async Task<bool> CreateSession(CreateSessionViewModel CreatedSession)
        {
            try
            {
                if (!IsTrainerExist(CreatedSession.TrainerId)) return false;
                if (!IsCategoryExist(CreatedSession.CategoryId)) return false;
                if (!IsDateTimeValid(CreatedSession.StartDate, CreatedSession.EndDate)) return false;
                if (CreatedSession.Capacity > 25 || CreatedSession.Capacity < 0) return false;
                var SessionEntity = _mapper.Map<Session>(CreatedSession);
                await _unitOfWork.GetRepository<Session>().Add(SessionEntity);
                return await _unitOfWork.SaveChangesAsync() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Create Session Failed {ex}");
                return false;
            }
        }

        #region Helper Methods
        private bool IsTrainerExist(int TrainerId)
        {
            return _unitOfWork.GetRepository<Trainer>().GetById(TrainerId) is not null;
        }
        private bool IsCategoryExist(int CategoryId)
        {
            return _unitOfWork.GetRepository<Category>().GetById(CategoryId) is not null;
        }
        private bool IsDateTimeValid(DateTime StartDate, DateTime EndDate)
        {
            return StartDate < EndDate && DateTime.Now < StartDate;
        }
        private bool IsSessionAvilableForUpdating(Session session)
        {
            if (session == null) return false;
            if (session.EndDate < DateTime.Now) return false;
            if (session.StartDate <= DateTime.Now) return false;
            var HasActiveBooking = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;
            if (HasActiveBooking) return false;
            return true;
        }
        private bool IsSessionAvilableForRemoving(Session session)
        {
            if (session == null) return false;
            if (session.StartDate < DateTime.Now) return false;
            if (session.StartDate <= DateTime.Now && session.EndDate > DateTime.Now) return false;
            var HasActiveBooking = _unitOfWork.SessionRepository.GetCountOfBookedSlots(session.Id) > 0;
            if (HasActiveBooking) return false;
            return true;
        }



        #endregion



    }
}
