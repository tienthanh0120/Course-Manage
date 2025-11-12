using CourseManagerMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using System.Collections.Generic;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace CourseManagerMVC.Controllers
{
    public class AdminController : Controller
    {
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly string _apiUrl = "https://localhost:7074/api/SubjectApi"; // base url API

        public AdminController(IHttpClientFactory httpClientFactory)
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

        // Dashboard
        public IActionResult Index()
        {
            var userName = HttpContext.Session.GetString("UserName");
            if (string.IsNullOrEmpty(userName))
            {
                return RedirectToAction("Login", "Auth");
            }

            ViewBag.UserName = userName;
            return View();
        }

        // ✅ Danh sách môn học
        public async Task<IActionResult> Subjects()
        {
            
            return View();
        }

        
        

        // ✅ Lấy môn học theo id để sửa
        [HttpGet]
        public async Task<IActionResult> EditSubject(int id)
        {

            ViewBag.subjectId = id;
            return View();
        }

        // ✅ Submit sửa
        [HttpPost]
        public async Task<IActionResult> EditSubject(Subject model)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.PutAsJsonAsync($"{_apiUrl}/{model.SubjectId}", model);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "✅ Cập nhật thành công!";
                return RedirectToAction("Subjects");
            }

            ModelState.AddModelError("", "⚠️ Cập nhật thất bại");
            return View(model);
        }

        // ✅ Form thêm mới
        [HttpGet]
        public IActionResult CreateSubject()
        {
            return View();
        }

        // ✅ Submit thêm mới
        [HttpPost]
        public async Task<IActionResult> CreateSubject(Subject model)
        {
            var client = _httpClientFactory.CreateClient();
            var response = await client.PostAsJsonAsync(_apiUrl, model);

            if (response.IsSuccessStatusCode)
            {
                TempData["Message"] = "✅ Tạo môn học thành công!";
                return RedirectToAction("Subjects");
            }

            ModelState.AddModelError("", "⚠️ Tạo môn học thất bại");
            return View(model);
        }
    }
}
