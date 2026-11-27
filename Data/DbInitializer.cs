using ChannelApp.Models;

namespace ChannelApp.Data
{
    public static class DbInitializer
    {
        public static void Initialize(AppDbContext context)
        {
            if (context.Students.Any())
            {
                return;
            }

            var students = new[]
            {
                Student.Create("Sarah Jenkins", "sarah.jenkins@example.com"),
                Student.Create("Alex Rivera", "alex.rivera@university.edu"),
                Student.Create("Muhammad Bilal", "muhammad.bilal@domain.org")
            };

            context.Students.AddRange(students);
            context.SaveChanges();
        }
    }
}
