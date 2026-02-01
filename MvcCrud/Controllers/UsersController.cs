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
        public IActionResult Create()
        {
            return View();
        }
    }
}
