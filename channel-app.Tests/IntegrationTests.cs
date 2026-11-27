using System;
using System.Threading;
using System.Threading.Tasks;
using System.Net;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using Xunit;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;
using ChannelApp;
using ChannelApp.Models;
using ChannelApp.DTOs;

namespace ChannelApp.Tests
{
    public class IntegrationTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;

        public IntegrationTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task IT01_PostStudentSuccessCreation()
        {
            var client = _factory.CreateClient();
            var request = new CreateStudentRequestDto
            {
                Name = "Sarah Jenkins",
                Email = $"sarah.jenkins.{Guid.NewGuid()}@example.com"
            };

            var response = await client.PostAsJsonAsync("/api/v1/students", request);
            response.StatusCode.Should().Be(HttpStatusCode.Created);
            response.Headers.Location.Should().NotBeNull();

            var studentResponse = await response.Content.ReadFromJsonAsync<StudentResponseDto>();
            studentResponse.Should().NotBeNull();
            studentResponse!.Name.Should().Be(request.Name);
            studentResponse.Email.Should().Be(request.Email);
            studentResponse.EnrolledAt.Kind.Should().Be(DateTimeKind.Utc);
        }

        [Fact]
        public async Task IT03_PostStudentConflictDuplicateEmail()
        {
            var client = _factory.CreateClient();
            var uniqueEmail = $"duplicate.{Guid.NewGuid()}@example.com";
            var request = new CreateStudentRequestDto
            {
                Name = "Alex Rivera",
                Email = uniqueEmail
            };

            var response1 = await client.PostAsJsonAsync("/api/v1/students", request);
            response1.StatusCode.Should().Be(HttpStatusCode.Created);

            var response2 = await client.PostAsJsonAsync("/api/v1/students", request);
            response2.StatusCode.Should().Be(HttpStatusCode.Conflict);
        }

        [Fact]
        public async Task IT10_PublicAccessVerificationWithoutAuth()
        {
            var client = _factory.CreateClient();
            var request = new CreateStudentRequestDto
            {
                Name = "Muhammad Bilal",
                Email = $"muhammad.bilal.{Guid.NewGuid()}@example.com"
            };

            client.DefaultRequestHeaders.Authorization = null;
            var response = await client.PostAsJsonAsync("/api/v1/students", request);
            response.StatusCode.Should().Be(HttpStatusCode.Created);
        }
    }
}
