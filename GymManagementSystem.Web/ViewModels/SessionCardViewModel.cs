namespace GymManagementSystem.Web.ViewModels
{
    public class SessionCardViewModel
    {
        public int Id { get; set; }
        public string Description { get; set; } = null!;
        public string TrainerName { get; set; } = null!;
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public TimeSpan Duration => EndDate - StartDate;

        public string Status
        {
            get
            {
                var now = DateTime.Now;

                if (now < StartDate)
                    return "Upcoming";

                if (now >= EndDate)
                    return "Completed";

                return "Ongoing";
            }
        }

        public string TimeRangeDisplay =>
            $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";
    }
}