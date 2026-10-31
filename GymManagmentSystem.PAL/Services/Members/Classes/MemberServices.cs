using AutoMapper;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Classes;
using GymManagmentSystem.DAL.Repository.Interface;
using GymManagmentSystem.PL.Common;
using GymManagmentSystem.PLL.Services.Attachment.Interface;
using GymManagmentSystem.PLL.Services.Members.Interfaces;
using GymManagmentSystem.PLL.Services.Members.ViewModels;
namespace GymManagmentSystem.PLL.Services.Members.Classes;

public class MemberServices : IMemberServices
{

    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper mapper;
    private readonly IAttachmentService _attachmentService;

    public MemberServices(IUnitOfWork unitOfWork, IMapper mapper, IAttachmentService attachmentService)
    {
        _unitOfWork = unitOfWork;
        this.mapper = mapper;
        _attachmentService = attachmentService;
    }

    public async Task<Result> AddMember(CreateMemberViewModel model)
    {
        try
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync();
            bool IsNotUniquePhone = members.Any(x => x.Phone == model.Phone);
            bool IsNotUniqueEmail = members.Any(x => x.Email == model.Email);
            if (IsNotUniquePhone)
                return Result.Fail("Phone Already Exist");
            if (IsNotUniqueEmail)
                return Result.Fail("Email Already Exist");
            string? photoName = null;
            if (model.PhotoFile != null && model.PhotoFile.Length > 0)
            {
                photoName = await _attachmentService.UploadAsync(model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, "MemberPhoto");
            }

            var models = mapper.Map<Member>(model);
            models.Photo = photoName;
            await _unitOfWork.GetRepository<Member>().AddAsync(models);
            var result = await _unitOfWork.SaveChangesAsync() > 0;
            if(result)
             return Result.Ok();
            return Result.Fail("Member Is Not Added");
            
        }
        catch
        {
            _attachmentService.DeleteAsync(model.PhotoFile.FileName, "MemberPhoto");

            return Result.Fail("Internal Server Error");
        }

    }

    public async Task<Result<IEnumerable<MemberViewModels>>> GetMemebreAsync()
    {
        var members = await  _unitOfWork.GetRepository<Member>().GetAllAsync();
        return Result<IEnumerable<MemberViewModels>>.Ok(mapper.Map<IEnumerable<MemberViewModels>>(members));
    }

    public async Task<Result<MemberDetailsViewModels?>> MemberDetails(int? Id)
    {
        if (Id == null || Id.Value == 0)
            return Result<MemberDetailsViewModels?>.Fail("Id Not Found");
        var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(Id.Value);
        if (member == null)
            return Result<MemberDetailsViewModels?>.Fail("Member Not Found");
        
        var Model = mapper.Map<MemberDetailsViewModels>(member);
        var allMemberships = await _unitOfWork.GetRepository<DAL.Models .MemberShip>().GetAllAsync();
        var MemberShips = allMemberships.Where(x => x.MemberId == Id).ToList();
        if (MemberShips.Any())
        {
            var MemberShipIsActive = MemberShips.Where(x => x.IsActive).FirstOrDefault();
            if (MemberShipIsActive != null)
            {
                Model.MemberShipStartData = MemberShipIsActive.CreatedAt.ToString("d/M/yyyy");
                Model.MemberShipEndData = MemberShipIsActive.EndDate.ToString("d/M/yyyy");
                var plan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(MemberShipIsActive.PlanId);
                if (plan != null)
                {
                    Model.PlanName = plan.Name;
                }
            }
        }
        return Result<MemberDetailsViewModels?>.Ok(Model);
    }
    public async Task<Result<HealthRecordViewModel?>> GetHealthRecordDeatails(int? id)
    {
        var HealthRecoreds = await _unitOfWork.GetRepository<HealthRecord>().GetAllAsync();
        if (HealthRecoreds.Any())
        {
            var healthRecored = HealthRecoreds.Where(x => x.MemberId == id).FirstOrDefault();

            if (healthRecored != null)
            {
                var model = mapper.Map<HealthRecordViewModel>(healthRecored);
                return Result<HealthRecordViewModel?>.Ok(model);
            }
        }

        return Result<HealthRecordViewModel?>.Fail("Health Record Not Found");
    }

    public async Task<Result<MemberToUpdateViewModel?>> GetMemberToUpdateAsync(int? Id)
    {
        if (Id == null || Id.Value == 0)
            return Result<MemberToUpdateViewModel?>.Fail("Id Not Found");
        var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(Id.Value);
        if (member == null)
            return Result<MemberToUpdateViewModel?>.Fail("Member Not Found"); ;
        
        var model = mapper.Map<MemberToUpdateViewModel>(member);
        return Result<MemberToUpdateViewModel?>.Ok(model);
    }

    public async Task<Result> UpdateMemberAsync(MemberToUpdateViewModel model)
    {
        try
        {
            if (model == null)
                return Result.Fail("Model Not Found");
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync();
            bool IsNotUniquePhone = members.Any(x => x.Phone == model.Phone && x.id != model.id);
            bool IsNotUniqueEmail = members.Any(x => x.Email == model.Email && x.id != model.id);
            if (IsNotUniquePhone)
                return Result.Fail("Phone Already Exist");
            if (IsNotUniqueEmail)
                return Result.Fail("Email Already Exist");
            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(model.id);
            if (member == null)
                return Result.Fail("Member Not Found");
           var mappedMember = mapper.Map(model,member);
            await _unitOfWork.GetRepository<Member>().UpdateAsync(mappedMember);
            var result =  await _unitOfWork.SaveChangesAsync() > 0;
            if (result)
                return Result.Ok();
            else
                return Result.Fail("Member Can Not Be Updated");
        }
        catch (Exception ex)
        {
            return Result.Fail("Internal Server Error");

        }

    }

    public async Task<Result> DeleteMemberAsync(int? Id)
    {

        try
        {

            if (Id == null || Id.Value == 0)
                return Result.Fail("Id Not Found");

            var member = await _unitOfWork.GetRepository<Member>().GetByIdAsync(Id.Value);
            if (member == null) return Result.Fail("Member Not Found");

            await _unitOfWork.GetRepository<Member>().DeleteAsync(member);
            var result = await _unitOfWork.SaveChangesAsync() > 0;
            if (result)
                return Result.Ok();
            else
                return Result.Fail("Member Can Not Be Deledte");
        }
        catch
        {
            return Result.Fail("Internal Server Error");
        }
    }
}
