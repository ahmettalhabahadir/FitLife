using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using FitLife.Models;
using FitLife.Services;

namespace FitLife.Controllers
{
    [Authorize(Policy = "AdminOnly")]
    public class AdminController : Controller
    {
        private readonly IUserService _userService;
        private readonly IServiceService _serviceService;
        private readonly ITrainerService _trainerService;
        private readonly IAppointmentService _appointmentService;
        private readonly ILogger<AdminController> _logger;

        public AdminController(
            IUserService userService,
            IServiceService serviceService,
            ITrainerService trainerService,
            IAppointmentService appointmentService,
            ILogger<AdminController> logger)
        {
            _userService = userService;
            _serviceService = serviceService;
            _trainerService = trainerService;
            _appointmentService = appointmentService;
            _logger = logger;
        }

        public async Task<IActionResult> Dashboard(string tab = "dashboard")
        {
            ViewBag.ActiveTab = tab;

            var services = await _serviceService.GetServicesAsync();
            var trainers = await _trainerService.GetTrainersAsync();
            var appointments = await _appointmentService.GetAppointmentsAsync();
            var users = await _userService.GetUsersAsync();

            ViewBag.Services = services;
            ViewBag.Trainers = trainers;
            ViewBag.Appointments = appointments;
            ViewBag.Users = users;

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddService(Service service)
        {
            if (ModelState.IsValid)
            {
                await _serviceService.AddServiceAsync(service);
            }
            return RedirectToAction("Dashboard", new { tab = "services" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteService(string id)
        {
            await _serviceService.DeleteServiceAsync(id);
            return RedirectToAction("Dashboard", new { tab = "services" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AddUser(User user, string password)
        {
            if (ModelState.IsValid && !string.IsNullOrEmpty(password))
            {
                user.PasswordHash = password; // Will be hashed in service
                await _userService.RegisterAsync(user);
            }
            return RedirectToAction("Dashboard", new { tab = "users" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            await _userService.DeleteUserAsync(id);
            return RedirectToAction("Dashboard", new { tab = "users" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateAppointmentStatus(string id, AppointmentStatus status)
        {
            await _appointmentService.UpdateAppointmentStatusAsync(id, status);
            return RedirectToAction("Dashboard", new { tab = "appointments" });
        }
    }
}
