// <copyright file="EmailQueued.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

namespace EmailService.Domain.Model
{
    /// <summary>
    /// Represents an email that has been queued for processing.
    /// </summary>
    public class EmailQueued
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="EmailQueued"/> class.
        /// </summary>
        public EmailQueued()
        {
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailQueued"/> class with the specified message ID.
        /// </summary>
        /// <param name="messageId">The unique identifier for the queued email message.</param>
        public EmailQueued(string messageId)
        {
            this.MessageId = messageId;
        }

        /// <summary>
        /// Gets or sets the unique identifier for the queued email message.
        /// </summary>
        public string MessageId { get; set; } = default!;
    }
}
