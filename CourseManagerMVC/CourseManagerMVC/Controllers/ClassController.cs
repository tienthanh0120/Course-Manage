
using CourseManagerMVC.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Net.Http;
using System.Text;
using System.Text.Json;

namespace CourseManagerMVC.Controllers
{
    public class ClassController : Controller
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiUrl = "https://localhost:7074/api/ClassApi"; // 🔗 API base

        public ClassController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
        }

        // GET: /Class
        public async Task<IActionResult> Index(string? keyword, int? subjectId, string? classcode)
        {
            ViewBag.Subjects = await GetSubjects();

            var queryParams = new List<string>();

            if (!string.IsNullOrEmpty(keyword))
                queryParams.Add($"Keyword={keyword}");
            if (!string.IsNullOrEmpty(classcode))
                queryParams.Add($"classcode={classcode}");
            if (subjectId.HasValue)
                queryParams.Add($"subjectid={subjectId}");

            var url = _apiUrl + "/search";
            if (queryParams.Any())
                url += "?" + string.Join("&", queryParams);

            var response = await _httpClient.GetAsync(url);

            if (!response.IsSuccessStatusCode)
                return View(new List<Class>());

            var json = await response.Content.ReadAsStringAsync();
            var classes = JsonSerializer.Deserialize<List<Class>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            return View(classes);
        }


        // 📚 Lấy danh sách môn học
        private async Task<List<Subject>> GetSubjects()
        {
            var response = await _httpClient.GetAsync("https://localhost:7074/api/SubjectApi");
            if (!response.IsSuccessStatusCode) return new List<Subject>();

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<List<Subject>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            })!;
        }

        // GET: /Class/Create
        public async Task<IActionResult> Create()
        {
            ViewBag.Subjects = new SelectList(await GetSubjects(), "SubjectId", "SubjectName");
            return View();
        }

        // POST: /Class/Create
        [HttpPost]
        public async Task<IActionResult> Create(ClassCreateDto model)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Subjects = new SelectList(await GetSubjects(), "SubjectId", "SubjectName");
                return View(model);
            }

            // ✅ Map sang DTO
            var dto = new ClassCreateDto
            {
                ClassCode = model.ClassCode,
                SubjectId = model.SubjectId,
                Slot = model.Slot,
                ClassEmpty = model.ClassEmpty,
                StartDate = model.StartDate,
                EndDate = model.EndDate,
                DaySlot1 = model.DaySlot1,
                DaySlot2 = model.DaySlot2,
                StartTime = model.StartTime,
                EndTime = model.EndTime
            };

            var json = JsonSerializer.Serialize(dto);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(_apiUrl, content);

            if (response.IsSuccessStatusCode)
            {
                return RedirectToAction(nameof(Index));
            }

            // ✅ Xử lý lỗi trả về từ API
            var errorMessage = await response.Content.ReadAsStringAsync();

            try
            {
                var problem = JsonSerializer.Deserialize<ValidationProblemDetails>(
                    errorMessage,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }
                );

                if (problem?.Errors != null)
                {
                    foreach (var kvp in problem.Errors)
                    {
                        foreach (var err in kvp.Value)
                        {
                            ModelState.AddModelError(kvp.Key, err);
                        }
                    }
                }
                else
                {
                    ModelState.AddModelError("", errorMessage);
                }
            }
            catch
            {
                ModelState.AddModelError("", errorMessage);
            }

            ViewBag.Subjects = new SelectList(await GetSubjects(), "SubjectId", "SubjectName");
            return View(model);
        }



        

        // POST: /Class/Edit/5
        [HttpGet]
        public async Task<IActionResult> Update(int id)
        {


            ViewBag.ClassId = id;
            return View();
        }

        // GET: /Class/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.GetAsync($"{_apiUrl}/{id}");
            if (!response.IsSuccessStatusCode) return NotFound();

            var json = await response.Content.ReadAsStringAsync();
            var cls = JsonSerializer.Deserialize<Class>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

            return View(cls);
        }

        // POST: /Class/Delete/5
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var response = await _httpClient.DeleteAsync($"{_apiUrl}/{id}");
            if (response.IsSuccessStatusCode)
                return RedirectToAction(nameof(Index));

            ModelState.AddModelError("", "Không thể hủy lớp học.");
            return RedirectToAction(nameof(Index));
        }
    }
}
