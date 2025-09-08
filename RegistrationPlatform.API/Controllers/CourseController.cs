using Google.Api.Gax;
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

        /// <summary>
        /// Creates a new course with its associated schedule and available days of the week.
        /// This endpoint validates the input data, saves the course, schedule, and schedule days
        /// to the database, and returns a success response upon completion.
        /// </summary>
        /// <param name="courseDto">
        /// The data transfer object containing the course details, including name, description,
        /// business name, price, capacity, schedule times, and available days of the week.
        /// </param>
        /// <returns>
        /// Returns a 200 OK response with a success message if the course is created successfully.
        /// Returns a 400 Bad Request with a list of validation errors or invalid request details
        /// if the provided data is invalid.
        /// </returns>
        [HttpPost("course/create")]
        public async Task<IActionResult> CreateCourse([Bind("Name","Description", "DayOfWeek", "StartTime", "EndTime","Price","Capacity", "BusinessId")] CourseDto courseDto)
        {
            // Automatically validate model using the data annotations from BusinessDto
            if (!ModelState.IsValid)
            {
                // Extract all validation errors
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();

                // Return a 400 Bad Request with the error list
                return BadRequest(new { success = false, errors });
            }

            if (string.IsNullOrEmpty(courseDto.Name))
            {
                return BadRequest("InvalidRequest");
            }

            if (courseDto.EndTime <= courseDto.StartTime)
            {
                return BadRequest(new { success = false, message = "End time must be later than start time." });
            }

            if (courseDto.EndDate < courseDto.StartDate)
            {
                return BadRequest(new { success = false, message = "End date cannot be earlier than start date." });
            }

            // EF model
            Course course = new Course
            {
                Name = courseDto.Name,
                BusinessId = courseDto.BusinessId,
                Description = courseDto.Description,
                Price = Convert.ToDecimal(courseDto.Price),
                Capacity = Convert.ToInt32(courseDto.Capacity),
            };

            _context.Add(course);
            await _context.SaveChangesAsync();

            Schedule schedule = new Schedule
            {
                CourseId = course.Id,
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
                    ScheduleId = schedule.Id,
                    DayOfWeek = day
                };
                _context.Add(dayOfWeek);
            }
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Course created successfully" });
        }
    }
}
