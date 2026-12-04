using GymManagementSystem.Data.ComplexTypes;
using GymManagementSystem.Data.Enums;

namespace GymManagementSystem.Data.Entities;

public class Trainer : GymUser
{
    public DateTime HireDate { get; set; }
    public Specialties Specialties { get; set; }
    public Address Address { get; set; } = new();
    public ICollection<Session> Sessions { get; set; }
        = new List<Session>();
}