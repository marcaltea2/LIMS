using Applications.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Identity.Web;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class AzureADService : IAzureADService
    {
        private readonly ITokenAcquisition _tokenAcquisition;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AzureADService(ITokenAcquisition tokenAcquisition, IHttpContextAccessor httpContextAccessor)
        {
            _tokenAcquisition = tokenAcquisition;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> GetAzureAdToken()
        {
            try
            {
                var accessToken = await _tokenAcquisition.GetAccessTokenForUserAsync(new[] { "user.read" });
                return accessToken;
            }
            catch (Exception ex)
            {
                throw new UnauthorizedAccessException(
                    "Failed to acquire Azure AD token. User may not be authenticated.",
                    ex
                );
            }
        }

        public Task<bool> IsAzureAdUser()
        {
            //var user = _httpContextAccessor.HttpContext?.User;
            //var hasAzureAdClaim = user?.HasClaim(c => c.Type == "oid") ?? false;
            //return Task.FromResult(hasAzureAdClaim);
            var user = _httpContextAccessor.HttpContext?.User;

            if (user == null || user.Identity?.IsAuthenticated != true)
            {
                return Task.FromResult(false);
            }

            // Check if user is internal (which means Azure AD user)
            var isInternalClaim = user.FindFirst("IsInternal")?.Value;
            var isInternal = bool.TryParse(isInternalClaim, out var result) && result;

            return Task.FromResult(isInternal);
        }
    }
}
