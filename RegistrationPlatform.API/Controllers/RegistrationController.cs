using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegistrationPlatform.API.DTOModels;
using RegistrationPlatform.Data;


namespace RegistrationPlatform.API.Controllers
{
    public class RegistrationController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public RegistrationController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var registrations = await _context.Registrations
                .Include(r => r.Course)
                .Include(r => r.Business)
                .ToListAsync();

            return Ok(registrations);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="registrationDto"></param>
        /// <returns></returns>
        [HttpPost("create/registration")]
        public async Task<IActionResult> Post([FromBody] RegistrationDto registrationDto)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            var courseId = _context.Courses.FirstOrDefault(c => c.Name == registrationDto.CourseName)?.Id ?? 0;
            Core.EFModels.Registration registration = new Core.EFModels.Registration
            {
                CourseId = courseId,
                ScheduleId = _context.Schedules.FirstOrDefault(s => s.CourseId == courseId)?.Id ?? 0,
                BusinessId = _context.Businesses.FirstOrDefault(b => b.Name == registrationDto.BusinessName)?.Id ?? 0,
                StudentName = registrationDto.StudentName,
                ParentName = registrationDto.ParentName,
                Email = registrationDto.Email,
                PhoneNumber = registrationDto.PhoneNumber,
                Notes = registrationDto.Notes,
            };
            _context.Registrations.Add(registration);
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}
