using Microsoft.AspNetCore.Mvc;
using MvcCrud.Data;
using MvcCrud.Models;
using MvcCrud.Services;

namespace MvcCrud.Controllers
{
    public class UsersController : Controller
    {
        private UserService _userService;
        public UsersController(UserService servico)
        {
            _userService = servico;
        }

        //GET: /Users
        public async Task<IActionResult> Index()
        {
            var users = await _userService.GetAllAsync();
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
        public async Task<IActionResult> Create(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
            {
                ModelState.AddModelError("", "Nome e email são obrigatórios");
                return View(user);
            }

            await _userService.AddUserAsync(user.Name, user.Email);
            return RedirectToAction("Index");
        }

        //GET: /Users/Edit
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            return View(user);
        }

        //POST: /Users/Edit
        [HttpPost]
        public async Task<IActionResult> Edit(User user)
        {
            if (string.IsNullOrWhiteSpace(user.Name) || string.IsNullOrWhiteSpace(user.Email))
            {
                ModelState.AddModelError("", "Nome e email são obrigatórios");
                return View(user);
            }

            await _userService.UpdateUserAsync(user.Id, user.Name, user.Email);
            return RedirectToAction("Index");
        }

        //GET: /Users/Delete
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _userService.GetByIdAsync(id);
            return View(user);
        }   

        //POST: /Users/Delete
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _userService.RemoveAsync(id);
            return RedirectToAction("Index");
        }
    }
}
