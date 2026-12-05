using Gym_Project.Entities.Enums;

namespace Gym_Project.Entities
{
    public class Trainer : GymUser
    {
        public Specialities Specailty { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;
    }
}
