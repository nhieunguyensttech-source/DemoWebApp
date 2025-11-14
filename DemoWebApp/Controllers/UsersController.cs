using DemoWebApp.Models;
using DemoWebApp.Models.DTOs;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

public class UserController : Controller
{
    private readonly UserAppService _service;

    public UserController(UserAppService service)
    {
        _service = service;
    }

    public async Task<IActionResult> Index(string q = "", int page = 1)
    {
        int pageSize = 10;
        var model = await _service.GetPagedAsync(page, pageSize, q);
        ViewBag.CurrentFilter = q;

        return View(model);
    }
    public IActionResult Create()
    {
        string newId = _service.GenerateNextId();
        var model = new UserRequest { Id = newId };
        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Create(UserRequest request)
    {
        if (!ModelState.IsValid)
            return View(request);

        await _service.CreateAsync(request);
        return RedirectToAction("Index");
    }
    public async Task<IActionResult> Edit(string id)
    {
        var user = await _service.GetByIdAsync(id);
        if (user == null) return NotFound();

        var model = new UserRequest
        {
            FullName = user.FullName,
            BirthDate = user.BirthDate,
            Gender = user.Gender,
            Email = user.Email,
            Phone = user.Phone,
            Address = user.Address
        };

        return View(model);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(string id, UserRequest request)
    {
        if (!ModelState.IsValid)
            return View(request);

        await _service.UpdateAsync(id, request);
        return RedirectToAction("Index");
    }
    public async Task<IActionResult> Delete(string id)
    {
        var user = await _service.GetByIdAsync(id);
        if (user == null) return NotFound();

        return View(user);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirm(string id)
    {
        await _service.DeleteAsync(id);
        return RedirectToAction("Index");
    }
}
