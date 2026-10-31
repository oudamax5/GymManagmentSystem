
using GymManagmentSystem.DAL.Date.PlanViewModel;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Interface;
using GymManagmentSystem.PLL.Repository.Interface;
using GymManagmentSystem.PLL.Services.Members.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;


[Authorize]
public class PlansController : Controller
    {
        //private  IplanRepository _iplanRepository;
        private  IRepository<Plan> _PlanRepository;
        private IplanRepository _Plan;
        public PlansController(IRepository<Plan> PlanRepository,IplanRepository planRepository)
        {
        _PlanRepository = PlanRepository;
        _Plan = planRepository;
        }

        public async Task<IActionResult> Index()
        {
            var Plans = await _PlanRepository.GetAllAsync();
            return View(Plans);
        }
        public async Task<IActionResult> Details(int id)
        {
            var plan = await _PlanRepository.GetByIdAsync(id);
        if (plan == null)
        {
            return NotFound();
        }
        return View(plan);
        }
    public async Task<IActionResult> Edit(int id)
    {
        var plan = await _Plan.EditPlanAsync(id);
        return View(plan);
    }

    [HttpPost]
    public async Task<IActionResult> Edit(EditPlan Model)
    {
        var result = await _Plan.UpdatePlanAsync(Model);
        if (result)
        {
            TempData["SuccessMessage"] = "Plan Updated Successfuly";
            return RedirectToAction(nameof(Index));
        }
        else
        {
            TempData["ErrormessageMessage"] = "Plan Updated Failed";
            return View(Model);
        }
    }
    [HttpPost]
    public async Task<IActionResult> Activate(int id)
    {
        var result = await _Plan.Activate(id); 
        if (result)
        {
            TempData["SuccessMessage"] = "Plan status updated successfully";
        }
        else
        {
            TempData["ErrorMessage"] = "Failed to update plan status";
        }
        return RedirectToAction(nameof(Index));
    }
}

