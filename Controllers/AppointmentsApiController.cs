using Microsoft.AspNetCore.Mvc;
using FitLife.Services;
using FitLife.Models;
using System.Security.Claims;

namespace FitLife.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AppointmentsApiController : ControllerBase
    {
        private readonly IAppointmentService _appointmentService;
        private readonly ILogger<AppointmentsApiController> _logger;

        public AppointmentsApiController(
            IAppointmentService appointmentService,
            ILogger<AppointmentsApiController> logger)
        {
            _appointmentService = appointmentService;
            _logger = logger;
        }

        /// <summary>
        /// Üye randevularını getirir (LINQ sorgusu ile filtreleme)
        /// </summary>
        /// <param name="memberId">Üye ID'si (opsiyonel - eğer belirtilmezse, giriş yapmış kullanıcının randevuları getirilir)</param>
        /// <returns>Üye randevu listesi</returns>
        [HttpGet("member/{memberId?}")]
        [ProducesResponseType(typeof(List<Appointment>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetMemberAppointments(string? memberId = null)
        {
            try
            {
                // Eğer memberId belirtilmemişse, giriş yapmış kullanıcının ID'sini kullan
                if (string.IsNullOrEmpty(memberId))
                {
                    var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
                    if (string.IsNullOrEmpty(userId))
                    {
                        return BadRequest(new { error = "memberId parametresi gereklidir veya giriş yapmış olmalısınız" });
                    }
                    memberId = userId;
                }

                // LINQ sorgusu ile üye randevularını getir (DateTime'a göre azalan sırada)
                // GetMemberAppointmentsAsync içinde LINQ Where, OrderByDescending sorguları kullanılıyor
                var appointments = await _appointmentService.GetMemberAppointmentsAsync(memberId);

                return Ok(new
                {
                    memberId = memberId,
                    count = appointments.Count,
                    appointments = appointments
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Üye randevuları getirilirken hata oluştu");
                return StatusCode(500, new { error = "Randevular getirilirken bir hata oluştu", message = ex.Message });
            }
        }

        /// <summary>
        /// Tüm randevuları getirir (Admin için)
        /// </summary>
        /// <returns>Randevu listesi</returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<Appointment>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllAppointments()
        {
            try
            {
                // LINQ sorgusu ile tüm randevuları getir (DateTime'a göre azalan sırada)
                var appointments = await _appointmentService.GetAppointmentsAsync();

                return Ok(new
                {
                    count = appointments.Count,
                    appointments = appointments
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Randevular getirilirken hata oluştu");
                return StatusCode(500, new { error = "Randevular getirilirken bir hata oluştu", message = ex.Message });
            }
        }

        /// <summary>
        /// Belirli bir randevuyu ID'ye göre getirir
        /// </summary>
        /// <param name="id">Randevu ID'si</param>
        /// <returns>Randevu bilgisi</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Appointment), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAppointmentById(string id)
        {
            try
            {
                var appointment = await _appointmentService.GetAppointmentByIdAsync(id);

                if (appointment == null)
                {
                    return NotFound(new { error = "Randevu bulunamadı" });
                }

                return Ok(appointment);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Randevu getirilirken hata oluştu");
                return StatusCode(500, new { error = "Randevu getirilirken bir hata oluştu", message = ex.Message });
            }
        }
    }
}

