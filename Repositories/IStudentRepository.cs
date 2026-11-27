using ChannelApp.Models;
using System.Threading;
using System.Threading.Tasks;

namespace ChannelApp.Repositories
{
    public interface IStudentRepository
    {
        Task<Student?> GetByEmailAsync(string email, CancellationToken cancellationToken = default);
        Task<Student?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task AddAsync(Student student, CancellationToken cancellationToken = default);
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}
