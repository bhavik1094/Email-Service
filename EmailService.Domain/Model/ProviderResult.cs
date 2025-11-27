// <copyright file="ProviderResult.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

namespace EmailService.Domain.Model
{
    /// <summary>
    /// Represents the result of an operation performed by an email provider.
    /// </summary>
    public class ProviderResult
    {
        /// <summary>
        /// Gets or sets a value indicating whether the operation was successful.
        /// </summary>
        public bool Success { get; set; }

        /// <summary>
        /// Gets or sets a value indicating whether the error is transient and can be retried.
        /// </summary>
        public bool IsTransient { get; set; }

        /// <summary>
        /// Gets or sets the message ID provided by the email provider, if available.
        /// </summary>
        public string? ProviderMessageId { get; set; }

        /// <summary>
        /// Gets or sets the error message, if the operation failed.
        /// </summary>
        public string? Error { get; set; }
    }
}
