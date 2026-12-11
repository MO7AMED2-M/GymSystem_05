using GymSystem_01.Entities.Enums;

namespace GymSystem_01.Entities
{
    public class Trainer : GymUser
    {
        public Specialties Specailty { get; set; }
        public ICollection<Session> Sessions { get; set; } = default!;

    }
}
