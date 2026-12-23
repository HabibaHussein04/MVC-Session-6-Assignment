using Microsoft.AspNetCore.Mvc;

namespace GymManagementSystem.Controllers;

public class TestController : Controller
{
    public IActionResult Index()
    {
        int data = 10;
        return View(data);
    }

    public IActionResult Hamada(int id)
    {
        return View(id);
    }
}
