using Microsoft.AspNetCore.Mvc;
using RegistrationPlatform.API.DTOModels;
using RegistrationPlatform.Core.EFModels;
using RegistrationPlatform.Data;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace RegistrationPlatform.API.Controllers
{
    public class CourseController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public CourseController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpPost("course/create")]
        public async Task<IActionResult> CreateCourse([FromBody] CourseDto courseDto)
        {
            if (ModelState.IsValid && courseDto != null)
            {
                if (string.IsNullOrEmpty(courseDto.Name))
                {
                    return BadRequest("InvalidRequest");
                }
                // EF model
                Course course = new Course 
                {
                    Name = courseDto.Name,
                    BusinessId = _context.Businesses.FirstOrDefault(b => b.Name == courseDto.BusinessName)?.Id ?? 0,
                    Description = courseDto.Description,
                    Price = Convert.ToDecimal(courseDto.Price),
                    Capacity = Convert.ToInt32(courseDto.Capacity),
                };
                
                _context.Add(course);
                await _context.SaveChangesAsync();

                Schedule schedule = new Schedule
                {
                    CourseId = _context.Courses.FirstOrDefault(c => c.Name == courseDto.Name)?.Id ?? 0,
                    StartTime = courseDto.StartTime,
                    EndTime = courseDto.EndTime,
                    StartDate = courseDto.StartDate,
                    EndDate = courseDto.EndDate
                };

                _context.Add(schedule);
                await _context.SaveChangesAsync();

                foreach (var day in courseDto.DayOfWeek)
                {
                    ScheduleDay dayOfWeek = new ScheduleDay
                    {
                        ScheduleId = _context.Schedules.FirstOrDefault(s => s.CourseId == schedule.CourseId)?.Id ?? 0,  
                        DayOfWeek = day
                    };
                    _context.Add(dayOfWeek);
                }
                await _context.SaveChangesAsync();
                return Ok(new { success = true, message = "Course created successfully" });
            }
            return BadRequest("InvalidRequest");
        }
    }
}
