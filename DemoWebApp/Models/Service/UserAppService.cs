using DemoWebApp.Models;
using DemoWebApp.Models.DTOs;
using Microsoft.EntityFrameworkCore;

public class UserAppService
{
    private readonly AppDbContext _context;

    public UserAppService(AppDbContext context)
    {
        _context = context;
    }
    private async Task<string> GenerateUserIdAsync()
    {
        var lastUser = await _context.Users
            .OrderByDescending(u => u.Id)
            .FirstOrDefaultAsync();

        if (lastUser == null)
            return "NSST-001";
        var numberPart = lastUser.Id.Replace("NSST-", "");
        if (!int.TryParse(numberPart, out int num))
            num = 0;

        num++; 

        return $"NSST-{num:000}";
    }
    public string GenerateNextId()
    {
        var lastUser = _context.Users
            .OrderByDescending(u => u.Id)
            .FirstOrDefault();

        if (lastUser == null)
            return "NSST-001";

        var numberPart = lastUser.Id.Replace("NSST-", "");
        int number = int.Parse(numberPart) + 1;

        return $"NSST-{number:D3}";
    }

    public async Task<List<UserResponse>> GetAllAsync()
    {
        return await _context.Users
            .Select(u => new UserResponse
            {
                Id = u.Id,
                FullName = u.FullName,
                BirthDate = u.BirthDate,
                Gender = u.Gender,
                Email = u.Email,
                Phone = u.Phone,
                Address = u.Address
            })
            .ToListAsync();
    }
    public async Task<UserResponse> GetByIdAsync(string id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return null;

        return new UserResponse
        {
            Id = user.Id,
            FullName = user.FullName,
            BirthDate = user.BirthDate,
            Gender = user.Gender,
            Email = user.Email,
            Phone = user.Phone,
            Address = user.Address
        };
    }

    public async Task<UserResponse> CreateAsync(UserRequest request)
    {
        string newId = request.Id;
        if (string.IsNullOrWhiteSpace(newId))
        {
            newId = await GenerateUserIdAsync();
        }

        var user = new User
        {
            Id = newId,
            FullName = request.FullName,
            BirthDate = request.BirthDate,
            Gender = request.Gender,
            Email = request.Email,
            Phone = request.Phone,
            Address = request.Address
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return new UserResponse
        {
            Id = user.Id,
            FullName = user.FullName,
            BirthDate = user.BirthDate,
            Gender = user.Gender,
            Email = user.Email,
            Phone = user.Phone,
            Address = user.Address
        };
    }
    public async Task<bool> UpdateAsync(string id, UserRequest request)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        user.FullName = request.FullName;
        user.BirthDate = request.BirthDate;
        user.Gender = request.Gender;
        user.Email = request.Email;
        user.Phone = request.Phone;
        user.Address = request.Address;

        await _context.SaveChangesAsync();
        return true;
    }
    public async Task<bool> DeleteAsync(string id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<PagedResult<UserResponse>> GetPagedAsync(int pageIndex, int pageSize, string search = "")
    {
        var query = _context.Users.AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim().ToLower();
            query = query.Where(u =>
                u.FullName.ToLower().Contains(search) ||
                u.Email.ToLower().Contains(search)
            );
        }
        var list = await query
            .Select(u => new UserResponse
            {
                Id = u.Id,
                FullName = u.FullName,
                BirthDate = u.BirthDate,
                Gender = u.Gender,
                Email = u.Email,
                Phone = u.Phone,
                Address = u.Address
            })
            .ToListAsync();
        var totalCount = list.Count;
        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);

        var items = list
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<UserResponse>
        {
            Items = items,
            PageIndex = pageIndex,
            TotalPages = totalPages
        };
    }
}
