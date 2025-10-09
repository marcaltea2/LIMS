using Applications.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class TokenService : ITokenService
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly IConfiguration _configuration;
        private readonly IAzureADService _azureADService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public TokenService(
            IHttpClientFactory httpClientFactory,
            IConfiguration configuration,
            IAzureADService azureADService,
            IHttpContextAccessor httpContextAccessor)
        {
            _httpClientFactory = httpClientFactory;
            _configuration = configuration;
            _azureADService = azureADService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<string> GetToken(string azureAdToken)
        {
            try
            {
                azureAdToken = azureAdToken.Replace("Bearer ", "").Trim();

                var httpClient = _httpClientFactory.CreateClient();
                httpClient.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", azureAdToken);

                var payload = new
                {
                    system = "dapws"
                };

                var content = new StringContent(
                    JsonConvert.SerializeObject(payload),
                    Encoding.UTF8,
                    "application/json"
                );

                var apiUrl = _configuration["API_URL:BAPI"];
                if (string.IsNullOrEmpty(apiUrl))
                {
                    throw new InvalidOperationException("API_URL:BAPI is not configured in appsettings.json");
                }

                var response = await httpClient.PostAsync(
                    $"{apiUrl}api/Token/Convert",
                    content
                );

                if (!response.IsSuccessStatusCode)
                {
                    var errorContent = await response.Content.ReadAsStringAsync();
                    throw new HttpRequestException(
                        $"Token conversion failed with status {response.StatusCode}. Response: {errorContent}"
                    );
                }

                var result = await response.Content.ReadAsStringAsync();

                if (string.IsNullOrEmpty(result))
                {
                    throw new InvalidOperationException("Backend API returned empty token response");
                }

                return result;
            }
            catch (HttpRequestException ex)
            {
                throw new Exception($"Failed to convert token: {ex.Message}", ex);
            }
            catch (Exception ex)
            {
                throw new Exception($"Unexpected error during token conversion: {ex.Message}", ex);
            }
        }
    }
}
