using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc.ViewFeatures;
using Microsoft.AspNetCore.Razor.TagHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Helpers
{
    [HtmlTargetElement(Attributes = "asp-authorize-roles")]
    public class AuthorizeRolesTagHelper : TagHelper
    {
        private readonly IAuthorizationService _authorizationService;

        [HtmlAttributeName("asp-authorize-roles")]
        public string Roles { get; set; }

        [ViewContext]
        public ViewContext ViewContext { get; set; }

        public AuthorizeRolesTagHelper(IAuthorizationService authorizationService)
        {
            _authorizationService = authorizationService;
        }

        public override async Task ProcessAsync(TagHelperContext context, TagHelperOutput output)
        {
            var user = ViewContext.HttpContext.User;

            // Debug: Check if user is authenticated
            if (!user.Identity.IsAuthenticated)
            {
                output.SuppressOutput();
                return;
            }

            var roles = Roles.Split(',').Select(r => r.Trim());

            var hasRequiredRole = roles.Any(role => user.IsInRole(role));

            if (!hasRequiredRole)
            {
                output.SuppressOutput();
            }
        }
    }
}
