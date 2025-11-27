// <copyright file="EmailSenderService.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Domain.Model;
using EmailService.Services.Interfaces;

namespace EmailService.Services.Services
{
    /// <summary>
    /// Service responsible for sending emails.
    /// </summary>
    public class EmailSenderService : IEmailSenderService
    {
        /// <summary>
        /// Sends an email asynchronously based on the provided request.
        /// </summary>
        /// <param name="request">The email request containing details such as recipient, subject, and body.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating whether the email was sent successfully.</returns>
        public async Task<bool> SendAsync(EmailRequest request)
        {
            // TEMPORARY MOCK IMPLEMENTATION
            await Task.Delay(10);
            return true;
        }
    }
}
