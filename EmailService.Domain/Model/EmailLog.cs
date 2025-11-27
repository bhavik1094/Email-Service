// <copyright file="EmailLog.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmailService.Domain.Model
{
    /// <summary>
    /// Represents a log entry for an email, including the recipient email address, status, and the time it was sent.
    /// </summary>
    public class EmailLog
    {
        /// <summary>
        /// Gets or sets the email address of the recipient.
        /// </summary>
        public required string Email { get; set; }

        /// <summary>
        /// Gets or sets the status of the email (e.g., Sent, Failed).
        /// </summary>
        public required string Status { get; set; }

        /// <summary>
        /// Gets or sets the date and time when the email was sent.
        /// </summary>
        public DateTime SentAt { get; set; }
    }
}
