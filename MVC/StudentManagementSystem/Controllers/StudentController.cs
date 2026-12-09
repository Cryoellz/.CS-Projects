using Microsoft.AspNetCore.Mvc;
using StudentManagementSystem.Models;
using StudentManagementSystem.Services;

namespace StudentManagementSystem.Controllers;

public class StudentController : Controller
{
    private readonly StudentStore _store;

    public StudentController(StudentStore store) => _store = store;

    public IActionResult Index() => View(_store.GetAll());

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Student student)
    {
        if (!ModelState.IsValid)
            return View(student);

        _store.Add(student);
        return RedirectToAction(nameof(Index));
    }
}
