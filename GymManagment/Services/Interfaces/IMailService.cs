using GymManagment.MailHelper;

namespace GymManagment.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(Email email, CancellationToken ct = default);
    }
}