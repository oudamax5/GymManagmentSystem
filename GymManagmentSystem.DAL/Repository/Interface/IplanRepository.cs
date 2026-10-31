using GymManagmentSystem.DAL.Date.PlanViewModel;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Interface;


namespace GymManagmentSystem.PLL.Repository.Interface
{
    public interface IplanRepository : IRepository<Plan>
    {
        public Task<IEnumerable<Plan>> GetAllWithMemberShipAsync(bool tracking = false);
        public Task<EditPlan> EditPlanAsync(int id);
        public Task<bool> UpdatePlanAsync(EditPlan plan);
        public  Task<bool> Activate(int id);



    }
}
