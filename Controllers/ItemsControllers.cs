using enterprise_incorporated_mvc_single_layer.Models;
using Microsoft.AspNetCore.Mvc;

namespace enterprise_incorporated_mvc_single_layer.Controllers
{
    public class ItemsController : Controller
    {
        // GET: ItemController
        public ActionResult Overview()
        {
            var item = new Item() {Name="amongus backpack"};
            return View(item);
        }

        public ActionResult Edit(int id)
        {
            return Content("id= " + id);
        }

    }
}
