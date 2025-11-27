// <copyright file="EmailService.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Domain.Model;
using EmailService.Repository.Interfaces;
using EmailService.Services.Interfaces;
using MassTransit;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace EmailService.Services.Services
{
    /// <summary>
    /// Provides services for managing and processing emails.
    /// </summary>
    public class EmailService : IEmailService
    {
        private readonly IEmailRepository repository;
        private readonly IPublishEndpoint publishEndpoint;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailService"/> class.
        /// </summary>
        /// <param name="repository">The repository for managing email data.</param>
        /// <param name="publishEndpoint">The endpoint for publishing messages to RabbitMQ.</param>
        public EmailService(IEmailRepository repository, IPublishEndpoint publishEndpoint)
        {
            this.repository = repository;
            this.publishEndpoint = publishEndpoint;
        }

        /// <summary>
        /// Queues an email by storing it in MongoDB and publishing a RabbitMQ message.
        /// </summary>
        /// <param name="request">The email request containing email details.</param>
        /// <param name="ct">The cancellation token to cancel the operation.</param>
        /// <returns>The message ID of the queued email.</returns>
        public async Task<string> QueueEmailAsync(EmailRequest request, CancellationToken ct)
        {
            // If messageId not provided → generate new
            var messageId = string.IsNullOrWhiteSpace(request.MessageId)
                ? Guid.NewGuid().ToString("n")
                : request.MessageId;

            // Check if email is already queued
            var existing = await this.repository.GetByMessageIdAsync(messageId, ct);
            if (existing != null)
            {
                return messageId;
            }

            // Build email object
            var email = new EmailOutbox
            {
                MessageId = messageId,
                To = request.To,
                From = request.From,
                Subject = request.Subject,
                HtmlBody = request.HtmlBody,
                TextBody = request.TextBody,
                Headers = request.Headers ?? new(),
                Status = EmailStatus.Queued,
                Attempt = 0,
                CreatedAt = DateTimeOffset.UtcNow,
            };

            // Save to MongoDB (Outbox pattern)
            await this.repository.CreateAsync(email, ct);

            // Publish to RabbitMQ
            await this.publishEndpoint.Publish(new EmailQueued(messageId), ct);

            return messageId;
        }

        /// <summary>
        /// Retrieves the email record by its message ID.
        /// </summary>
        /// <param name="messageId">The unique identifier of the email message.</param>
        /// <param name="ct">The cancellation token to cancel the operation.</param>
        /// <returns>The email record if found; otherwise, null.</returns>
        public Task<EmailOutbox?> GetByMessageIdAsync(string messageId, CancellationToken ct)
        {
            return this.repository.GetByMessageIdAsync(messageId, ct);
        }
    }
}
