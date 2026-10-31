using GymManagmentSystem.PLL.Services.Booking.BookingViewModels;
using GymManagmentSystem.PLL.Services.Booking.Interface;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentSystem.PL.Controllers;

public class BookingController : Controller
{
    private readonly IBookingServices _BookingServices;

    public BookingController(IBookingServices bookingServices)
    {
        _BookingServices = bookingServices;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var Sessions = await _BookingServices.GetAllSessionAsync(ct);
        return View(Sessions);
    }
    public async Task<IActionResult> GetMembersForUpcomingSession(int SessionId,CancellationToken ct)
    {
        var Member = await _BookingServices.GetMemberForUpComingSessionByIdAsync(SessionId, ct);
        return View(Member);
    }
    public async Task<IActionResult> GetMembersForOngoingSessions(int Memberid, CancellationToken ct)
    {
        var Member = await _BookingServices.GetMemberForOnComingSessionByIdAsync(Memberid, ct);
        return View(Member);
    }
    public async Task<IActionResult> Create(int SessionId,CancellationToken ct)
    {
        var members = await _BookingServices.GetMemberForDropDownAsync(SessionId, ct);
        ViewBag.Members = new SelectList(members, "Id", "Name");
        ViewBag.Session = SessionId;
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateBookingViewModels model, CancellationToken ct)
    {
        var result = await _BookingServices.CreateNewBookingAsync(model, ct);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Booking Created Successfully" : result.Error;
        return RedirectToAction(nameof(GetMembersForUpcomingSession), new { id = model.SessionId });
    }
    [HttpPost]
    public async Task<IActionResult> Cancel (int Memberid,int SessionId,CancellationToken ct)
    {
        var result = await _BookingServices.CancelBooking(Memberid, SessionId, ct);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Booking Cancel Successfully" : result.Error;
        return RedirectToAction(nameof(GetMembersForUpcomingSession), new { id = SessionId });
    }
    [HttpPost]
    public async Task<IActionResult> Attended(int Memberid, int SessionId, CancellationToken ct)
    {
        var result = await _BookingServices.MarkIsAttend(Memberid, SessionId, ct);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Attenddance Recorded" : result.Error;
        return RedirectToAction(nameof(GetMembersForOngoingSessions), new { id = SessionId });
    }
}
