namespace Gym_Project.Services.Interfaces
{
    public interface IMailService
    {
        Task SendEmailAsync(string to, string subject, string htmlBody);
    }
}