using GymManagmentSystem.PLL.Services.MemberShip.Interface;
using GymManagmentSystem.PLL.Services.MemberShip.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentSystem.PL.Controllers
{
    public class MemberShipController : Controller
    {
        private readonly IMembershipServices _membershipServices;

        public MemberShipController(IMembershipServices membershipServices)
        {
            _membershipServices = membershipServices;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            await PopulateDropDownAsync(ct);
            return View(await _membershipServices.GetAllMemberShipAsync(ct));
        }
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateDropDownAsync(ct);
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberShipViewModel model,CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDownAsync(ct);
                return View(model);
            }
            var result = await _membershipServices.CreateMemberShipAsync(model, ct);
            if (result.Success)
            {
                TempData["SuccessMessage"] = "MemberShip Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = result.Error;
            await PopulateDropDownAsync(ct);
            return View(model);
        }
        [HttpPost]
        public async Task<IActionResult> Cancel(int id,CancellationToken ct)
        {
            var result = await _membershipServices.DeleteActiveMemberShip(id,ct);
            TempData[result.Success ? "SuccessMessage" : "ErrorMessage"] = result.Success ? "Cancelled" : result.Error;
            return RedirectToAction(nameof(Index));
        }











        private async Task PopulateDropDownAsync(CancellationToken ct)
        {
            ViewBag.plans = new SelectList(await _membershipServices.planSelestListViewModels(ct), "Id", "Name");
            ViewBag.Members = new SelectList(await _membershipServices.memberSelectListViewModels(ct), "Id", "Name");
        }
    }

    
}
