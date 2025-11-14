using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineStore.Data;
using OnlineStore.Models;

namespace OnlineStore.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FeedbackController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public FeedbackController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<ActionResult<IEnumerable<Feedback>>> GetAllFeedback()
        {
            var feedbacks = await _context.Feedbacks
                .Include(f => f.User)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            return feedbacks;
        }

        [HttpGet("user")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<Feedback>>> GetUserFeedback()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var feedbacks = await _context.Feedbacks
                .Where(f => f.UserId == user.Id)
                .OrderByDescending(f => f.CreatedAt)
                .ToListAsync();

            return feedbacks;
        }

        [HttpPost]
        [Authorize]
        public async Task<ActionResult<Feedback>> CreateFeedback([FromBody] CreateFeedbackRequest request)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var feedback = new Feedback
            {
                UserId = user.Id,
                Subject = request.Subject,
                Message = request.Message,
                Email = request.Email ?? user.Email
            };

            _context.Feedbacks.Add(feedback);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetUserFeedback), feedback);
        }

        [HttpPost("{id}/respond")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RespondToFeedback(int id, [FromBody] RespondFeedbackRequest request)
        {
            var feedback = await _context.Feedbacks.FindAsync(id);
            if (feedback == null)
                return NotFound();

            feedback.Response = request.Response;
            feedback.Status = FeedbackStatus.Resolved;
            feedback.RespondedAt = DateTime.UtcNow;

            _context.Entry(feedback).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpPut("{id}/status")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateFeedbackStatus(int id, [FromBody] UpdateFeedbackStatusRequest request)
        {
            var feedback = await _context.Feedbacks.FindAsync(id);
            if (feedback == null)
                return NotFound();

            feedback.Status = request.Status;
            _context.Entry(feedback).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize]
        public async Task<IActionResult> DeleteFeedback(int id)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return Unauthorized();

            var feedback = await _context.Feedbacks.FindAsync(id);
            if (feedback == null)
                return NotFound();

            if (feedback.UserId != user.Id && !User.IsInRole("Admin"))
                return Forbid();

            _context.Feedbacks.Remove(feedback);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }

    public class CreateFeedbackRequest
    {
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? Email { get; set; }
    }

    public class RespondFeedbackRequest
    {
        public string Response { get; set; } = string.Empty;
    }

    public class UpdateFeedbackStatusRequest
    {
        public FeedbackStatus Status { get; set; }
    }
}
