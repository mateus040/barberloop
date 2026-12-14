using System.Globalization;
using System.Text;
using Cadeira.App.Security;
using Cadeira.Business.Interfaces.Services;
using Cadeira.Business.ViewModels.Appointments;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Cadeira.App.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/panel/appointments")]
public sealed class PanelAppointmentsController(IPanelAppointmentService appointments) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<AppointmentViewModel>>> List(
        [BindRequired] DateTimeOffset from, [BindRequired] DateTimeOffset to, CancellationToken ct) =>
        Ok(await appointments.ListAsync(User.GetStaff(), new(from, to), ct));

    [HttpGet("export")]
    public async Task<IActionResult> Export(
        [BindRequired] DateTimeOffset from, [BindRequired] DateTimeOffset to, CancellationToken ct)
    {
        var rows = await appointments.ExportAsync(User.GetStaff(), new(from, to), ct);
        var csv = new StringBuilder("inicio_utc,cliente,contato,servico,preco,status\r\n");
        foreach (var row in rows)
        {
            csv.AppendLine(string.Join(",",
                Cell(row.StartUtc.ToString("O")),
                Cell(row.CustomerName),
                Cell(row.Contact),
                Cell(row.ServiceName),
                Cell(row.Price.ToString(CultureInfo.InvariantCulture)),
                Cell(row.Status.ToString())));
        }
        return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv; charset=utf-8", "agenda.csv");
    }

    [HttpPost]
    public async Task<ActionResult<AppointmentViewModel>> Book(CreateBookingViewModel input, CancellationToken ct)
    {
        var token = Request.Headers["X-Booking-Token"].ToString();
        var key = Request.Headers["Idempotency-Key"].ToString();
        return Ok(await appointments.BookAtDeskAsync(User.GetStaff(), input, token, key, ct));
    }

    [HttpPatch("{id:guid}/status")]
    public async Task<ActionResult<AppointmentViewModel>> ChangeStatus(
        Guid id, ChangeAppointmentStatusViewModel input, CancellationToken ct) =>
        Ok(await appointments.ChangeStatusAsync(User.GetStaff(), id, input, ct));

    [HttpPost("{id:guid}/reschedule")]
    public async Task<ActionResult<AppointmentViewModel>> Reschedule(
        Guid id, RescheduleAppointmentViewModel input, CancellationToken ct) =>
        Ok(await appointments.RescheduleAsync(User.GetStaff(), id, input, ct));

    private static string Cell(string value)
    {
        if ("=+-@\t\r\n".Contains(value.FirstOrDefault())) value = "'" + value;
        return "\"" + value.Replace("\"", "\"\"") + "\"";
    }
}
