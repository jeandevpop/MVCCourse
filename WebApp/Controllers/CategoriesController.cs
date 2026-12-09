using Microsoft.AspNetCore.Mvc;
using WebApp.Models;

namespace WebApp.Controllers
{
    public class CategoriesController : Controller
    {
        public IActionResult Index()
        {
            var categories = CategoryRepository.GetCategories();
            return View(categories);
        }
        public IActionResult Edit(int? id)

        {
            var category = new Category { CategoryId = id.HasValue ? id.Value:0};

            if (id.HasValue)
            {
                return View(category);
            }
            else
                return new ContentResult { Content = "null" };
        }
        public IActionResult Add(int id)
        {
            return View();
        }
    }
}
