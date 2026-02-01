using Microsoft.AspNetCore.Mvc;
using MvcCrud.Services;
using MvcCrud.Models;

namespace MvcCrud.Controllers
{
    public class UsersController : Controller
    {
        private static UserService _userService = new UserService();

        //GET: /Users
        public IActionResult Index()
        {
            var users = _userService.GetAll();
            return View(users);
        }

        //GET: /Users/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        //POST: /Users/Create
        [HttpPost]
        public IActionResult Create(User user)
        {
            if(string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
            {
                ModelState.AddModelError("", "Nome e email são obrigatórios");
                return View(user);
            }

            var result = _userService.AddUser(user.Name, user.Email);

            if(result)
            {
                return RedirectToAction("Index");
            }

            return View(user);
        }
    }
}
