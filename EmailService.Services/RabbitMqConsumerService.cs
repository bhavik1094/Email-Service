// <copyright file="RabbitMqConsumerService.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Domain.Model;
using EmailService.Repository.Interfaces;
using EmailService.Services.Interfaces;
using MassTransit;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Mail;

/// <summary>
/// Service responsible for consuming RabbitMQ messages and processing email sending.
/// </summary>
public class RabbitMqConsumerService : IRabbitMqConsumerService
{
    private readonly IEmailRepository repository;
    private readonly ILogger<RabbitMqConsumerService> logger;
    private readonly IConfiguration config;

    /// <summary>
    /// Initializes a new instance of the <see cref="RabbitMqConsumerService"/> class.
    /// </summary>
    /// <param name="repository">The email repository.</param>
    /// <param name="logger">The logger instance.</param>
    /// <param name="config">The configuration instance.</param>
    public RabbitMqConsumerService(
        IEmailRepository repository,
        ILogger<RabbitMqConsumerService> logger,
        IConfiguration config)
    {
        this.repository = repository;
        this.logger = logger;
        this.config = config;
    }

    /// <summary>
    /// Consumes a RabbitMQ message and processes the email sending.
    /// </summary>
    /// <param name="context">The consume context containing the message.</param>
    /// <returns>A task representing the asynchronous operation.</returns>
    public async Task Consume(ConsumeContext<EmailQueued> context)
    {
        var email = await this.repository.GetByMessageIdAsync(
            context.Message.MessageId,
            context.CancellationToken);

        if (email == null)
        {
            this.logger.LogWarning("Email not found in DB");
            return;
        }

        try
        {
            var smtpHost = this.config["Smtp:Host"]
                ?? throw new ArgumentNullException("Smtp:Host is missing");

            var smtpPortString = this.config["Smtp:Port"]
                ?? throw new ArgumentNullException("Smtp:Port is missing");

            var smtpFrom = this.config["Smtp:From"]
                ?? throw new ArgumentNullException("Smtp:From is missing");

            var smtpUser = this.config["Smtp:Username"]
                ?? throw new ArgumentNullException("Smtp:Username is missing");

            var smtpPass = this.config["Smtp:Password"]
                ?? throw new ArgumentNullException("Smtp:Password is missing");

            var smtp = new SmtpClient(smtpHost)
            {
                Port = int.Parse(smtpPortString),
                Credentials = new NetworkCredential(smtpUser, smtpPass),
                EnableSsl = true,
            };

            var mail = new MailMessage
            {
                From = new MailAddress(smtpFrom),
                Subject = email.Subject,
                Body = string.IsNullOrEmpty(email.HtmlBody) ? email.TextBody : email.HtmlBody,
                IsBodyHtml = !string.IsNullOrEmpty(email.HtmlBody),
            };

            mail.To.Add(email.To);

            await smtp.SendMailAsync(mail);

            email.Status = EmailStatus.Sent;
            email.FailureReason = null;
            this.logger.LogInformation("Email sent successfully ✔");
        }
        catch (Exception ex)
        {
            email.Status = EmailStatus.Retrying;
            email.FailureReason = ex.Message;
            this.logger.LogError(ex, "SMTP Send Failed ❌");
        }

        await this.repository.UpdateAsync(email, context.CancellationToken);
    }
}
