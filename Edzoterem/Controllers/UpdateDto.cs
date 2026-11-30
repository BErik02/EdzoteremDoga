namespace Edzoterem.Controllers
{
    public class UpdateDto
    {
        public string Name { get; set; } = null!;

        public string Trainer { get; set; } = null!;

        public int DurationMinutes { get; set; }

        public int Level { get; set; }
    }
}
