using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;

namespace FCFootball.Services
{
	public class SmtpEmailService
	{
		private readonly IConfiguration Configuration;

		public SmtpEmailService(IConfiguration configuration)
		{
			Configuration = configuration;
		}

		public async Task SendEmailAsync(string to, string subject, string body)
		{
			var from = Configuration["Smtp:From"];
			var host = Configuration["Smtp:Host"];
			var port = int.Parse(Configuration["Smtp:Port"]);

			using var client = new SmtpClient(host, port);
			client.DeliveryMethod = SmtpDeliveryMethod.Network;

			var message = new MailMessage(from, to, subject, body);
			await client.SendMailAsync(message);
		}
	}
}
