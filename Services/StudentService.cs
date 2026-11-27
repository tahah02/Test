using ChannelApp.DTOs;
using ChannelApp.Models;
using ChannelApp.Repositories;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace ChannelApp.Services
{
    public class DuplicateEmailException : Exception
    {
        public DuplicateEmailException(string email) 
            : base($"A student with email '{email}' already exists.") { }
    }

    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _repository;

        public StudentService(IStudentRepository repository)
        {
            _repository = repository;
        }

        public async Task<StudentResponseDto> CreateStudentAsync(CreateStudentRequestDto request, CancellationToken cancellationToken = default)
        {
            var normalizedEmail = request.Email.Trim();
            var existing = await _repository.GetByEmailAsync(normalizedEmail, cancellationToken);
            if (existing != null)
            {
                throw new DuplicateEmailException(normalizedEmail);
            }

            var student = Student.Create(request.Name.Trim(), normalizedEmail);
            await _repository.AddAsync(student, cancellationToken);
            await _repository.SaveChangesAsync(cancellationToken);

            return new StudentResponseDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                EnrolledAt = student.EnrolledAt
            };
        }

        public async Task<StudentResponseDto?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var student = await _repository.GetByIdAsync(id, cancellationToken);
            if (student == null) return null;

            return new StudentResponseDto
            {
                Id = student.Id,
                Name = student.Name,
                Email = student.Email,
                EnrolledAt = student.EnrolledAt
            };
        }
    }
}
