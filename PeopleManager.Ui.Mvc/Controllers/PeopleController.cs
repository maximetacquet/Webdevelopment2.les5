using Microsoft.AspNetCore.Mvc;
using PeopleManager.Ui.Mvc.Repository;

namespace PeopleManager.Ui.Mvc.Controllers
{
    public class PeopleController(PeopleManagerDbContext dbContext) : Controller
    {

        public IActionResult Index()
        {
            var people = dbContext.People.ToList();
            return View(people);
        }
    }
}
