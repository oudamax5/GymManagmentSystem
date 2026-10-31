
using GymManagmentSystem.PL.Common;
using GymManagmentSystem.PLL.Services.Sessions.ViewModel;
namespace GymManagmentSystem.PLL.Services.Sessions.Interface;

public interface ISessionsServices
{
    Task<Result<SessionsViewModel?>> GetSessionByIdAsync(int SessionId, CancellationToken ct);
    Task<Result<IEnumerable<SessionsViewModel>?>> GetAllSessionsAsyns();
    Task<Result> CreateSessionAsync(CreateSessionViewModel model);
    Task<Result<UpdateSessionViewModel>> GetSessionToUpdateAsync(int SessionId);
    Task<Result> UpdateSessionAsync(int Id,UpdateSessionViewModel model);
    Task<Result<IEnumerable<TrainerSelectedViewModels>>> GetTrainerFromDownAsync();
    Task<Result<IEnumerable<CategorySelectedViewModels>>> GetCategoryFromDownAsync();
    Task<Result> RemoveSessionAsync(int SessionId);
}
