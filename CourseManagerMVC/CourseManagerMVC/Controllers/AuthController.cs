using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CourseManagerMVC.Models;

namespace CourseManagerMVC.Controllers
{
    public class AuthController : Controller
    {
        private readonly HttpClient _httpClient;

        public AuthController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7074/api/"); // ✅ Base URL chung
        }

        [HttpGet]
        public IActionResult Login() => View();

        [HttpPost]
        public async Task<IActionResult> Login(LoginRequest model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("AuthApi/login", content);

            if (response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                var user = JsonSerializer.Deserialize<UserResponse>(
                    responseString,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (user != null)
                {
                    HttpContext.Session.SetInt32("AccountId", user.AccountId);
                    HttpContext.Session.SetString("UserName", user.UserName);
                   
                    HttpContext.Session.SetInt32("UserRole", user.UserRole);

                    return user.UserRole switch
                    {
                        1 => RedirectToAction("Index", "Admin"),
                        2 => RedirectToAction("Dashboard", "Teacher"),
                        3 => RedirectToAction("Dashboard", "Student"),
                        _ => RedirectToAction("Index", "Home")
                    };
                }
            }
            else
            {
                await HandleErrorMessage(response);
            }

            return View(model);
        }

        // ✅ Register
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Register(Account model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var json = JsonSerializer.Serialize(model);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync("AuthApi/register", content);

            if (response.IsSuccessStatusCode)
            {
                var responseString = await response.Content.ReadAsStringAsync();
                var successObj = JsonSerializer.Deserialize<Dictionary<string, object>>(
                    responseString,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (successObj != null && successObj.ContainsKey("message"))
                    TempData["Message"] = successObj["message"]?.ToString();

                return RedirectToAction("Login");
            }
            else
            {
                await HandleErrorMessage(response);
            }

            return View(model);
        }

        public IActionResult AccessDenied() => View();

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }



        // 🔹 Hàm chung để load message từ API khi lỗi
        private async Task HandleErrorMessage(HttpResponseMessage response)
        {
            var responseString = await response.Content.ReadAsStringAsync();

            try
            {
                var errorObj = JsonSerializer.Deserialize<Dictionary<string, string>>(
                    responseString,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (errorObj != null && errorObj.ContainsKey("message"))
                    ModelState.AddModelError("", errorObj["message"]);
                else
                    ModelState.AddModelError("", "Thao tác thất bại");
            }
            catch
            {
                ModelState.AddModelError("", "Thao tác thất bại");
            }
        }
        
       

    }
    

}

