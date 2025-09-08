using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegistrationPlatform.API.DTOModels;
using RegistrationPlatform.Core.EFModels;
using RegistrationPlatform.Data;

namespace RegistrationPlatform.API.Controllers
{
    /// <summary>
    /// This controller provides an API endpoint for creating new business records.
    /// Handles the creation of new businesses via an API without direct database interaction.
    /// 
    /// </summary>
    public class BusinessesController : Controller
    {
        private readonly ApplicationDbContext _context;

        public BusinessesController(ApplicationDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Creates a new business record in the database.
        /// Validates the incoming data, checks that the business name is provided,
        /// and returns a success response if the business is created successfully,
        /// or a bad request response if the data is invalid.
        /// </summary>
        /// <param name="businessDto">
        /// The data transfer object containing business details such as Name, Address,
        /// Email, Phone, TaxId, WebsiteUrl, Description, and Category.
        /// </param>
        /// <returns>
        /// Returns a 200 OK response with a success message if the business is created successfully,
        /// or a 400 Bad Request response if the input data is invalid.
        /// </returns>
        [HttpPost("business/create")]
        public async Task<IActionResult> CreateBusiness([Bind("Name", "Address", "Email", "Phone", "TaxId", "WebsiteUrl", "Description", "Category")] BusinessDto businessDto)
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

            if (string.IsNullOrEmpty(businessDto.Name))
            {
                return BadRequest("InvalidRequest");
            }

            Business business = new Business()
            {
                Name = businessDto.Name,
                Address = businessDto.Address,
                Email = businessDto.Email,
                Phone = businessDto.Phone,
                TaxId = businessDto.TaxId,
                WebsiteUrl = businessDto.WebsiteUrl,
                Description = businessDto.Description,
                Category = businessDto.Category,
            };

            _context.Add(business);
            await _context.SaveChangesAsync();
            return Ok(new { success = true, message = "Business created successfully" });
        }


        // POST: Businesses/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Address,Email,Phone")] Business business)
        {
            if (id != business.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(business);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BusinessExists(business.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            return Ok(business);
        }

        // GET: Businesses/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var business = await _context.Businesses
                .FirstOrDefaultAsync(m => m.Id == id);
            if (business == null)
            {
                return NotFound();
            }

            return Ok(business);
        }

        // POST: Businesses/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var business = await _context.Businesses.FindAsync(id);
            if (business != null)
            {
                _context.Businesses.Remove(business);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool BusinessExists(int id)
        {
            return _context.Businesses.Any(e => e.Id == id);
        }
    }
}
