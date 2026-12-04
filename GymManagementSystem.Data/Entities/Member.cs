using GymManagementSystem.Data.ComplexTypes;

namespace GymManagementSystem.Data.Entities;

public class Member : GymUser
{
    public string? Photo { get; set; }
    public Address Address { get; set; } = new();
    public ICollection<Membership> Memberships { get; set; }
        = new List<Membership>();
}