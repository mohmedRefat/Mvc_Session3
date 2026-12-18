namespace GymApp.Models
{
    public class Membership
    {
        public int MemberId { get; set; }
        public int PlanId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public string Status
        {
            get
            {
                if (StartDate > DateTime.Now)
                    return "Upcoming";
                if (EndDate < DateTime.Now)
                    return "Expired";
                return "Active";
            }
        }
    }
}
