using Gym_Project.Entities;
using System.Linq.Expressions;

namespace Gym_Project.Reposotries.Interfaces
{
    public interface ITrainerRepository
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<Trainer?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<int> AddAsync(Trainer entity, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> DeleteAsync(Trainer entity, CancellationToken ct = default);
        Task<bool> CheckEmailPhoneAsync(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default);
        Task<Trainer?> GetFirstOrDefault(Expression<Func<Trainer, bool>> exp, CancellationToken ct = default);
    }
}