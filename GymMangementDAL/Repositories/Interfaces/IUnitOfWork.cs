using GymMangementDAL.Entities;


namespace GymMangementDAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        public ISessionRepository SessionRepository { get; }
        IGenericRepository<T> GetRepository<T>() where T : BaseEntity, new();
        Task<int> SaveChangesAsync();
    }
}
