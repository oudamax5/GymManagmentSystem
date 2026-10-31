
using GymManagmentSystem.MVC.Controllers;
using GymManagmentSystem.PL.Common;
using GymManagmentSystem.PLL.Services.Analytics.Interface;
using GymManagmentSystem.PLL.Services.Attachment.Interface;
using GymManagmentSystem.PLL.Services.Members.Interfaces;
using GymManagmentSystem.PLL.Services.Members.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace GymManagmentSystem.PL.Controllers;

[Authorize(Roles = "SuperAdmin")]
public class MembersController : Controller
{
    private readonly IMemberServices _MemberServices;
    private readonly IAttachmentService _AttachmentService;
    private readonly IHubContext<DashboardHub> _hab;
    private readonly IAnalyticsServices _analytics;


    public MembersController(IMemberServices MemberServices, IAttachmentService attachmentService, DashboardHub dashboardHub, IAnalyticsServices analyticsServices, IHubContext<DashboardHub> hab, IAnalyticsServices analytics)
    {
        _MemberServices = MemberServices;
        _AttachmentService = attachmentService;
        _hab = hab;
        _analytics = analytics;
    }

    public async Task<IActionResult> Index()
    {
       
        var result = await _MemberServices.GetMemebreAsync();
        if (result.Success)
        {
            return View(result.Value);
        }
        else
        {
            return RedirectToAction(nameof(Index), nameof(HomeController));
        }
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateMemberViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(nameof(Create), model);
        }
        var result = await _MemberServices.AddMember(model);
        if (result.Success)
        {
            var analyticsResult = await _analytics.GetDataAsync();
            await _hab.Clients.All.SendAsync("ReceiveMetricsUpdate", analyticsResult);

            await _hab.Clients.All.SendAsync("ReceiveNotification", model.Name);
                TempData["SuccessMessage"] = "Member Created Successfuly";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            TempData["ErrorMessage"] = result.Error;
            return View(nameof(Create), model);
        }

    }
    public async Task<IActionResult> Picture (int id)
    {
        var result = await _MemberServices.MemberDetails(id);
        if(!result.Success)
            return NotFound();
        var file = _AttachmentService.GetFile(result.Value.Photo, "MemberPhoto");
        if(file == null)
            return NotFound();
        return File(file.Value.stream, file.Value.ContentType);


    }
    public async Task<IActionResult> Details(int id)
    {
        var result = await _MemberServices.MemberDetails(id);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
        return View(result.Value);
    }
    public async Task<IActionResult> HealthRecordDetails(int? id)
    {
        var result = await _MemberServices.GetHealthRecordDeatails(id);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
        return View(result.Value);
    }
    public async Task<IActionResult> EditMember(int? id)
    {
        var result = await _MemberServices.GetMemberToUpdateAsync(id);
        if (!result.Success)
        {
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
        return View(result.Value);
    }
    [HttpPost]
    public async Task<IActionResult> EditMember(MemberToUpdateViewModel Model)
    {
        if (!ModelState.IsValid)
        {
            return View(Model);
        }
        var result = await _MemberServices.UpdateMemberAsync(Model);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Member Updated Successfuly";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            TempData["ErrorMessage"] = result.Error;
            return View(Model);

        }

    }
    public async Task<IActionResult> Delete(int? id)
    {
        return View(id);
    }
    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var result = await _MemberServices.DeleteMemberAsync(id);
        if (result.Success)
        {

            var analyticsResult = await _analytics.GetDataAsync();
            await _hab.Clients.All.SendAsync("ReceiveMetricsUpdate", analyticsResult);
            TempData["SuccessMessage"] = "Member Deleted Successfuly";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            TempData["ErrorMessage"] = result.Error;
            return View(id);

        }
    }
}
