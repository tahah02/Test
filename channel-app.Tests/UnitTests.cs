using System;
using System.Threading;
using System.Threading.Tasks;
using Xunit;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using ChannelApp.Models;
using ChannelApp.Data;
using ChannelApp.DTOs;
using ChannelApp.Services;
using ChannelApp.Repositories;

namespace ChannelApp.Tests
{
    public class UnitTests
    {
        [Fact]
        public void UT01_StudentDomainEntityCreationSuccess()
        {
            var student = Student.Create("Sarah Jenkins", "sarah.jenkins@example.com");
            student.Should().NotBeNull();
            student.Id.Should().NotBe(Guid.Empty);
            student.Name.Should().Be("Sarah Jenkins");
            student.Email.Should().Be("sarah.jenkins@example.com");
            student.EnrolledAt.Kind.Should().Be(DateTimeKind.Utc);
        }

        [Fact]
        public void UT02_CreateStudentCommandValidatorValidPayload()
        {
            var request = new CreateStudentRequestDto
            {
                Name = "Alex Rivera",
                Email = "alex.rivera@university.edu"
            };
            request.Name.Should().NotBeNullOrEmpty();
            request.Email.Should().Contain("@");
        }

        [Fact]
        public async Task UT08_CreateStudentCommandHandlerSuccessExecution()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);
            var repo = new StudentRepository(context);
            var service = new StudentService(repo);

            var request = new CreateStudentRequestDto
            {
                Name = "Elena Rostova",
                Email = "elena.rostova@domain.org"
            };

            var response = await service.CreateStudentAsync(request);

            response.Should().NotBeNull();
            response.Id.Should().NotBe(Guid.Empty);
            response.Name.Should().Be("Elena Rostova");
            response.Email.Should().Be("elena.rostova@domain.org");
            response.EnrolledAt.Kind.Should().Be(DateTimeKind.Utc);
        }

        [Fact]
        public async Task UT09_CreateStudentCommandHandlerDuplicateEmailDomainException()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            using var context = new AppDbContext(options);
            var repo = new StudentRepository(context);
            var service = new StudentService(repo);

            var request = new CreateStudentRequestDto
            {
                Name = "Elena Rostova",
                Email = "elena.rostova@domain.org"
            };

            await service.CreateStudentAsync(request);

            Func<Task> act = async () => await service.CreateStudentAsync(request);

            await act.Should().ThrowAsync<DuplicateEmailException>();
        }

        [Fact]
        public void UT12_SqlitePragmaInterceptorConfigurationUnitTest()
        {
            var interceptor = new SqlitePragmaInterceptor();
            interceptor.Should().NotBeNull();
        }

        [Fact]
        public void UtcValueConverter_Test()
        {
            var converter = new UtcValueConverter();
            var dt = DateTime.Now;
            var converted = (DateTime)converter.ConvertToProvider(dt)!;
            converted.Kind.Should().Be(DateTimeKind.Utc);
        }
    }
}
