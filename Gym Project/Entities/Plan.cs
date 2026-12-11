using System.Text.Json.Serialization;

namespace Gym_Project.Entities
{
    public class Plan : BaseEntity
    {
        public string Name { get; set; } = default!;
        public decimal Price { get; set; }
        public string Description { get; set; } = default!;
        public int DurationDays { get; set; }

        [JsonPropertyName("IsActive")]
        public bool IsActivity { get; set; }

        public ICollection<Membership> PlanSubscribtion { get; set; } = default!;
    }
}
