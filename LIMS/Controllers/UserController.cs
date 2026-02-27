using Applications.DTOs;
using Applications.Interfaces;
using Common.Constants;
using Common.Helpers.Models;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class UserController : Controller
    {
        private readonly IRoleService _roleService;
        private readonly IUserService _userService;
        private readonly IClientService _clientService;
        private readonly ILabLocationService _labLocationService;

        public UserController(IRoleService roleService, 
                              IUserService userService,
                              IClientService clientService,
                              ILabLocationService labLocationService) 
        { 
            _roleService = roleService;
            _userService = userService;
            _clientService = clientService;
            _labLocationService = labLocationService;
        }

        [Authorize(Policy = Permissions.User.View)]
        public async Task<IActionResult> Index()
        {
            ViewBag.Roles = await _roleService.GetAll();
            ViewBag.Clients = await _clientService.GetAll();
            ViewBag.LabLocations = await _labLocationService.GetAll();
            ViewBag.PetronDomain = Domains.PETRON_DOMAIN;

            // This sets the internal account's client to Petron Corporation by default
            var petronCorp = await _clientService.Get(c => c.ClientName == "Petron Corporation");
            ViewBag.PetronCorpId = petronCorp?.ClientId;

            return View();
        }

        [Authorize(Policy = Permissions.User.View)]
        [HttpGet]
        public async Task<IActionResult> GetUsers()
        {
            var users = await _userService.GetUsers();
            return Json(users);
        }

        [Authorize(Policy = Permissions.User.View)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            string petronDomain = Domains.PETRON_DOMAIN;

            var user = await _userService.GetUser(id);

            if (user.IsInternal && user.Username.EndsWith(petronDomain))
            {
                user.Username = user.Username.Substring(0, user.Username.Length - petronDomain.Length);
            }

            if (user == null)
            {
                return NotFound(new { message = "User not found." });
            }
            return Json(user);
        }

        [Authorize(Policy = Permissions.User.Add)]
        [Authorize(Policy = Permissions.User.Edit)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(UserDto dto)
        {
            bool isEdit = dto.id > 0;

            if (!ModelState.IsValid)
            {
                var errors = ModelState
                            .Where(x => x.Value.Errors.Count > 0)
                            .ToDictionary(
                                kvp => kvp.Key,
                                kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                            );

                if ((dto.IsInternal || isEdit) && errors.ContainsKey(nameof(dto.Password)))
                {
                    errors.Remove(nameof(dto.Password));
                }

                if (errors.Any())
                {
                    return Json(new { success = false, message = "Validation failed", errors });
                }
            }

            var result = isEdit
            ? await _userService.Update(dto)
            : await _userService.Save(dto);

            return Json(new
            {
                success = result.Success,
                message = result.Message,
                isEdit,
                data = result.User
            });
        }

        [Authorize(Policy = Permissions.User.Delete)]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _userService.Delete(id);

            return Json(new { success = result.Success, message = result.Message });
        }
    }
}
