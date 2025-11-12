using Microsoft.AspNetCore.Mvc;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using CourseManagerMVC.Models;
using CourseManagerMVC.Extensions;
using Microsoft.AspNetCore.Mvc.Filters;

namespace CourseManagerMVC.Controllers
{
    public class TeacherController : Controller
    {
        private readonly HttpClient _httpClient;

        public TeacherController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri("https://localhost:7074/api/");
        }
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var role = HttpContext.Session.GetInt32("UserRole");
            if (role != 2) // chỉ Teacher (role = 2) mới được vào
            {
                context.Result = RedirectToAction("AccessDenied", "Auth");
                return;
            }
            base.OnActionExecuting(context);
        }


        [HttpGet]
        public async Task<IActionResult> Dashboard()
        {

            var teacherId = HttpContext.Session.GetInt32("AccountId") ?? 0;
            ViewBag.TeacherId = teacherId;
            return View();


        }

        
        [HttpGet]
        public IActionResult AcceptClass()
        {
            var teacherId = HttpContext.Session.GetInt32("AccountId") ?? 0;
            ViewBag.TeacherId = teacherId;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> AssignClass(int teacherId, int classId)
        {
            var content = new StringContent(
                JsonSerializer.Serialize(new { ClassId = classId, TeacherId = teacherId }),
                Encoding.UTF8,
                "application/json"
            );

            var response = await _httpClient.PostAsync("TeacherApi/accept-class", content);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };

            var json = await response.Content.ReadAsStringAsync();

            try
            {
                var obj = JsonSerializer.Deserialize<Dictionary<string, string>>(json, options);
                if (response.IsSuccessStatusCode)
                    TempData["Success"] = obj != null && obj.ContainsKey("message") ? obj["message"] : "Nhận lớp thành công";
                else
                    TempData["Error"] = obj != null && obj.ContainsKey("message") ? obj["message"] : "Nhận lớp thất bại";
            }
            catch
            {
                TempData["Error"] = "Nhận lớp thất bại";
            }

            return RedirectToAction("AcceptClass", new { teacherId });
        }
        [HttpGet("Teacher/Attendance/{classId}")]
        public IActionResult Attendance(int classId)
        {
            ViewBag.ClassId = classId;
            return View();
        }



        [HttpPost]
        // Lưu tạm thời điểm danh vào Session
        public IActionResult SaveTempAttendance(int sessionId, int studentId, string status)
        {
            var attendances = HttpContext.Session.GetObject<List<AttendanceDto>>("TempAttendances") ?? new List<AttendanceDto>();

            var existing = attendances.FirstOrDefault(a => a.SessionId == sessionId && a.StudentId == studentId);
            if (existing != null) existing.Status = status;
            else attendances.Add(new AttendanceDto { SessionId = sessionId, StudentId = studentId, Status = status });

            HttpContext.Session.SetObject("TempAttendances", attendances);
            return Ok();
        }

      
        [HttpPost]
        public async Task<IActionResult> SaveAttendance(int classId)
        {
            // Lấy danh sách từ Session
            var sessionData = HttpContext.Session.GetString("AttendanceList");
            if (string.IsNullOrEmpty(sessionData))
            {
                TempData["Error"] = "Không có dữ liệu điểm danh trong session!";
                return RedirectToAction("Attendance", new { classId });
            }

            var sessions = JsonSerializer.Deserialize<List<ClassSessionWithStudentsDto>>(sessionData);

            // Cập nhật Status theo form
            foreach (var session in sessions)
            {
                foreach (var student in session.Students)
                {
                    var key = $"status-{student.StudentId}-{session.SessionId}";
                    if (Request.Form.TryGetValue(key, out var value))
                    {
                        student.Status = value.ToString();
                    }
                    else
                    {
                        student.Status = "Absent"; // mặc định nếu chưa chọn
                    }
                }
            }

            // Chuyển sang AttendanceCreateDto để lưu
            var attendances = sessions.SelectMany(s => s.Students.Select(st => new AttendanceCreateDto
            {
                StudentId = st.StudentId,
                SessionId = s.SessionId,
                Status = st.Status,
                MarkedAt = DateTime.Now
            })).ToList();

            await _httpClient.PostAsJsonAsync("TeacherApi/attendance", attendances);

            TempData["Success"] = "Điểm danh đã được lưu!";
            return RedirectToAction("Attendance", new { classId });
        }



    }

    public class AttendanceCreateDto
    {
        public int SessionId { get; set; }
        public int StudentId { get; set; }
        public string Status { get; set; }

        public DateTime MarkedAt { get; set; } = DateTime.UtcNow;
    }

    public class StudentAttendanceDto
    {
        public int StudentId { get; set; }
        public string UserName { get; set; }
        public string Status { get; set; } // Present, Absent, Late
    }

    public class AttendanceDto
    {
        public int SessionId { get; set; }
        public int StudentId { get; set; }
        public string Status { get; set; }
    }

    public class TeacherDashboardDto
    {
        public TeacherDto Teacher { get; set; }
        public int TotalClasses { get; set; }
        public List<ClassDto> UpcomingClasses { get; set; }
    }

    public class TeacherDto
    {
        public int AccountId { get; set; }
        public string UserName { get; set; }
        public string AccountName { get; set; }
        public string UserPhone { get; set; }
    }
}
