using CourseManagerMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Text;
using System.Text.Json;

namespace CourseManagerMVC.Controllers
{
    public class AdminAccountController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiUrl = "https://localhost:7074/api/AccountApi"; // API Account

        public AdminAccountController(IHttpClientFactory httpClientFactory)
        {
            _httpClientFactory = httpClientFactory;
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var role = HttpContext.Session.GetInt32("UserRole");
            if (role != 1) // chỉ Admin mới được vào
            {
                context.Result = RedirectToAction("AccessDenied", "Auth");
                return;
            }
            base.OnActionExecuting(context);
        }


        // ✅ List Account với search theo keyword + role
        [HttpGet]
        public async Task<IActionResult> Index(string? keyword, int? role)
        {
            var client = _httpClientFactory.CreateClient();

            string url = $"{_apiUrl}/search"; // Gọi đúng API mới
            var query = new List<string>();

            if (!string.IsNullOrWhiteSpace(keyword))
                query.Add($"keyword={Uri.EscapeDataString(keyword)}");
            if (role.HasValue)
                query.Add($"role={role}");

            if (query.Any())
                url += "?" + string.Join("&", query);

            var response = await client.GetAsync(url);

            if (!response.IsSuccessStatusCode)
            {
                TempData["Message"] = "⚠️ Không lấy được dữ liệu tài khoản";
                return View(new List<Account>());
            }

            var json = await response.Content.ReadAsStringAsync();
            var accounts = JsonSerializer.Deserialize<List<Account>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(accounts ?? new List<Account>());
        }

        // Thêm mới
        [HttpGet]
        public IActionResult Create() => View();

        

        // Xóa
        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.DeleteAsync($"{_apiUrl}/{id}");

            TempData["Message"] = response.IsSuccessStatusCode
                ? "✅ Xóa thành công"
                : "⚠️ Xóa thất bại";

            return RedirectToAction("Index");
        }

        [HttpGet]
        
        public IActionResult Update(int id)
        {
            ViewBag.AccountId = id;
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Update(Account model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var client = _httpClientFactory.CreateClient();
            var response = await client.PutAsJsonAsync($"{_apiUrl}/{model.AccountId}", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "✅ Cập nhật thành công";
                return RedirectToAction("Index");
            }

            var errorContent = await response.Content.ReadAsStringAsync();
            TempData["Message"] = $"⚠️ Cập nhật thất bại: {errorContent}";

            return RedirectToAction("Index");
        }
    }
}
