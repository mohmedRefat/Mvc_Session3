namespace GymApp.Models
{
    public class GymSession
    {
        public int Id { get; set; }
        public string Description { get; set; } = string.Empty;
        public int TrainerId { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string Status
        {
            get
            {
                if (StartDate > DateTime.Now)
                    return "Upcoming";
                if (EndDate < DateTime.Now)
                    return "Completed";
                return "Ongoing";
            }
        }
    }
}
