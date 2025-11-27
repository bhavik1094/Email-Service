// <copyright file="IEmailService.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Domain.Model;
using System.Threading;
using System.Threading.Tasks;

namespace EmailService.Services.Interfaces
{
    /// <summary>
    /// Defines the contract for email-related operations.
    /// </summary>
    public interface IEmailService
    {
        /// <summary>
        /// Queues an email for sending asynchronously.
        /// </summary>
        /// <param name="request">The email request containing details such as recipient, subject, and body.</param>
        /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the unique identifier of the queued email.</returns>
        Task<string> QueueEmailAsync(EmailRequest request, CancellationToken ct);

        /// <summary>
        /// Retrieves an email from the outbox by its message ID asynchronously.
        /// </summary>
        /// <param name="messageId">The unique identifier of the email message.</param>
        /// <param name="ct">A cancellation token to observe while waiting for the task to complete.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains the email outbox entry if found; otherwise, null.</returns>
        Task<EmailOutbox?> GetByMessageIdAsync(string messageId, CancellationToken ct);
    }
}
