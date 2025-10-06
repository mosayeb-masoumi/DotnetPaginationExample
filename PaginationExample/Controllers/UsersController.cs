using AutoMapper;

using Microsoft.AspNetCore.Mvc;
using PaginationExample.Data;
using PaginationExample.Dtos;
using PaginationExample.Entities;
using Microsoft.EntityFrameworkCore;
using PaginationExample.Helpers;

namespace PaginationExample.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UsersController : ControllerBase
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public UsersController(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        // 🧾 Get All Users (Paginated, Include Jobs)
        [HttpGet]
        public async Task<IActionResult> GetUsers(int pageNumber = 1, int pageSize = 5)
        {
            var query = _context.Users
                .Include(u => u.Jobs)
                .AsQueryable();

            var pagedUsers = await query.GetPagedAsync<User, UserDto>(_mapper, pageNumber, pageSize);
            return Ok(pagedUsers);
        }

        // 🔍 Get One User
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _context.Users
                .Include(u => u.Jobs)
                .FirstOrDefaultAsync(u => u.Id == id);

            if (user == null)
                return NotFound();

            return Ok(_mapper.Map<UserDto>(user));
        }

        // ➕ Create User
        [HttpPost]
        public async Task<IActionResult> AddUser(UserCreateDto dto)
        {
            var user = _mapper.Map<User>(dto);
            // Map and attach jobs if any were provided
            if (dto.Jobs != null && dto.Jobs.Any())
            {
                user.Jobs = _mapper.Map<List<Job>>(dto.Jobs);
            }
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            var result = _mapper.Map<UserDto>(user);
            return CreatedAtAction(nameof(GetUser), new { id = user.Id }, result);
        }

        // ✏️ Update User
        [HttpPut("{id:int}")]
        public async Task<IActionResult> UpdateUser(int id, UserUpdateDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
                return NotFound();

            _mapper.Map(dto, user);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        // ❌ Delete User (Cascade delete jobs)
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteUser(int id)
        {
            var user = await _context.Users.Include(u => u.Jobs).FirstOrDefaultAsync(u => u.Id == id);
            if (user == null)
                return NotFound();

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
