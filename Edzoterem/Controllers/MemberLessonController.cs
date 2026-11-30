using Edzoterem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Edzoterem.Controllers
{
    [Route("memberlesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext context;

        public MemberLessonController(GymdbContext context)
        {
            this.context = context;
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson([FromBody] MemberLessonDto dto)
        {
            try
            {
                var member = await context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.Id == dto.MemberId);
                var lesson = await context.Lessons
                    .FirstOrDefaultAsync(l => l.Id == dto.LessonId);

                if (member == null || lesson == null)
                {
                    return StatusCode(404, "Hibás azonosító.");
                }

                if (member.Lessons.Any(l => l.Id == dto.LessonId))
                {
                    return StatusCode(409, "Ez az összerendelés már létezik.");
                }

                member.Lessons.Add(lesson);
                await context.SaveChangesAsync();

                return StatusCode(201, "Az osszerendeles sikeres.");
            }
            catch
            {
                return StatusCode(400, "Hibás Kérés");
            }
        }

        [HttpDelete("deleteLesson")]
        public async Task<IActionResult> DeleteLesson([FromBody] MemberLessonDto dto)
        {
            try
            {


                var member = await context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.Id == dto.MemberId);
                var lesson = await context.Lessons
                    .FirstOrDefaultAsync(l => l.Id == dto.LessonId);

                if (member == null || lesson == null)
                {
                    return StatusCode(404, "Hibás azonosító.");
                }

                if (!member.Lessons.Any(l => l.Id == dto.LessonId))
                {
                    return StatusCode(409, "Ez az összerendelés nem létezik.");
                }

                member.Lessons.Remove(lesson);
                await context.SaveChangesAsync();

                return StatusCode(201, "Az összerendelés törlése sikeres.");
            }
            catch
            {
                return StatusCode(400, "Hibás Kérés");
            }
        }

        [HttpGet("allMembersAllLessons")]
        public async Task<IActionResult> AllMembersAllLessons()
        {
            try
            {
                var members = await context.Members
                    .Include(m => m.Lessons)
                    .ToListAsync();

                var result = members.Select(member => new
                {
                    member.Id,
                    member.Name,
                    member.Email,
                    member.City,
                    member.BirthYear,
                    member.RegTime,
                    Lessons = member.Lessons.Select(lesson => new
                    {
                        lesson.Id,
                        lesson.Name,
                        lesson.Trainer,
                        lesson.DurationMinutes,
                        lesson.Level,
                        lesson.RegTime
                    })
                });

                return StatusCode(201,result);
            }
            catch
            {
                return StatusCode(400, "Hibás Kérés");
            }
        }

        [HttpGet("memberAndLessons")]
        public async Task<IActionResult> MemberAndLessons([FromQuery] Guid id)
        {
            try
            {
                var member = await context.Members
                    .Include(m => m.Lessons)
                    .FirstOrDefaultAsync(m => m.Id == id);

                if (member == null)
                {
                    return StatusCode(404, "Nincs ilyen tag.");
                }

                var result = new
                {
                    Member = new
                    {
                        member.Id,
                        member.Name,
                        member.Email,
                        member.City,
                        member.BirthYear,
                        member.RegTime
                    },
                    Lessons = member.Lessons.Select(lesson => new
                    {
                        lesson.Id,
                        lesson.Name,
                        lesson.Trainer,
                        lesson.DurationMinutes,
                        lesson.Level,
                        lesson.RegTime
                    })
                };

                return StatusCode(201, result);
            }
            catch
            {
                return StatusCode(400, "Hibás Kérés");
            }
        }
    }
}
