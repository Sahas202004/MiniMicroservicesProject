using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Options;
using MimeKit;
using NotificationService.Configuration;
using NotificationService.Data;
using NotificationService.Events.NotificationService.Events;
using NotificationService.Models;
using NotificationService.Services.Interface;
using System.Runtime;
using System.Runtime.CompilerServices;


namespace NotificationService.Services.Implementation
{
    public class EmailService : IEmailService
    {
        private readonly NotificationDbContext _context;
        private readonly EmailSettings _settings;

        public EmailService(NotificationDbContext context,IOptions<EmailSettings> options)
        {
            _context = context;
            _settings = options.Value;
        }

        public async Task SaveEmailLogAsync(EmailLog emailLog)
        {
            if (emailLog == null)
            {
                throw new ArgumentNullException(nameof(emailLog));
            }

            await _context.EmailLogs.AddAsync(emailLog);
            await _context.SaveChangesAsync();
        }

        public async Task SendEmailAsync(EmailLog emailLog, OrderPlacedEvent orderPlacedEvent)
        {
            try
            {
                var message = new MimeMessage();

                message.From.Add(new MailboxAddress(
                    _settings.FromName,
                    _settings.FromEmail));

                message.To.Add(MailboxAddress.Parse(emailLog.ToEmail));

                message.Subject = "🎉 Your Order Has Been Confirmed";

                var htmlBody = $@"
<!DOCTYPE html>
<html>
<head>
<style>
body {{
    font-family: Arial, Helvetica, sans-serif;
    background:#f5f5f5;
    padding:20px;
}}

.container {{
    max-width:700px;
    margin:auto;
    background:white;
    border-radius:10px;
    overflow:hidden;
    box-shadow:0 2px 10px rgba(0,0,0,.15);
}}

.header {{
    background:#0d6efd;
    color:white;
    text-align:center;
    padding:25px;
}}

.content {{
    padding:25px;
}}

.summary {{
    background:#f8f9fa;
    border-radius:8px;
    padding:15px;
    margin-bottom:20px;
}}

table {{
    width:100%;
    border-collapse:collapse;
}}

th {{
    background:#0d6efd;
    color:white;
    padding:12px;
}}

td {{
    padding:12px;
    border-bottom:1px solid #ddd;
    text-align:center;
}}

.footer {{
    background:#f1f1f1;
    text-align:center;
    padding:20px;
    color:#666;
}}
</style>
</head>

<body>

<div class='container'>

<div class='header'>
<h1>🎉 Order Confirmed</h1>
<p>Thank you for shopping with ShoppingApp</p>
</div>

<div class='content'>

<h2>Hello!</h2>

<p>Your order has been placed successfully.</p>

<div class='summary'>

<p><strong>Order Id:</strong> {orderPlacedEvent.OrderId}</p>

<p><strong>Customer Id:</strong> {orderPlacedEvent.CustomerId}</p>

<p><strong>Email:</strong> {orderPlacedEvent.CustomerEmail}</p>

<p><strong>Order Date:</strong> {orderPlacedEvent.CreatedAt:dd MMM yyyy hh:mm tt}</p>

<p><strong>Total Amount:</strong> ₹{orderPlacedEvent.TotalAmount:N2}</p>

</div>

<h3>Items Ordered</h3>

<table>

<tr>
<th>Product</th>
<th>Quantity</th>
<th>Price</th>
<th>Total</th>
</tr>

{string.Join("", orderPlacedEvent.Items.Select(x => $@"
<tr>
<td>{x.ProductName}</td>
<td>{x.Quantity}</td>
<td>₹{x.PriceAtPurchase:N2}</td>
<td>₹{(x.Quantity * x.PriceAtPurchase):N2}</td>
</tr>
"))}

</table>

<h2 style='text-align:right;margin-top:20px'>
Grand Total : ₹{orderPlacedEvent.TotalAmount:N2}
</h2>

</div>

<div class='footer'>

<p><strong>ShoppingApp</strong></p>

<p>Your order is now being processed.</p>

<p>You will receive another email once it has been shipped.</p>

<p>This is an automated email. Please do not reply.</p>

</div>

</div>

</body>
</html>";

                message.Body = new TextPart("html")
                {
                    Text = htmlBody
                };

                using var smtp = new SmtpClient();

                await smtp.ConnectAsync(
                    _settings.Host,
                    _settings.Port,
                    SecureSocketOptions.StartTls);

                await smtp.AuthenticateAsync(
                    _settings.Username,
                    _settings.Password);

                await smtp.SendAsync(message);

                await smtp.DisconnectAsync(true);

                emailLog.Status = "Sent";
                emailLog.SentAt = DateTime.UtcNow;

                _context.EmailLogs.Update(emailLog);
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                emailLog.Status = "Failed";
                emailLog.ErrorMessage = ex.Message;

                _context.EmailLogs.Update(emailLog);
                await _context.SaveChangesAsync();

                throw;
            }
        }
    }
}