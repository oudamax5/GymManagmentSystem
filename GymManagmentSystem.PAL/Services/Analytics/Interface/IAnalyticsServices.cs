

using GymManagmentSystem.PLL.Services.Analytics.ViewModel;

namespace GymManagmentSystem.PLL.Services.Analytics.Interface;

public interface IAnalyticsServices
{
    Task<AnalyticsViewModel> GetDataAsync();
}
