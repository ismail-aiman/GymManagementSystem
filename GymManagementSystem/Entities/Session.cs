namespace GymManagementSystem.Entities
{
    public class Session : BaseEntity<int>
    {
        public string Discription { get; set; }
        public int Capacity { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int TrainerId { get; set; }
        public Trainer Trainer { get; set; }

    }
}
