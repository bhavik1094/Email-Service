// <copyright file="EmailStatus.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

namespace EmailService.Domain.Model
{
    /// <summary>
    /// Represents the status of an email in the system.
    /// </summary>
    public enum EmailStatus
    {
        /// <summary>
        /// The email is queued and waiting to be sent.
        /// </summary>
        Queued,

        /// <summary>
        /// The email is being retried after a failed attempt.
        /// </summary>
        Retrying,

        /// <summary>
        /// The email has been successfully sent.
        /// </summary>
        Sent,

        /// <summary>
        /// The email failed to send.
        /// </summary>
        Failed,

        /// <summary>
        /// The email has been moved to the dead letter queue.
        /// </summary>
        DeadLettered,
    }
}
