using GymManagementSystem.Entities.Enums;

namespace GymManagementSystem.Entities
{
    public class Member : GymUser
    {
        //CreatedAt ===> JoinDate
        public string? Photo { get; set; }
        public ICollection<Membership> Plans { get; set; }
    }
}
