using Gym_Project.Entities;
using System.Linq.Expressions;

namespace Gym_Project.Reposotries.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership , bool>> expression , CancellationToken ct = default);
       
    }
}
