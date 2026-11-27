using ChannelApp.DTOs;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ChannelApp.Services
{
    public interface IStudentService
    {
        Task<StudentResponseDto> CreateStudentAsync(CreateStudentRequestDto request, CancellationToken cancellationToken = default);
        Task<StudentResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
