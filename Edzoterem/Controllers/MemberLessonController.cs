using Edzoterem.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Edzoterem.Controllers
{
    [Route("/memberLesson")]
    [ApiController]
    public class MemberLessonController : ControllerBase
    {
        private readonly GymdbContext context;

        public MemberLessonController(GymdbContext context)
        {
            this.context = context;
        }

        [HttpPost("assignLesson")]
        public async Task<IActionResult> AssignLesson()
        {
            
        }
    }
}
