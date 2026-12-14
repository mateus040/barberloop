using Cadeira.App.Configurations;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Cadeira.App.Api.Controllers;

[ApiController]
[Route("api/public/shops/{slug}/appointments")]
[EnableRateLimiting(ApiConfig.PublicRateLimit)]
public sealed class PublicAppointmentsController(IAppointmentService appointments) : ControllerBase
{
    private string Token => Request.Headers["X-Booking-Token"].ToString();

    [HttpPost]
    public async Task<IActionResult> Book(string slug, Booking input, CancellationToken ct)
    {
        var appointment = await appointments.BookOnlineAsync(slug, input, Token, Request.Headers["Idempotency-Key"].ToString(), ct);
        return Created($"/api/public/shops/{slug}/appointments/{appointment.Id}", appointment);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> Get(string slug, Guid id, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await appointments.GetOnlineAsync(slug, id, Token, ct));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(string slug, Guid id, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await appointments.CancelOnlineAsync(slug, id, Token, ct));
    }

    [HttpPost("{id:guid}/confirm")]
    public async Task<IActionResult> Confirm(string slug, Guid id, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await appointments.ConfirmOnlineAsync(slug, id, Token, ct));
    }

    [HttpPost("{id:guid}/reschedule")]
    public async Task<IActionResult> Reschedule(string slug, Guid id, Move input, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await appointments.RescheduleOnlineAsync(slug, id, input, Token, ct));
    }
}
