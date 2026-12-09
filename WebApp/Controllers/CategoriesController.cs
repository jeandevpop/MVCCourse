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

        //action method to edit a category with a given id, if the id is null then we will return a content result with the message "null" and databiding to the view will be done with the model Category
        public IActionResult Edit([FromRoute] int? id)

        {
            //var category = new Category { CategoryId = id.HasValue ? id.Value : 0 };
            var category = CategoryRepository.GetCategoryById(id.HasValue ? id.Value : 0);


            if (id.HasValue)
            {
                //CategoryRepository.UpdateCategory(category);
                return View(category);
            }
            else
                return new ContentResult { Content = "null" };
        }
        // action method to add a new category, if the id is null then we will return a content result with the message "null" and databiding to the view will be done with the model Category
        // hhtp post method to add a new category, if the model state is valid then we will add the category to the repository and redirect to the index action method, otherwise we will return the view with the model

        [HttpPost]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                CategoryRepository.UpdateCategory(category);
                return RedirectToAction("Index");
            }
            else
            {
                return View(category);
            }
        }

        [HttpPost]
        public IActionResult Add(Category category)
        {
            if (ModelState.IsValid)
            {
                CategoryRepository.AddCategory(category);
                return RedirectToAction("Index");
            }
            else
            {
                return View(category);
            }
        }
        public IActionResult Add(int? id)
        {

            return View();
        }
        //action method to delete a category with a given id, if the id is null then we will return a content result with the message "null" and databiding to the view will be done with the model Category
        //[HttpPost]
        public IActionResult Delete(int? id)
        {
            if (id.HasValue)
            {
                CategoryRepository.DeleteCategory(id.Value);
                return RedirectToAction("Index");
            }
            else
            {
                return new ContentResult { Content = "null" };
            }
        }
    }
}
