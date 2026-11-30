namespace Edzoterem.Controllers.Dtos
{
    public class NewLessonDto
    {
        public string Name { get; set; } = null!;

        public string Trainer { get; set; } = null!;

        public int DurationMinutes { get; set; }

        public int Level { get; set; }
    }
}
