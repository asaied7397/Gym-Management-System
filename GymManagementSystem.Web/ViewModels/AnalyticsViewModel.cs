namespace GymManagementSystem.Web.ViewModels
{
    public class AnalyticsViewModel
    {
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int TotalTrainers { get; set; }
        public int TotalActivePlans { get; set; }
        public int UpcomingSessions { get; set; }
        public int OnGoingSessions { get; set; }
        public int CompletedSessions { get; set; }
        public int TotalSessions => CompletedSessions + OnGoingSessions + UpcomingSessions;
        public decimal ActiveMembersPercentage => TotalMembers > 0 ? (decimal)ActiveMembers / TotalMembers * 100 : 0;
    }
}