using BugTracker.Data;
using BugTracker.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace BugTracker.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class BugController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public BugController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // GET: api/Bug
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Bug>>> GetBugs()
        {
            return await _context.Bugs
                .Include(b => b.Reporter)
                .Include(b => b.Assignee)
                .ToListAsync();
        }

        // GET: api/Bug/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Bug>> GetBug(int id)
        {
            var bug = await _context.Bugs
                .Include(b => b.Reporter)
                .Include(b => b.Assignee)
                .FirstOrDefaultAsync(b => b.Id == id);

            if (bug == null)
            {
                return NotFound();
            }

            return bug;
        }

        // POST: api/Bug
        [HttpPost]
        public async Task<ActionResult<Bug>> CreateBug(BugDto bugDto)
        {
            var userId = _context.Users.FirstOrDefault()?.Id;
             if (userId == null) return BadRequest("No users exist to report bug.");

            var bug = new Bug
            {
                Title = bugDto.Title,
                Description = bugDto.Description,
                Severity = bugDto.Severity,
                Status = BugStatus.Open,
                CreatedDate = DateTime.UtcNow,
                ReporterId = userId,
                AssigneeId = bugDto.AssigneeId
            };

            _context.Bugs.Add(bug);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetBug", new { id = bug.Id }, bug);
        }

        // PUT: api/Bug/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBug(int id, BugDto bugDto)
        {
            var bug = await _context.Bugs.FindAsync(id);
            if (bug == null)
            {
                return NotFound();
            }

            bug.Title = bugDto.Title;
            bug.Description = bugDto.Description;
            bug.Severity = bugDto.Severity;
            bug.Status = bugDto.Status;
            bug.AssigneeId = bugDto.AssigneeId;

            if (bug.Status == BugStatus.Resolved || bug.Status == BugStatus.Closed)
            {
                bug.ResolvedDate = DateTime.UtcNow;
            }

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BugExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // DELETE: api/Bug/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBug(int id)
        {
            var bug = await _context.Bugs.FindAsync(id);
            if (bug == null)
            {
                return NotFound();
            }

            _context.Bugs.Remove(bug);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // PATCH: api/Bug/5/assign
        [HttpPatch("{id}/assign/{userId}")]
        public async Task<IActionResult> AssignBug(int id, string userId)
        {
             var bug = await _context.Bugs.FindAsync(id);
            if (bug == null) return NotFound("Bug not found");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound("User not found");

            bug.AssigneeId = userId;
            bug.Status = BugStatus.InProgress; 
            
            await _context.SaveChangesAsync();

            return NoContent();
        }
        
        // GET: api/Bug/search?query=something
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Bug>>> SearchBugs(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return await GetBugs();

            return await _context.Bugs
                .Include(b => b.Reporter)
                .Include(b => b.Assignee)
                .Where(b => b.Title.Contains(query) || b.Description.Contains(query))
                .ToListAsync();
        }

        private bool BugExists(int id)
        {
            return _context.Bugs.Any(e => e.Id == id);
        }
    }
}
