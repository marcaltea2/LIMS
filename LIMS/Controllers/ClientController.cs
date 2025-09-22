using Applications.DTOs;
using Applications.Interfaces;
using Common.Helpers.Models;
using Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LIMS.Controllers
{
    [Authorize(Roles = RoleNames.Admin)]
    public class ClientController : BaseController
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
            return Json(clients.OrderBy(c => c.ClientName));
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
                return ValidationErrorResponse();

            bool isEdit = dto.ClientId > 0;

            try
            {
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
            catch (InvalidOperationException ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });
            }
            catch (Exception)
            {
                return Json(new
                {
                    success = false,
                    message = "An unexpected error occurred while saving the client."
                });
            }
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
