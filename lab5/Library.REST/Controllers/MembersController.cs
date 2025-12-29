using lab1.Common;
using lab3.Infrastructure;
using lab3.Infrastructure.Models;
using Library.REST.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;

namespace Library.REST.Controllers
{
    [ApiController]
    [Route("api/members")]
    public class MembersController : ControllerBase
    {
        private readonly Lab3Context _context;

        public MembersController(Lab3Context context)
        {
            _context = context;
        }

        [HttpGet("{id:int}")]
        [Authorize(Roles = "Librarian,Admin")]
        public async Task<ActionResult> Get(int id)
        {
            var member = await _context.Members
                .Include(m => m.User)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (member == null)
                return NotFound();

            return Ok(new
            {
                member.Id,
                member.Name,
                member.Age,
                member.MembershipNumber,
                member.JoinedDate,
                AccountEmail = member.User?.Email
            });
        }
    }
}
