using Applications.DTOs;
using Applications.DummyDatas;
using Applications.Interfaces;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize(Roles = "Admin")]
    public class ClientController : Controller
    {
        private readonly IClientService _clientService;

        public ClientController(IClientService clientService)
        {
            _clientService = clientService;
        }

        [Authorize(Policy = Permissions.Client.View)]
        public IActionResult Index()
        {
            return View();
        }

        [Authorize(Policy = Permissions.Client.View)]
        [HttpGet]
        public async Task<IActionResult> GetClients()
        {
            var clients = await _clientService.GetAll();
            return Json(clients);
        }

        [Authorize(Policy = Permissions.Client.View)]
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var client = await _clientService.Get(c => c.ClientId == id);
            if (client == null)
            {
                return NotFound(new { message = "Client not found." });
            }
            return Json(client);
        }

        [Authorize(Policy = Permissions.Client.Add)]
        [Authorize(Policy = Permissions.Client.Edit)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Save(ClientDto dto)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState
                    .Where(x => x.Value.Errors.Count > 0)
                    .ToDictionary(
                        kvp => kvp.Key,
                        kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                    );

                return Json(new
                {
                    success = false,
                    message = "Validation failed. Please correct the errors and try again.",
                    errors
                });
            }

            bool isEdit = dto.ClientId > 0;
            var savedClient = isEdit
                ? await _clientService.Update(dto)
                : await _clientService.Save(dto);

            return Json(new
            {
                success = true,
                message = isEdit ? "Client updated successfully." : "Client added successfully.",
                isEdit,
                data = savedClient
            });
        }

        [Authorize(Policy = Permissions.Client.Delete)]
        [HttpDelete]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _clientService.Delete(id);

            if (!deleted)
            {
                return Json(new
                {
                    success = false,
                    message = "Client not found."
                });
            }

            return Json(new
            {
                success = true,
                message = "Client deleted successfully."
            });
        }
    }
}
