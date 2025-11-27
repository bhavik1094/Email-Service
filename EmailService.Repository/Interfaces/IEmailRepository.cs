// <copyright file="IEmailRepository.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Domain.Model;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace EmailService.Repository.Interfaces
{
    /// <summary>
    /// Defines the contract for the email repository to manage email outbox operations.
    /// </summary>
    public interface IEmailRepository
    {
        /// <summary>
        /// Creates a new email record in the outbox.
        /// </summary>
        /// <param name="email">The email to be added to the outbox.</param>
        /// <param name="ct">The cancellation token to cancel the operation.</param>
        /// <returns>The created email outbox record.</returns>
        Task<EmailOutbox> CreateAsync(EmailOutbox email, CancellationToken ct);

        /// <summary>
        /// Retrieves an email record from the outbox by its message ID.
        /// </summary>
        /// <param name="messageId">The unique message ID of the email.</param>
        /// <param name="ct">The cancellation token to cancel the operation.</param>
        /// <returns>The email outbox record if found; otherwise, null.</returns>
        Task<EmailOutbox?> GetByMessageIdAsync(string messageId, CancellationToken ct);

        /// <summary>
        /// Updates an existing email record in the outbox.
        /// </summary>
        /// <param name="email">The email record to update.</param>
        /// <param name="ct">The cancellation token to cancel the operation.</param>
        /// <returns>A task that represents the asynchronous operation.</returns>
        Task UpdateAsync(EmailOutbox email, CancellationToken ct);

        /// <summary>
        /// Retrieves a list of pending emails from the outbox.
        /// </summary>
        /// <param name="ct">The cancellation token to cancel the operation.</param>
        /// <returns>A list of pending email outbox records.</returns>
        Task<List<EmailOutbox>> GetPendingEmailsAsync(CancellationToken ct);
    }
}
