using CourseManagerMVC.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CourseManagerMVC.Controllers
{
    public class StudentController : Controller
    {
        private readonly HttpClient _httpClient;

        public StudentController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7074/api/student/");
        }

        // Dashboard hiển thị danh sách điểm danh

        [HttpGet]
        public IActionResult Dashboard()
        {
            var studentId = HttpContext.Session.GetInt32("AccountId");
            var studentName = HttpContext.Session.GetString("UserName");

            if (studentId == null || string.IsNullOrEmpty(studentName))
                return RedirectToAction("Login", "Auth");

            ViewBag.StudentId = studentId.Value;
            ViewBag.StudentName = studentName;

            return View();
        }




        [HttpGet]
        public async Task<IActionResult> ClassList()
        {
            var studentId = HttpContext.Session.GetInt32("AccountId");
             ViewBag.StudentId = studentId;

            return View();
        }




        // Đăng ký lớp
        [HttpPost]
        public async Task<IActionResult> Enroll(int studentId, int classId)
        {
            var dto = new { StudentId = studentId, ClassId = classId };
            var content = new StringContent(JsonSerializer.Serialize(dto), Encoding.UTF8, "application/json");

            var res = await _httpClient.PostAsync("enroll", content);

            if (res.IsSuccessStatusCode)
            {
                TempData["Success"] = "✅ Đăng ký thành công!";
            }
            else
            {
                var error = await res.Content.ReadAsStringAsync();

                try
                {
                    // Nếu API trả về JSON { "message": "..." }
                    var errObj = JsonSerializer.Deserialize<Dictionary<string, string>>(error);
                    TempData["Error"] = errObj != null && errObj.ContainsKey("message")
                        ? "❌ " + errObj["message"]
                        : "❌ " + error;
                }
                catch
                {
                    TempData["Error"] = "❌ " + error;
                }
            }

            // Quay về danh sách lớp để hiển thị thông báo
            return RedirectToAction("ClassList");
        }

    }

    // DTO nhận từ API
    public class AttendanceStudentDto
    {
        public string ClassCode { get; set; }
        public string SubjectName { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }

        [JsonPropertyName("Status")]
        public string AttendanceStatus { get; set; }

        public DateTime? MarkedAt { get; set; }
    }

    // ViewModel hiển thị
    public class AttendanceVm
    {
        public string ClassCode { get; set; }
        public string SubjectName { get; set; }
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string AttendanceStatus { get; set; }
        public DateTime? MarkedAt { get; set; }
    }
}
