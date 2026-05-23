using GymMangementDAL.Entities;
using System.Text;
using System.Threading.Tasks;

namespace GymMangementDAL.Repositories.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity , new()
    {
        Task<IEnumerable<T>> GetAllAsync(Func<T, bool>? Condition = null);

        Task<T?> GetById(int Id);

        Task Add(T entity);

        Task Update(T entity);

        Task Delete(T entity);


    }
}
