// <copyright file="EmailController.cs" company="Nilant Solutions">
// Copyright (c) Nilant Solutions. All rights reserved.
// </copyright>

using EmailService.Domain.Model;
using EmailService.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace EmailService.Api.Controllers
{
    /// <summary>
    /// Controller for handling email-related operations.
    /// </summary>
    [ApiController]
    [Route("api/email")]
    public class EmailController : ControllerBase
    {
        private readonly IServiceManager service;

        /// <summary>
        /// Initializes a new instance of the <see cref="EmailController"/> class.
        /// </summary>
        /// <param name="service">The service manager instance.</param>
        public EmailController(IServiceManager service)
        {
            this.service = service;
        }

        /// <summary>
        /// Queues an email to be sent.
        /// </summary>
        /// <param name="request">The email request containing the email details.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>An <see cref="IActionResult"/> indicating the result of the operation.</returns>
        [HttpPost("send")]
        public async Task<IActionResult> SendEmail([FromBody] EmailRequest request, CancellationToken ct)
        {
            var messageId = await this.service.EmailService.QueueEmailAsync(request, ct);

            return this.Ok(new
            {
                success = true,
                message = "Email queued successfully",
                messageId = messageId,
            });
        }
    }
}
