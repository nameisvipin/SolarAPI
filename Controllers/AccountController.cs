using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.IdentityModel.Tokens.Jwt; // <-- Add this using statement


namespace SolarApi.Controllers
{
    public class AccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;

        public AccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpGet]
        public IActionResult Logout()
        {
            // Clear the session token
            HttpContext.Session.Remove("Token");

            // Redirect the user to the Login page
            return RedirectToAction("Login", "Account");
        }

        [HttpPost]
        public async Task<IActionResult> Login(string userId, string password)
        {
            var loginData = new { user_id = userId, password = password };
            var json = JsonSerializer.Serialize(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsync("https://test.bsesbrpl.co.in/solar_api/API/SOLARAPI/login", content);

            if (response.IsSuccessStatusCode)
            {
                var responseBody = await response.Content.ReadAsStringAsync();
                var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseBody);

                if (loginResponse.Status == "200")
                {
                    HttpContext.Session.SetString("Token", loginResponse.Token);

                    var token = loginResponse.Token;
                    // Decode the token and extract claims
                    var handler = new JwtSecurityTokenHandler();
                    var jwtToken = handler.ReadJwtToken(token);

                    var userName = jwtToken.Claims.FirstOrDefault(claim => claim.Type == ClaimTypes.Name)?.Value;
                    var userRole = jwtToken.Claims.FirstOrDefault(claim => claim.Type == ClaimTypes.Role)?.Value;

                    // Store user-specific info in the session
                    if (userName != null)
                    {
                        HttpContext.Session.SetString("UserName", userName);
                    }
                    if (userRole != null)
                    {
                        HttpContext.Session.SetString("UserRole", userRole);
                    }
                    // --- END: MODIFIED SECTION ---

                    return RedirectToAction("Index", "SolarApi");
                }
            }

            // Handle failed login 
            ViewBag.ErrorMessage = "Invalid login attempt.";
            return View();
        }
    }
}

public class LoginResponse
{
    public string Token { get; set; }
    public string Key { get; set; }
    public string Status { get; set; }
}