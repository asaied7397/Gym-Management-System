namespace GymManagementSystem.Web.ViewModels;

public class MemberDetailsViewModel : MemberCardViewModel
{
    public string Address { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty;
    public string MembershipStartDate { get; set; } = string.Empty;
    public string MembershipEndDate { get; set; } = string.Empty;
    public string MembershipStatus { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
}