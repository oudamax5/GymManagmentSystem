using GymManagmentSystem.DAL.Context;
using GymManagmentSystem.DAL.Date.PlanViewModel;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Classes;
using GymManagmentSystem.DAL.Repository.Interface;
using GymManagmentSystem.PLL.Repository.Interface;
using Microsoft.EntityFrameworkCore;

namespace GymManagmentSystem.PLL.Repository.Classes;

public class PlanRepository : Repository<Plan>, IplanRepository
{
    private readonly IRepository<Plan> _PlanRepository;
    private readonly IUnitOfWork _unitOfWork;

    public PlanRepository(GymDbContext dbContext, IRepository<Plan> PlanRepository, IUnitOfWork unitOfWork) : base(dbContext)
    {
        _PlanRepository = PlanRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<Plan>> GetAllWithMemberShipAsync(bool tracking = false)
    {
        return tracking ? await _dbContext.Plans.Include(x => x.MemberShips).ToListAsync() : await _dbContext.Plans.Include(x => x.MemberShips).AsNoTracking().ToListAsync();
    }
    public async Task<EditPlan> EditPlanAsync(int id)
    {
        var Plan = await _PlanRepository.GetByIdAsync(id);
        if (Plan == null) return null;
        return new EditPlan
        {
            Name = Plan.Name,
            Price = Plan.Price,
            Decription = Plan.Decription,
            DurationDays = Plan.DurationDays,
            IsActive = Plan.IsActive,
        };
        
    }

    public async Task<bool> UpdatePlanAsync(EditPlan plan)
    {
        try
        {
            if (plan == null)
                return false;
            var existingPlan = await _PlanRepository.GetByIdAsync(plan.Id);
            if (existingPlan == null) return false;
            existingPlan.Name = plan.Name;
            existingPlan.Decription = plan.Decription;
            existingPlan.DurationDays = plan.DurationDays;
            existingPlan.Price = plan.Price;
            existingPlan.IsActive = plan.IsActive;
             await _PlanRepository.UpdateAsync(existingPlan) ;
            return await _unitOfWork.SaveChangesAsync() >0;
        }
        catch (Exception ex)
        {
            return false;
        }
        
    }

    public async Task<bool> Activate(int id)
    {
        var plan = await _PlanRepository.GetByIdAsync(id);
        if (plan == null) return false;

      
        plan.IsActive = !plan.IsActive;

         await _PlanRepository.UpdateAsync(plan);
        return await _unitOfWork.SaveChangesAsync() > 0;
    }

    
}



