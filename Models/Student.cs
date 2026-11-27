using System;

namespace ChannelApp.Models
{
    public class Student
    {
        public Guid Id { get; private set; }
        public string Name { get; private set; } = null!;
        public string Email { get; private set; } = null!;
        public DateTime EnrolledAt { get; private set; }

        private Student() { }

        public static Student Create(string name, string email)
        {
            return new Student
            {
                Id = Guid.NewGuid(),
                Name = name,
                Email = email,
                EnrolledAt = DateTime.UtcNow
            };
        }
    }
}
