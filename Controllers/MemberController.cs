using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FitLife.Models;
using FitLife.Models.ViewModels;
using FitLife.Services;
using System.Security.Claims;

namespace FitLife.Controllers
{
    [Authorize]
    public class MemberController : Controller
    {
        private readonly IAppointmentService _appointmentService;
        private readonly IServiceService _serviceService;
        private readonly ITrainerService _trainerService;
        private readonly IAIService _aiService;
        private readonly IUserService _userService;
        private readonly ILogger<MemberController> _logger;

        public MemberController(
            IAppointmentService appointmentService,
            IServiceService serviceService,
            ITrainerService trainerService,
            IAIService aiService,
            IUserService userService,
            ILogger<MemberController> logger)
        {
            _appointmentService = appointmentService;
            _serviceService = serviceService;
            _trainerService = trainerService;
            _aiService = aiService;
            _userService = userService;
            _logger = logger;
        }

        public async Task<IActionResult> Dashboard(string tab = "appointments")
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            ViewBag.ActiveTab = tab;

            var appointments = await _appointmentService.GetMemberAppointmentsAsync(userId);
            var services = await _serviceService.GetServicesAsync();
            var trainers = await _trainerService.GetTrainersAsync();
            var user = await _userService.GetUserByIdAsync(userId);

            ViewBag.Appointments = appointments;
            ViewBag.Services = services;
            ViewBag.Trainers = trainers;
            ViewBag.User = user;

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> GetAvailableTrainers(DateTime dateTime, string? serviceId = null)
        {
            var trainers = await _trainerService.GetAvailableTrainersAsync(dateTime, serviceId);
            return Json(trainers.Select(t => new
            {
                id = t.Id,
                firstName = t.FirstName,
                lastName = t.LastName,
                availability = t.Availability,
                photoUrl = t.PhotoUrl
            }));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> BookAppointment(Appointment appointment)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId))
            {
                return Json(new { success = false, message = "Oturum bulunamadı." });
            }

            appointment.MemberId = userId;

            try
            {
                await _appointmentService.AddAppointmentAsync(appointment);
                return Json(new { success = true, message = "Randevunuz başarıyla oluşturuldu! Eğitmen onayı bekleniyor." });
            }
            catch (InvalidOperationException ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Randevu alınırken bir hata oluştu: {ex.Message}" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> GenerateAIPlan([FromBody] AIRequestViewModel model)
        {
            try
            {
                AIResponseViewModel result;

                if (model.InputType == "photo" && !string.IsNullOrEmpty(model.PhotoBase64))
                {
                    // Remove data URL prefix if present
                    var base64Data = model.PhotoBase64.Contains(",") 
                        ? model.PhotoBase64.Split(',')[1] 
                        : model.PhotoBase64;
                    result = await _aiService.GeneratePlanFromPhotoAsync(base64Data, model.Goal);
                }
                else
                {
                    result = await _aiService.GeneratePlanFromStatsAsync(
                        model.Age, model.Weight, model.Height, model.Gender, model.Goal);
                }

                return Json(result);
            }
            catch (Exception ex)
            {
                return Json(new AIResponseViewModel
                {
                    Success = false,
                    ErrorMessage = $"Plan oluşturulurken hata: {ex.Message}"
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> GenerateGoalImage([FromBody] AIRequestViewModel model)
        {
            try
            {
                var imageUrl = await _aiService.GenerateGoalImageAsync(
                    model.Gender, 
                    model.Goal, 
                    model.InputType == "photo" ? "current" : "average");
                
                if (!string.IsNullOrEmpty(imageUrl))
                {
                    return Json(new { success = true, imageUrl });
                }
                else
                {
                    return Json(new { success = false, message = "Görsel oluşturulamadı." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Görsel oluşturulurken hata: {ex.Message}" });
            }
        }
    }
}
