using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.PL.Common;
using GymManagmentSystem.PLL.Services.Sessions.Interface;
using GymManagmentSystem.PLL.Services.Sessions.ViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentSystem.PL.Controllers;

[Authorize]
public class SessionsController : Controller
{
    private readonly ISessionsServices _sessionsServices;
    public SessionsController(ISessionsServices sessionsServices)
    {
        this._sessionsServices = sessionsServices;
    }

    public async Task<IActionResult> Index()
    {
        var result = await _sessionsServices.GetAllSessionsAsyns();
        return View(result.Value);
    }
    public async Task<IActionResult> Create()
    {
        await LoadTrainersAndCategoriesSelectedList();

        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateSessionViewModel model)
    {
        
        var result = await _sessionsServices.CreateSessionAsync(model);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Session Create Success";
            return RedirectToAction(nameof(Index));
        }
        await LoadTrainersAndCategoriesSelectedList();
        TempData["ErrorMessage"] = "Session Create Fail";
        return View(model);
    }
    public async Task<IActionResult> Details(int id ,CancellationToken ct)
    {
        var result = await _sessionsServices.GetSessionByIdAsync(id, ct);
        if (result.Success) return View(result.Value);
        else
        {
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
    }

    public async Task<IActionResult> Edit(int id)
    {
        var result = await _sessionsServices.GetSessionToUpdateAsync(id);
        var trainers = await _sessionsServices.GetTrainerFromDownAsync();


        if (result.Success)
        {
           await LoadTrainersSelectedList();
            return View(result.Value);
        }
        else
        {
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
    }
    [HttpPost]
    public async Task<IActionResult> Edit(int id,UpdateSessionViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadTrainersSelectedList();
            return View(model);
        }
        var result = await _sessionsServices.UpdateSessionAsync(id, model);
        if (result.Success)
        {
            TempData["SuccessMessage"] = "Session Updated Successfully";
            return RedirectToAction(nameof(Index));

        }
        else
        {
            TempData["ErrorMessage"] = result.Error;

            await LoadTrainersSelectedList();
            return View(model);
        }
    }

    public async Task<IActionResult> Delete(int id,CancellationToken ct)
    {
        var result = await _sessionsServices.GetSessionByIdAsync(id,ct);
        if (result.Success)
        {
            return View();
        }
        else
        {
            TempData["ErrorMessage"] = result.Error;
            return RedirectToAction(nameof(Index));
        }
    }
    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var result = await _sessionsServices.RemoveSessionAsync(id);
        TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Session Delete Confirmed" : result.Error;
        return RedirectToAction(nameof(Index));
    }




    #region Helper Method
    private async Task LoadTrainersAndCategoriesSelectedList()
    {
        var trainers = await _sessionsServices.GetTrainerFromDownAsync();
        var Categories = await _sessionsServices.GetCategoryFromDownAsync();
        ViewBag.Trainers = new SelectList(trainers.Value, "Id", "Name");
        ViewBag.Categories = new SelectList(Categories.Value, "Id", "CategoryName");
    }
    private async Task LoadTrainersSelectedList()
    {
        var trainers = await _sessionsServices.GetTrainerFromDownAsync();
        ViewBag.Trainers = new SelectList(trainers.Value, "Id", "Name");
    }
    #endregion
}
