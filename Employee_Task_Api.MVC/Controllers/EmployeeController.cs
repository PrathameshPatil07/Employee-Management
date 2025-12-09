using Employee_Task_Api.MVC.Models;
using Microsoft.AspNetCore.Mvc;
using QuestPDF.Fluent;
using System.Net.Http.Headers;

namespace Employee_Task_Api.MVC.Controllers
{
    public class EmployeeController : Controller
    {

        private readonly HttpClient _httpClient;
        private readonly string _apiBaseUrl = "https://localhost:7167/api/";

        public EmployeeController(IHttpClientFactory httpClientFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _httpClient.BaseAddress = new Uri(_apiBaseUrl);
            _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public async Task<IActionResult> Index()
        {
            try
            {
                var employee = await _httpClient.GetFromJsonAsync<List<EmployeeVM>>("Employee");
                return View(employee ?? new List<EmployeeVM>());
            }
            catch (Exception ex)
            {
                return View(new List<EmployeeVM>());
            }
        }

        public async Task<IActionResult> Create()
        {
            var model = new EmployeeVM();
            await LoadLocationsAsync(model);
            model.Qualifications.Add(new QualificationVM());
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EmployeeVM model)
        {
            if (!ModelState.IsValid)
            {
                await LoadLocationsAsync(model);
                return View(model);
            }

            using var form = new MultipartFormDataContent();

            form.Add(new StringContent(model.FirstName ?? ""), "FirstName");
            form.Add(new StringContent(model.LastName ?? ""), "Lastname");
            form.Add(new StringContent(model.Email ?? ""), "Email");
            form.Add(new StringContent(model.Phone ?? ""), "Phone");
            form.Add(new StringContent(model.Address ?? ""), "Address");
            form.Add(new StringContent(model.CountryId.ToString()), "CountryId");
            form.Add(new StringContent(model.StateId.ToString()), "StateId");
            form.Add(new StringContent(model.CityId.ToString()), "CityId");

            if (model.PhotoFile != null)
            {
                var stream = new StreamContent(model.PhotoFile.OpenReadStream());
                stream.Headers.ContentType = new MediaTypeHeaderValue(model.PhotoFile.ContentType);
                form.Add(stream, "Photo", model.PhotoFile.FileName);
            }

            for (int i = 0; i < model.Qualifications.Count; i++)
            {
                var q = model.Qualifications[i];
                form.Add(new StringContent(q.PassingYear.ToString()), $"Qualifications[{i}].PassingYear");
                form.Add(new StringContent(q.Percentage.ToString()), $"Qualifications[{i}].Percentage");
                form.Add(new StringContent(q.CollegeName ?? ""), $"Qualifications[{i}].CollegeName");

                if (q.ImageFile != null)
                {
                    var qstream = new StreamContent(q.ImageFile.OpenReadStream());
                    qstream.Headers.ContentType = new MediaTypeHeaderValue(q.ImageFile.ContentType);
                    form.Add(qstream, $"Qualifications[{i}].ImageFile", q.ImageFile.FileName);
                }
            }

            var response = await _httpClient.PostAsync("Employee", form);
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Employee added successfully!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Error adding employee: " + await response.Content.ReadAsStringAsync());
            await LoadLocationsAsync(model);
            return View(model);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _httpClient.GetFromJsonAsync<EmployeeVM>($"Employee/{id}");
            if (employee == null) return NotFound();

            ViewBag.ApiBaseUrl = "https://localhost:7167";

            await LoadLocationsAsync(employee);
            return View(employee);
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, EmployeeVM model)
        {
            if (!ModelState.IsValid)
            {
                await LoadLocationsAsync(model);
                return View(model);
            }

            using var form = new MultipartFormDataContent();

            form.Add(new StringContent(model.EmployeeId.ToString()), "EmployeeId");
            form.Add(new StringContent(model.FirstName ?? ""), "FirstName");
            form.Add(new StringContent(model.LastName ?? ""), "LastName");
            form.Add(new StringContent(model.Email ?? ""), "Email");
            form.Add(new StringContent(model.Phone ?? ""), "Phone");
            form.Add(new StringContent(model.Address ?? ""), "Address");
            form.Add(new StringContent(model.CountryId.ToString()), "CountryId");
            form.Add(new StringContent(model.StateId.ToString()), "StateId");
            form.Add(new StringContent(model.CityId.ToString()), "CityId");

            if (model.PhotoFile != null)
            {
                var stream = new StreamContent(model.PhotoFile.OpenReadStream());
                stream.Headers.ContentType = new MediaTypeHeaderValue(model.PhotoFile.ContentType);
                form.Add(stream, "Photo", model.PhotoFile.FileName);
            }

            for (int i = 0; i < model.Qualifications.Count; i++)
            {
                var q = model.Qualifications[i];
                form.Add(new StringContent(q.QualificationId.ToString()), $"Qualifications[{i}].QualificationId");
                form.Add(new StringContent(q.QualificationListId.ToString()), $"Qualifications[{i}].QualificationListId");
                form.Add(new StringContent(q.PassingYear.ToString()), $"Qualifications[{i}].PassingYear");
                form.Add(new StringContent(q.Percentage.ToString()), $"Qualifications[{i}].Percentage");
                form.Add(new StringContent(q.CollegeName ?? ""), $"Qualifications[{i}].CollegeName");

                if (q.ImageFile != null)
                {
                    var qStream = new StreamContent(q.ImageFile.OpenReadStream());
                    qStream.Headers.ContentType = new MediaTypeHeaderValue(q.ImageFile.ContentType);
                    form.Add(qStream, $"Qualifications[{i}].ImageFile", q.ImageFile.FileName);
                }
            }
            var response = await _httpClient.PutAsync($"Employee/{id}", form);
            if (response.IsSuccessStatusCode)
            {
                TempData["SuccessMessage"] = "Employee updated successfully!";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError("", "Error updating employee: " + await response.Content.ReadAsStringAsync());
            await LoadLocationsAsync(model);
            return View(model);
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            var response = await _httpClient.DeleteAsync($"Employee/{id}");
            TempData["SuccessMessage"] = response.IsSuccessStatusCode ? "Employee deleted successfully!" : "Error deleting employee.";
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Details(int id)
        {
            var employee = await _httpClient.GetFromJsonAsync<EmployeeVM>($"Employee/{id}");
            if (employee == null)
                return NotFound();
            // ✅ Pass API base URL to the view (for image paths)
            ViewBag.ApiBaseUrl = "https://localhost:7236";


            return View(employee);
        }


        private async Task LoadLocationsAsync(EmployeeVM model)
        {
            try
            {
                var countries = await _httpClient.GetFromJsonAsync<List<CountryVM>>("Location/countries");
                model.Countries = countries ?? new List<CountryVM>();

                model.States = model.CountryId > 0
                    ? await _httpClient.GetFromJsonAsync<List<StateVM>>($"Location/states/{model.CountryId}") ?? new List<StateVM>()
                    : new List<StateVM>();

                model.Cities = (model.CountryId > 0 && model.StateId > 0)
                    ? await _httpClient.GetFromJsonAsync<List<CityVM>>($"Location/cities/{model.CountryId}/{model.StateId}") ?? new List<CityVM>()
                    : new List<CityVM>();

            }
            catch
            {
                model.Countries = new List<CountryVM>();
                model.States = new List<StateVM>();
                model.Cities = new List<CityVM>();
            }

        }

        [HttpGet]
        public async Task<IActionResult> DownloadPdf(int id)
        {
            var employee = await _httpClient.GetFromJsonAsync<EmployeeVM>($"Employee/{id}");
            if (employee == null)
                return NotFound();

            // EMPLOYEE PHOTO
            byte[]? employeePhotoBytes = null;
            if (!string.IsNullOrEmpty(employee.Photo))
            {
                var photoUrl = "https://localhost:7167" + employee.Photo;
                employeePhotoBytes = await new HttpClient().GetByteArrayAsync(photoUrl);
            }

            var pdf = QuestPDF.Fluent.Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Margin(30);

                    // HEADER
                    page.Header()
                        .Text($"Employee Details - {employee.FirstName} {employee.LastName}")
                        .FontSize(24)
                        .Bold();

                    page.Content().Column(col =>
                    {
                        col.Spacing(20);

                        // 🔵 EMPLOYEE DETAILS + PHOTO
                        col.Item().Row(row =>
                        {
                            row.RelativeItem().Column(left =>
                            {
                                left.Spacing(10);
                                left.Item().Text($"Name: {employee.FirstName} {employee.LastName}").FontSize(14);
                                left.Item().Text($"Email: {employee.Email}").FontSize(14);
                                left.Item().Text($"Phone: {employee.Phone}").FontSize(14);
                                left.Item().Text($"Address: {employee.Address}").FontSize(14);
                            });

                            if (employeePhotoBytes != null)
                            {
                                row.ConstantItem(150).Column(photo =>
                                {
                                    photo.Item()
                                         .Height(150)
                                         .Width(130)
                                         .Image(employeePhotoBytes)
                                         .FitArea();
                                });
                            }
                        });

                        // -------------------------------
                        // QUALIFICATION TABLE TITLE
                        // -------------------------------
                        col.Item().PaddingTop(10)
                            .Text("Qualification Details")
                            .FontSize(20)
                            .Bold();

                        // -------------------------------
                        // QUALIFICATION TABLE HEADER
                        // -------------------------------
                        col.Item().Row(header =>
                        {
                            header.RelativeItem().Text("Qualification").Bold();
                            header.RelativeItem().Text("College Name").Bold();
                            header.RelativeItem().Text("Passing Year").Bold();
                            header.RelativeItem().Text("Percentage").Bold();
                            header.ConstantItem(120).Text("Image").Bold();
                        });

                        col.Item().LineHorizontal(1);

                        // -------------------------------
                        // QUALIFICATION TABLE ROWS
                        // -------------------------------
                        foreach (var q in employee.Qualifications)
                        {
                            col.Item().Row(row =>
                            {
                                row.RelativeItem().Text(q.QualificationName);
                                row.RelativeItem().Text(q.CollegeName);
                                row.RelativeItem().Text(q.PassingYear.ToString());
                                row.RelativeItem().Text($"{q.Percentage}%");

                                if (!string.IsNullOrEmpty(q.Image))
                                {
                                    var qUrl = "https://localhost:7167" + q.Image;
                                    var qBytes = new HttpClient().GetByteArrayAsync(qUrl).Result;

                                    row.ConstantItem(120).Height(80).Image(qBytes).FitArea();
                                }
                                else
                                {
                                    row.ConstantItem(120).Text("-");
                                }
                            });

                            col.Item().LineHorizontal(1);
                        }
                    });
                });
            }).GeneratePdf();

            return File(pdf, "application/pdf", $"Employee_{employee.EmployeeId}.pdf");
        }

    }
}
