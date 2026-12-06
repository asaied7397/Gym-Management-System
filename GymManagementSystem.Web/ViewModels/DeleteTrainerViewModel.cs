namespace GymManagementSystem.Web.ViewModels;

public class DeleteTrainerViewModel
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Specialties { get; set; } = string.Empty;

    public bool HasSessions { get; set; }
}