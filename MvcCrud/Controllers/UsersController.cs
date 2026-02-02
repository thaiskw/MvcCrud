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
            if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
            {
                ModelState.AddModelError("", "Nome e email são obrigatórios");
                return View(user);
            }

            var result = _userService.AddUser(user.Name, user.Email);

            if (result)
            {
                return RedirectToAction("Index");
            }

            return View(user);
        }

        //GET: /Users/Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var user = _userService.GetById(id);
            return View(user);
        }

        //POST: /Users/Edit
        [HttpPost]
        public IActionResult Edit(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
            {
                ModelState.AddModelError("", "Nome e email são obrigatórios");
                return View(user);
            }

            var result = _userService.UpdateUser(user.Id, user.Name, user.Email);

            if (result)
            {
                return RedirectToAction("Index");
            }

            return View(user);
        }

        //GET: /Users/Delete
        [HttpGet]
        public IActionResult Delete(int id)
        {
            var user = _userService.GetById(id);
            return View(user);
        }   

        //POST: /Users/Delete
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
            var DeleteUser = _userService.Remove(id);
            return RedirectToAction("Index");
        }
    }
}
