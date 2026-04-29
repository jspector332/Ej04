using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using EJ04.Models;

namespace EJ04.Controllers;

public class HomeController : Controller
{
    private readonly ILogger<HomeController> _logger;

    public HomeController(ILogger<HomeController> logger)
    {
        _logger = logger;
    }

    Complejo complejo = new Complejo();

    public IActionResult Index()
    {
        ViewBag.Cabanias = complejo.devolverCabanias();
        ViewBag.Complejofoto = complejo.getFoto();
        ViewBag.Complejonombre = complejo.getNombre();
        return View();
    }

    public IActionResult SelectCabania(int id){
        Dictionary<int,Cabania> dic = complejo.devolverCabanias();
        if(dic.ContainsKey(id)){
            ViewBag.Cabania = dic[id];
            ViewBag.Id = id;
            return View("InfoCabania");
        }
        else{
            return RedirectToAction("Index");
        }
    }

    public IActionResult Privacy()
    {
        return View();
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
