// <copyright file="IEmailSenderService.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Domain.Model;

namespace EmailService.Services.Interfaces
{
    /// <summary>
    /// Defines the contract for an email sender service.
    /// </summary>
    public interface IEmailSenderService
    {
        /// <summary>
        /// Sends an email asynchronously based on the provided email request.
        /// </summary>
        /// <param name="request">The email request containing details such as recipient, subject, and body.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a boolean indicating whether the email was sent successfully.</returns>
        Task<bool> SendAsync(EmailRequest request);
    }
}
