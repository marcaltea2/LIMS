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
    [HtmlTargetElement("li", Attributes = "asp-controllers")]
    public class ActiveParentTagHelper : TagHelper
    {
        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; }

        /// <summary>
        /// Comma-separated list of controllers that belong to this parent menu.
        /// </summary>
        public string AspControllers { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var currentController = ViewContext.RouteData.Values["Controller"]?.ToString();

            if (!string.IsNullOrEmpty(AspControllers))
            {
                var controllers = AspControllers.Split(',')
                    .Select(c => c.Trim())
                    .ToList();

                if (controllers.Any(c => string.Equals(c, currentController, StringComparison.OrdinalIgnoreCase)))
                {
                    var existingClass = output.Attributes["class"]?.Value?.ToString() ?? "";
                    if (!existingClass.Contains("menu-open"))
                    {
                        output.Attributes.SetAttribute("class", $"{existingClass} menu-open".Trim());
                    }
                }
            }
        }
    }

    [HtmlTargetElement("a", Attributes = "asp-controller,asp-action,asp-active")]
    public class ActiveRouteTagHelper : TagHelper
    {
        [ViewContext]
        [HtmlAttributeNotBound]
        public ViewContext ViewContext { get; set; }

        public string AspController { get; set; }
        public string AspAction { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            var currentController = ViewContext.RouteData.Values["Controller"]?.ToString();
            var currentAction = ViewContext.RouteData.Values["Action"]?.ToString();

            if (string.Equals(currentController, AspController, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(currentAction, AspAction, StringComparison.OrdinalIgnoreCase))
            {
                var existingClass = output.Attributes["class"]?.Value?.ToString() ?? "";
                if (!existingClass.Contains("active"))
                {
                    output.Attributes.SetAttribute("class", $"{existingClass} active".Trim());
                }
            }
        }
    }
}
