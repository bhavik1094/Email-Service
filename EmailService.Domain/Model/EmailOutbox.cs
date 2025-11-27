// <copyright file="EmailOutbox.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;

namespace EmailService.Domain.Model
{
    /// <summary>
    /// Represents an email message in the outbox, including its metadata, content, and status.
    /// </summary>
    public class EmailOutbox
    {
        /// <summary>
        /// Gets or sets the unique identifier for the email outbox entry.
        /// </summary>
        public string Id { get; set; } = Guid.NewGuid().ToString("n");

        /// <summary>
        /// Gets or sets the unique identifier for the email message.
        /// </summary>
        public string MessageId { get; set; } = default!;

        /// <summary>
        /// Gets or sets the recipient email address.
        /// </summary>
        public string To { get; set; } = default!;

        /// <summary>
        /// Gets or sets the subject of the email.
        /// </summary>
        public string Subject { get; set; } = default!;

        /// <summary>
        /// Gets or sets the HTML body content of the email.
        /// </summary>
        public string HtmlBody { get; set; } = default!;

        /// <summary>
        /// Gets or sets the plain text body content of the email, if available.
        /// </summary>
        public string? TextBody { get; set; }

        /// <summary>
        /// Gets or sets the sender email address, if specified.
        /// </summary>
        public string? From { get; set; }

        /// <summary>
        /// Gets or sets the collection of headers associated with the email.
        /// </summary>
        public Dictionary<string, string> Headers { get; set; } = new();

        /// <summary>
        /// Gets or sets the current status of the email.
        /// </summary>
        public EmailStatus Status { get; set; } = EmailStatus.Queued;

        /// <summary>
        /// Gets or sets the number of attempts made to send the email.
        /// </summary>
        public int Attempt { get; set; }

        /// <summary>
        /// Gets or sets the timestamp when the email outbox entry was created.
        /// </summary>
        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        /// <summary>
        /// Gets or sets the timestamp of the last attempt to send the email, if any.
        /// </summary>
        public DateTimeOffset? LastTriedAt { get; set; }

        /// <summary>
        /// Gets or sets the name of the email provider used to send the email, if specified.
        /// </summary>
        public string? Provider { get; set; }

        /// <summary>
        /// Gets or sets the unique identifier assigned to the email by the provider, if available.
        /// </summary>
        public string? ProviderMessageId { get; set; }

        /// <summary>
        /// Gets or sets the reason for failure, if the email failed to send.
        /// </summary>
        public string? FailureReason { get; set; }
    }
}
