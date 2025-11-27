using Microsoft.AspNetCore.Mvc;
using FitLife.Services;
using FitLife.Models;

namespace FitLife.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrainersApiController : ControllerBase
    {
        private readonly ITrainerService _trainerService;
        private readonly ILogger<TrainersApiController> _logger;

        public TrainersApiController(
            ITrainerService trainerService,
            ILogger<TrainersApiController> logger)
        {
            _trainerService = trainerService;
            _logger = logger;
        }

        /// <summary>
        /// Tüm antrenörleri listeler (LINQ sorgusu ile filtreleme)
        /// </summary>
        /// <returns>Antrenör listesi</returns>
        [HttpGet]
        [ProducesResponseType(typeof(List<Trainer>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTrainers()
        {
            try
            {
                // LINQ sorgusu ile tüm antrenörleri getir (FirstName'e göre sıralı)
                var trainers = await _trainerService.GetTrainersAsync();
                
                return Ok(trainers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Antrenörler getirilirken hata oluştu");
                return StatusCode(500, new { error = "Antrenörler getirilirken bir hata oluştu", message = ex.Message });
            }
        }

        /// <summary>
        /// Belirli bir tarihte uygun antrenörleri getirir (LINQ sorgusu ile filtreleme)
        /// </summary>
        /// <param name="dateTime">Randevu tarihi ve saati (ISO 8601 formatında: 2024-01-15T10:00:00)</param>
        /// <param name="serviceId">Opsiyonel: Hizmet ID'si ile filtreleme</param>
        /// <returns>Uygun antrenör listesi</returns>
        [HttpGet("available")]
        [ProducesResponseType(typeof(List<Trainer>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> GetAvailableTrainers([FromQuery] string dateTime, [FromQuery] string? serviceId = null)
        {
            try
            {
                if (string.IsNullOrEmpty(dateTime))
                {
                    return BadRequest(new { error = "dateTime parametresi gereklidir (örn: 2024-01-15T10:00:00)" });
                }

                if (!DateTime.TryParse(dateTime, out DateTime parsedDateTime))
                {
                    return BadRequest(new { error = "Geçersiz tarih formatı. ISO 8601 formatında olmalıdır (örn: 2024-01-15T10:00:00)" });
                }

                // LINQ sorgusu ile belirli tarihte uygun antrenörleri getir
                // GetAvailableTrainersAsync içinde LINQ Where, Select, Any, Contains gibi sorgular kullanılıyor
                var availableTrainers = await _trainerService.GetAvailableTrainersAsync(parsedDateTime, serviceId);

                return Ok(new
                {
                    dateTime = parsedDateTime,
                    serviceId = serviceId,
                    count = availableTrainers.Count,
                    trainers = availableTrainers
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Uygun antrenörler getirilirken hata oluştu");
                return StatusCode(500, new { error = "Uygun antrenörler getirilirken bir hata oluştu", message = ex.Message });
            }
        }

        /// <summary>
        /// Belirli bir hizmete göre antrenörleri getirir (LINQ sorgusu ile filtreleme)
        /// </summary>
        /// <param name="serviceId">Hizmet ID'si</param>
        /// <returns>Antrenör listesi</returns>
        [HttpGet("by-service/{serviceId}")]
        [ProducesResponseType(typeof(List<Trainer>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetTrainersByService(string serviceId)
        {
            try
            {
                // LINQ sorgusu ile hizmete göre antrenörleri filtrele
                var trainers = await _trainerService.GetTrainersByServiceAsync(serviceId);
                
                return Ok(trainers);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Hizmete göre antrenörler getirilirken hata oluştu");
                return StatusCode(500, new { error = "Antrenörler getirilirken bir hata oluştu", message = ex.Message });
            }
        }

        /// <summary>
        /// Belirli bir antrenörü ID'ye göre getirir
        /// </summary>
        /// <param name="id">Antrenör ID'si</param>
        /// <returns>Antrenör bilgisi</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(Trainer), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetTrainerById(string id)
        {
            try
            {
                var trainer = await _trainerService.GetTrainerByIdAsync(id);
                
                if (trainer == null)
                {
                    return NotFound(new { error = "Antrenör bulunamadı" });
                }

                return Ok(trainer);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Antrenör getirilirken hata oluştu");
                return StatusCode(500, new { error = "Antrenör getirilirken bir hata oluştu", message = ex.Message });
            }
        }
    }
}

