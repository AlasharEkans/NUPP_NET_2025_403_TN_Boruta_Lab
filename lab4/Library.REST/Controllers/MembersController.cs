using lab1.Common;
using lab3.Infrastructure.Models;
using Library.REST.Models;
using Microsoft.AspNetCore.Mvc;

namespace Library.REST.Controllers
{
    [ApiController]
    [Route("api/members")]
    public class MembersController : ControllerBase
    {
        private readonly ICrudServiceAsync<MemberModel> _service;

        public MembersController(ICrudServiceAsync<MemberModel> service)
        {
            _service = service;
        }

        // GET api/members
        [HttpGet]
        public async Task<ActionResult<IEnumerable<MemberDto>>> GetAll()
        {
            var members = await _service.ReadAllAsync();
            return Ok(members.Select(m => new MemberDto
            {
                Id = m.Id,
                Name = m.Name,
                Age = m.Age,
                MembershipNumber = m.MembershipNumber
            }));
        }

        // GET api/members/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<MemberDto>> Get(int id)
        {
            var member = (await _service.ReadAllAsync())
                .FirstOrDefault(m => m.Id == id);

            if (member == null)
                return NotFound();

            return Ok(new MemberDto
            {
                Id = member.Id,
                Name = member.Name,
                Age = member.Age,
                MembershipNumber = member.MembershipNumber
            });
        }

        // POST api/members
        [HttpPost]
        public async Task<ActionResult> Create(CreateMemberDto dto)
        {
            var member = new MemberModel
            {
                Name = dto.Name,
                Age = dto.Age,
                MembershipNumber = dto.MembershipNumber
            };

            await _service.CreateAsync(member);
            return CreatedAtAction(nameof(Get), new { id = member.Id }, null);
        }

        // PUT api/members/{id}
        [HttpPut("{id:int}")]
        public async Task<ActionResult> Update(int id, CreateMemberDto dto)
        {
            var member = (await _service.ReadAllAsync())
                .FirstOrDefault(m => m.Id == id);

            if (member == null)
                return NotFound();

            member.Name = dto.Name;
            member.Age = dto.Age;
            member.MembershipNumber = dto.MembershipNumber;

            await _service.UpdateAsync(member);
            return NoContent();
        }

        // DELETE api/members/{id}
        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var member = (await _service.ReadAllAsync())
                .FirstOrDefault(m => m.Id == id);

            if (member == null)
                return NotFound();

            await _service.RemoveAsync(member);
            return NoContent();
        }
    }
}
