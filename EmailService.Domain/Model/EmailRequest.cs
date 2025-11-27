// <copyright file="EmailRequest.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using System.Collections.Generic;

namespace EmailService.Domain.Model
{
    /// <summary>
    /// Represents an email request with details such as recipient, subject, body, and optional headers.
    /// </summary>
    public class EmailRequest
    {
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
        /// Gets or sets the sender email address. This is optional.
        /// </summary>
        public string? From { get; set; }

        /// <summary>
        /// Gets or sets the plain text body content of the email. This is optional.
        /// </summary>
        public string? TextBody { get; set; }

        /// <summary>
        /// Gets or sets additional headers for the email. This is optional.
        /// </summary>
        public Dictionary<string, string>? Headers { get; set; }

        /// <summary>
        /// Gets or sets the unique message identifier. This is optional.
        /// </summary>
        public string? MessageId { get; set; }
    }
}
