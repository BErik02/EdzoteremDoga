using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Edzoterem.Controllers;
using Edzoterem.Models;
using Edzoterem.Controllers.Dtos;
using MySqlX.XDevAPI.Common;
namespace Edzoterem.Controllers
{
    [Route("/lessons")]
    [ApiController]
    public class LessonsController : ControllerBase
    {
        private readonly GymdbContext _context;

        public LessonsController(GymdbContext context)
        {
            _context = context;
        }

        [HttpPost("NewLesson")]
        public async Task<IActionResult> NewLesson([FromBody] NewLessonDto dto)
        {
            try
            {
                var NewLesson = new Lesson
                {
                    Id = Guid.NewGuid(),
                    Name = dto.Name,
                    Trainer = dto.Trainer,
                    DurationMinutes = dto.DurationMinutes,
                    Level = dto.Level,
                    RegTime = DateTime.Now
                };
                _context.Lessons.Add(NewLesson);
                await _context.SaveChangesAsync();
                return StatusCode(201, "Uj ora sikeresen felvéve.");
            }
            catch
            {
                return StatusCode(401,"Sikertelen Óra Felvitel.");
            }
        }
        [HttpGet("allLesson")]
        public async Task<IActionResult> allLesson()
        {
            try
            {
                var Lessons = await _context.Lessons.ToListAsync();
                if (Lessons.Count==0)
                {
                   return StatusCode(404, "Nincsenek Órák Felvéve.");
                }
               return StatusCode(201, new { massage = "Sikeres Lekérdezés.", result = Lessons });
            }
            catch
            {
               return StatusCode(400, "Hiba a lekérésben.");
            }
        }
        [HttpGet("GetById")]
        public async Task<IActionResult> GetById([FromQuery] Guid id)
        {
            try
            {
                var Idlesson = await _context.Lessons.FirstOrDefaultAsync(a=>a.Id==id);
                if(Idlesson == null)
                {
                    return StatusCode(404, "Nincs ilyen id val Óra a rendszerben.");
                }
                return StatusCode(201, new { massage = "Sikeres Lekérdezés.", result = Idlesson });
            }
            catch
            {
                return StatusCode(400,"Hiba a lekerdezésben.");
            }
        }
        [HttpPut("UpdateLesson")]

        public async Task<IActionResult> UpdateLesson([FromQuery] Guid id,UpdateDto dto)
        {
            try
            {
                var lesson = await _context.Lessons.FirstOrDefaultAsync(a => a.Id == id);
                if (lesson == null)
                {
                    StatusCode(404, "Nincs ilyen id val ora.");
                }
                lesson.Name = dto.Name;
                lesson.Trainer = dto.Trainer;
                lesson.DurationMinutes = dto.DurationMinutes;
                lesson.Level = dto.Level;

                await _context.SaveChangesAsync();

                return StatusCode(201,new {massage="Sikeres Update az Oran.", result=lesson});
            }
            catch
            {
                return StatusCode(400,"Hiba a frissitesben.");
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromQuery] Guid id)
        {
            try
            {
                var RLesson = await _context.Lessons.FirstOrDefaultAsync(a => a.Id == id);
                if (RLesson == null)
                {
                    return StatusCode(404, "Nincs ilyen id val Óra a rendszerben.");
                }
                _context.Lessons.Remove(RLesson);
                await _context.SaveChangesAsync();
                return StatusCode(201, new { massage = "Sikeresen torolte ezt az orat: ", result = RLesson });
            }
            catch
            {
                return StatusCode(400, "Hiba a törlés közben.");
            }
        }
    }
}
