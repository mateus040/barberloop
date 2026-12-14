using Cadeira.App.Configurations;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.ViewModels.Appointments;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace Cadeira.App.Api.Controllers;

[ApiController]
[Route("api/public/shops/{slug}/appointments")]
[EnableRateLimiting(ApiConfig.PublicRateLimit)]
public sealed class PublicAppointmentsController(IPublicAppointmentService appointments) : ControllerBase
{
    private string Token => Request.Headers["X-Booking-Token"].ToString();

    [HttpPost]
    public async Task<ActionResult<AppointmentViewModel>> Book(
        string slug, CreateBookingViewModel input, CancellationToken ct)
    {
        var key = Request.Headers["Idempotency-Key"].ToString();
        var appointment = await appointments.BookAsync(slug, input, Token, key, ct);
        return Created($"/api/public/shops/{slug}/appointments/{appointment.Id}", appointment);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<AppointmentViewModel>> Get(string slug, Guid id, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await appointments.GetAsync(slug, id, Token, ct));
    }

    [HttpPost("{id:guid}/cancel")]
    public async Task<ActionResult<AppointmentViewModel>> Cancel(string slug, Guid id, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await appointments.CancelAsync(slug, id, Token, ct));
    }

    [HttpPost("{id:guid}/confirm")]
    public async Task<ActionResult<AppointmentViewModel>> Confirm(string slug, Guid id, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await appointments.ConfirmAsync(slug, id, Token, ct));
    }

    [HttpPost("{id:guid}/reschedule")]
    public async Task<ActionResult<AppointmentViewModel>> Reschedule(
        string slug, Guid id, RescheduleAppointmentViewModel input, CancellationToken ct)
    {
        Response.Headers.CacheControl = "no-store";
        return Ok(await appointments.RescheduleAsync(slug, id, input, Token, ct));
    }
}
