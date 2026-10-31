using GymManagmentSystem.PLL.Services.Trainers.Interface;
using GymManagmentSystem.PLL.Services.Trainers.TrainersViewModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentSystem.PL.Controllers;

[Authorize]
public class TrainersController : Controller
{
    private readonly ItrainerServices _trainerServices;

    public TrainersController(ItrainerServices trainerServices)
    {
        _trainerServices = trainerServices;
    }

    public async Task<IActionResult> index()
    {
        var Trainer = await _trainerServices.GetTrainerAsync();
        return View(Trainer);
    }
    public async Task<IActionResult> Details(int id)
    {
        var trainers = await _trainerServices.TrainersDetails(id);
        if (trainers == null)
        {
            TempData["ErrorMessage"] = "Trainers Not Found";
            return RedirectToAction(nameof(index));
        }
        return View(trainers);
    }
    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }
    [HttpPost]
    public async Task<IActionResult> Create(CreateTrainerViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(nameof(Create), model);
        }
        var result = await _trainerServices.AddTrainer(model);
        if (result)
        {
            TempData["SuccessMessage"] = "Added Trainer Successfuly";
            return RedirectToAction(nameof(index));
        }
        else
        {
            TempData["ErrorMessage"] = "Added Trainer Failed";
            return View(nameof(Create), model);
        }
    }
    public async Task<IActionResult> Edit(int? id)
    {
        var trainers = await _trainerServices.EditTrainer(id);
        if (trainers == null)
        {
            TempData["ErrorMessage"] = "Trainer Not Found";
            return RedirectToAction(nameof(index));
        }
        return View(trainers);
    }
    [HttpPost]
    public async Task<IActionResult> Edit(TrainerToUpdateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(nameof(Edit), model);
        }
        var trainers = await _trainerServices.UpdateTrainer(model);
        if(trainers)
        {
            TempData["SuccessMessage"] = "Trainer Updated Successfuly";
            return RedirectToAction(nameof(index));
        }
        else
        {
            TempData["ErrorMessage"] = "Trainer Updated Failed";
            return View(nameof(Edit),model);

        }
      
    }
    public async Task<IActionResult> Delete (int? id)
    {
        return View(id);
    }
    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var Result = await _trainerServices.DeleteTrainerAsync(id);
        if (Result)
        {
            TempData["SuccessMessage"] = "Trainer Deleted Successfuly";
            return RedirectToAction(nameof(index));
        }
        else
        {
            TempData["ErrorMessage"] = "Trainer Deleted Failed";
            return View(id);
        }
    }
}
