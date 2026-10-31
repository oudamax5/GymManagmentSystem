
using AutoMapper;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Interface;
using GymManagmentSystem.PL.Common;
using GymManagmentSystem.PLL.Services.Members.Interfaces;
using GymManagmentSystem.PLL.Services.MemberShip.Interface;
using GymManagmentSystem.PLL.Services.MemberShip.ViewModels;

namespace GymManagmentSystem.PLL.Services.MemberShip.Classes;

public class MembershipServices : IMembershipServices
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper mapper;

    public MembershipServices(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    async Task<Result> IMembershipServices.CreateMemberShipAsync(CreateMemberShipViewModel model, CancellationToken cancellation)
    {
        var IsMemberExist = await _unitOfWork.GetRepository<Member>().AnyAsync(x => x.id == model.MemberId,cancellation);
        if (!IsMemberExist) return Result.NotFound("MemberNotFound");
        var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(model.PlanId);
        if(plan is null) return Result.NotFound("PlanNotFound");
        if (!plan.IsActive) return Result.Fail("Plan Is Not Active");
        var hasActiveMemberShip = await _unitOfWork.memberShip.AnyAsync(x => x.MemberId == model.MemberId && x.EndDate > DateTime.Now, cancellation);
        if (hasActiveMemberShip) return Result.Fail("Member Already Has An active MemberShip");
        var membership = mapper.Map<DAL.Models.MemberShip>(model);
        membership.CreatedAt = DateTime.Now;
        membership.EndDate = (model.StartDate ?? DateTime.Now).AddDays(plan.DurationDays);
        await _unitOfWork.GetRepository<DAL.Models.MemberShip>().AddAsync(membership);
        var result = await _unitOfWork.SaveChangesAsync() > 0;
        return result? Result.Ok() : Result.Fail("Membership Created Failed");


    }

    async Task<Result> IMembershipServices.DeleteActiveMemberShip(int memberid, CancellationToken cancellation)
    {
        var Membership = await _unitOfWork.memberShip.GetAllAsync();
        var active = Membership.FirstOrDefault(x => x.MemberId == memberid && x.EndDate > DateTime.Now);
        if (active == null) return Result.NotFound("Member Not Found");
        await _unitOfWork.memberShip.DeleteAsync(active);
        var result = await _unitOfWork.SaveChangesAsync() > 0;
        return result ? Result.Ok() : Result.Fail("Failed to Deleted MemberShip");

    }

    async Task<IEnumerable<MemberShipViewModel>> IMembershipServices.GetAllMemberShipAsync(CancellationToken cancellationToken)
    {
        var membership = await _unitOfWork.memberShip.GetAllMembershipsWithMembersAndPlansAsync(x => x.EndDate > DateTime.Now);
        return  mapper.Map<IEnumerable<MemberShipViewModel>>(membership);
    }

    async Task<IEnumerable<MemberSelectListViewModel>> IMembershipServices.memberSelectListViewModels(CancellationToken cancellationToken)
    {
        var members = await _unitOfWork.GetRepository<Member>().GetAllAsync();
        return mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
    }

    async Task<IEnumerable<PlanSelestListViewModel>> IMembershipServices.planSelestListViewModels(CancellationToken cancellationToken)
    {
        var plans = await _unitOfWork.GetRepository<Plan>().GetAllAsync();
        var activePlans = plans.Where(p => p.IsActive);
        return mapper.Map<IEnumerable<PlanSelestListViewModel>>(activePlans);
    }
}
