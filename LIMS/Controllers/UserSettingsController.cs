using Applications.DTOs;
using Applications.Interfaces;
using Common.Constants;
using Common.Helpers;
using Common.Helpers.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.RegularExpressions;

namespace LIMS.Controllers
{
    [Authorize(Roles = $"{RoleNames.Client},{RoleNames.Tester},{RoleNames.Certifier},{RoleNames.Approver}, {RoleNames.OIC}")]
    public class UserSettingsController : BaseController
    {
        private readonly IUserService _userService;

        public UserSettingsController(IUserService userService)
        {
            _userService = userService;
        }

        public async Task<IActionResult> Index()
        {
            var userId = int.Parse(User.GetUserId() ?? "0");

            var user = await _userService.GetUser(userId);

            ViewBag.PetronDomain = Domains.PETRON_DOMAIN;

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateUser(UserDto user, IFormFile? PRCSealFile, IFormFile? SignatureFile, string? SignatureData, bool clearPRCSeal = false, bool clearSignature = false)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                                .Where(x => x.Value.Errors.Count > 0)
                                .ToDictionary(
                                    kvp => kvp.Key,
                                    kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                                );

                    if (user.IsInternal && errors.ContainsKey(nameof(user.Password)))
                    {
                        errors.Remove(nameof(user.Password));
                    }

                    if (errors.Any())
                    {
                        return Json(new { success = false, message = "Validation failed", errors });
                    }
                }

                if (clearPRCSeal)
                {
                    user.PRCSealImage = null;
                }
                else if (PRCSealFile != null && PRCSealFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await PRCSealFile.CopyToAsync(ms);
                    user.PRCSealImage = ms.ToArray();
                }

                if (clearSignature)
                {
                    user.ESignature = null;
                }
                else if (SignatureFile != null && SignatureFile.Length > 0)
                {
                    using var ms = new MemoryStream();
                    await SignatureFile.CopyToAsync(ms);
                    user.ESignature = ms.ToArray();
                }
                else if (!string.IsNullOrEmpty(SignatureData))
                {
                    var base64Data = Regex.Replace(SignatureData, @"^data:image\/[a-zA-Z]+;base64,", string.Empty);
                    user.ESignature = Convert.FromBase64String(base64Data);
                }

                await _userService.UpdateSettings(user);

                return Json(new { success = true, message = "User settings updated successfully." });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new
                {
                    success = false,
                    message = ex.Message
                });

            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"An error occurred: {ex.Message}" });
            }
        }
    }
}
