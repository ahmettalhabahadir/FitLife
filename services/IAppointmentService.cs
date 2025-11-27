using FitLife.Models;

namespace FitLife.Services
{
    public interface IAppointmentService
    {
        Task<List<Appointment>> GetAppointmentsAsync();
        Task<List<Appointment>> GetMemberAppointmentsAsync(string memberId);
        Task<Appointment?> GetAppointmentByIdAsync(string id);
        Task<Appointment> AddAppointmentAsync(Appointment appointment);
        Task UpdateAppointmentStatusAsync(string id, AppointmentStatus status);
    }
}
