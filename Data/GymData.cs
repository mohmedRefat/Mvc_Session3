using GymApp.Enums;
using GymApp.Models;

namespace GymApp.Data
{
    public static class GymData
    {
        public static List<Member> Members = new List<Member>()
        {
            new Member() { Id = 1, Name = "Ahmed Hassan", Email = "ahmed@gym.com", Phone = "01012345678", DateOfBirth = new DateOnly(1999, 5, 12), Gender = Gender.Male, BuildingNumber = 12, City = "Damietta", Street = "Port Said Street" },
            new Member() { Id = 2, Name = "Mona Adel", Email = "mona@gym.com", Phone = "01123456789", DateOfBirth = new DateOnly(2001, 9, 3), Gender = Gender.Female, BuildingNumber = 4, City = "Cairo", Street = "Nasr Road" },
            new Member() { Id = 3, Name = "Omar Salem", Email = "omar@gym.com", Phone = "01234567890", DateOfBirth = new DateOnly(1997, 1, 22), Gender = Gender.Male, BuildingNumber = 30, City = "Mansoura", Street = "Gomhoria Street" },
        };

        public static List<Trainer> Trainers = new List<Trainer>()
        {
            new Trainer() { Id = 1, Name = "Khaled Ali", Email = "khaled@gym.com", Phone = "01011112222", DateOfBirth = new DateOnly(1992, 3, 8), Gender = Gender.Male, BuildingNumber = 7, City = "Damietta", Street = "Corniche", Specialties = Specialties.Crossfit, HireDate = DateTime.Today.AddYears(-2) },
            new Trainer() { Id = 2, Name = "Sara Nabil", Email = "sara@gym.com", Phone = "01522223333", DateOfBirth = new DateOnly(1995, 7, 19), Gender = Gender.Female, BuildingNumber = 15, City = "Cairo", Street = "Tahrir Street", Specialties = Specialties.Yoga, HireDate = DateTime.Today.AddYears(-1) },
        };

        public static List<Plan> Plans = new List<Plan>()
        {
            new Plan() { Id = 1, Name = "Monthly", Description = "Full gym access for one month", DurationDays = 30, Price = 500, IsActive = true },
            new Plan() { Id = 2, Name = "3 Months", Description = "Three months of gym access with group classes", DurationDays = 90, Price = 1300, IsActive = true },
            new Plan() { Id = 3, Name = "Yearly", Description = "A full year of gym access with one free coach session", DurationDays = 365, Price = 4500, IsActive = false },
        };

        public static List<Membership> Memberships = new List<Membership>()
        {
            new Membership() { MemberId = 1, PlanId = 1, StartDate = DateTime.Today.AddDays(-10), EndDate = DateTime.Today.AddDays(20) },
            new Membership() { MemberId = 2, PlanId = 2, StartDate = DateTime.Today.AddDays(-5), EndDate = DateTime.Today.AddDays(85) },
        };

        public static List<GymSession> Sessions = new List<GymSession>()
        {
            new GymSession() { Id = 1, Description = "Morning HIIT for beginners", TrainerId = 1, Capacity = 15, StartDate = DateTime.Today.AddDays(1).AddHours(9), EndDate = DateTime.Today.AddDays(1).AddHours(10) },
            new GymSession() { Id = 2, Description = "Evening yoga flow", TrainerId = 2, Capacity = 12, StartDate = DateTime.Today.AddDays(2).AddHours(18), EndDate = DateTime.Today.AddDays(2).AddHours(19) },
            new GymSession() { Id = 3, Description = "Boxing basics", TrainerId = 1, Capacity = 10, StartDate = DateTime.Today.AddDays(-3).AddHours(17), EndDate = DateTime.Today.AddDays(-3).AddHours(18) },
        };

        public static int NextId(IEnumerable<int> ids)
        {
            return ids.Any() ? ids.Max() + 1 : 1;
        }
    }
}
