using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class HomeController : Controller
    {
        //action methods son public methods that return IActionResult como por ejemplo ViewResult, JsonResult, ContentResult, etc
        //estan relacionados con la logica de negocio y la logica de presentacion
        public IActionResult Index()
        {

            return RedirectToAction("Index", "Categories");
        }
        //public string Index()
        //{
        //    return "Hello from HomeController Index action method";
        //}
        //public IActionResult Add()
        //{
        //    //return "Hello from HomeController Index action metho?d2";
        //    return View();
        //}
    }
}
