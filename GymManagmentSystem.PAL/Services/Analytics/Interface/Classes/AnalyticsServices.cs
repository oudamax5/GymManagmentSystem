

using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Interface;
using GymManagmentSystem.PLL.Services.Analytics.ViewModel;

namespace GymManagmentSystem.PLL.Services.Analytics.Interface.Classes;

public class AnalyticsServices : IAnalyticsServices
{
    private readonly IUnitOfWork _unitOfWork;

    public AnalyticsServices(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AnalyticsViewModel> GetDataAsync()
    {
        return new AnalyticsViewModel()
        {
            TotalMembers = await _unitOfWork.GetRepository<Member>().CountAsync(),
            ActiveMembers = await _unitOfWork.GetRepository<DAL.Models.MemberShip>().CountAsync(x => x.EndDate > DateTime.Now),
            TotalTrainers = await _unitOfWork.GetRepository<Trainer>().CountAsync(),
            UpcomingSessions = await _unitOfWork.GetRepository<Session>().CountAsync(x=> x.StartDate > DateTime.Now),
            OngoingSessions = await _unitOfWork.GetRepository<Session>().CountAsync(x=> x.StartDate <= DateTime.Now && x.EndDate >= DateTime.Now),
            CompletedSessions = await _unitOfWork.GetRepository<Session>().CountAsync(x=>x.EndDate < DateTime.Now)


        };
    }
}
