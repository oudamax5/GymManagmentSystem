using GymManagmentSystem.PL.Common;
using GymManagmentSystem.PLL.Services.Members.ViewModels;

namespace GymManagmentSystem.PLL.Services.Members.Interfaces;

public interface IMemberServices
{
    public Task<Result<IEnumerable<MemberViewModels>>> GetMemebreAsync();
    public Task<Result> AddMember(CreateMemberViewModel model);
    public Task<Result<MemberDetailsViewModels?>> MemberDetails(int? Id);
    public Task<Result<HealthRecordViewModel?>> GetHealthRecordDeatails(int? id);
    public Task<Result<MemberToUpdateViewModel?>> GetMemberToUpdateAsync(int? Id);
    public Task<Result> UpdateMemberAsync(MemberToUpdateViewModel model);
    public Task<Result> DeleteMemberAsync(int? Id);

}
