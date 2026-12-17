using WebApplication2.Mail_helper;

namespace WebApplication2.Services.Interfaces
{
    public interface IMailService
    {
        Task SendMail(Email  email);
    }
}
