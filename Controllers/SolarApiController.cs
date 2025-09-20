using Microsoft.AspNetCore.Mvc;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace SolarApi.Controllers
{
    public class SolarApiController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private const string ApiBaseUrl = "https://test.bsesbrpl.co.in/solar_api"; // Use your actual base URL

        public SolarApiController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        // This is the main view for our API Control Panel
        public IActionResult Index()
        {
            // Security Check: Ensure the user is logged in before showing the page
            if (string.IsNullOrEmpty(HttpContext.Session.GetString("Token")))
            {
                return RedirectToAction("Login", "Account");
            }
            return View();
        }

        // --- API Endpoint Methods called by JavaScript ---

        [HttpPost]
        public async Task<IActionResult> GetCaDetails([FromBody] CaRequestModel model)
        {
            var apiEndpoint = "/API/SOLARAPI/Z_BAPI_DSS_ISU_CA_DETAILS_AUTH";
            var payload = new { CA_NO = model.CaNumber };
            return await CallApi(apiEndpoint, payload);
        }

        [HttpPost]
        public async Task<IActionResult> GetLatLong([FromBody] CaRequestModel model)
        {
            var apiEndpoint = "/API/SOLARAPI/GET_LAT_LONG_BY_CA_AUTH";
            var payload = new { CA_NO = model.CaNumber };
            return await CallApi(apiEndpoint, payload);
        }

        [HttpPost]
        public async Task<IActionResult> GetSolarEstimate([FromBody] SolarEstimateRequestModel model)
        {
            var apiEndpoint = "/API/SOLARAPI/Z_BAPI_BI_SOLAR_EST_AUTH";
            var payload = new { CA = model.CaNumber, SOLAR_PLANT_CAP = model.SolarPlantCapacity };
            return await CallApi(apiEndpoint, payload);
        }

        // --- Helper Method to make the actual API calls ---
        private async Task<IActionResult> CallApi(string endpoint, object payload)
        {
            var token = HttpContext.Session.GetString("Token");
            if (string.IsNullOrEmpty(token))
            {
                return Unauthorized(new { message = "Session expired. Please log in again." });
            }

            try
            {
                var client = _httpClientFactory.CreateClient();
                var request = new HttpRequestMessage(HttpMethod.Post, $"{ApiBaseUrl}{endpoint}");

                // Add the Bearer Token to the Authorization header
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

                var jsonPayload = JsonSerializer.Serialize(payload);
                request.Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

                var response = await client.SendAsync(request);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    // Return the raw JSON content from the target API
                    return Content(responseContent, "application/json");
                }
                else
                {
                    // Return the error from the target API with its status code
                    return StatusCode((int)response.StatusCode, responseContent);
                }
            }
            catch (Exception ex)
            {
                // Handle fatal errors like network issues
                return StatusCode(500, new { Key = "Fatal", Message = $"An internal error occurred: {ex.Message}" });
            }
        }
    }
}


// --- Request Models for strong typing ---
public class CaRequestModel
{
    public string CaNumber { get; set; }
}

public class SolarEstimateRequestModel
{
    public string CaNumber { get; set; }
    public string SolarPlantCapacity { get; set; }
}