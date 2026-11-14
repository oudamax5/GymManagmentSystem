

using AutoMapper;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Models.Enum;
using GymManagmentSystem.DAL.Repository.Interface;
using GymManagmentSystem.PL.Common;
using GymManagmentSystem.PLL.Services.Sessions.Interface;
using GymManagmentSystem.PLL.Services.Sessions.ViewModel;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GymManagmentSystem.PLL.Services.Sessions.SessionsClasses;

public class SessionServices : ISessionsServices
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

   
    public SessionServices(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<Result<IEnumerable<SessionsViewModel>?>> GetAllSessionsAsyns()
    {
        //var Sessions = await _unitOfWork.sessionsRepository.GetAllSessionsWithTrainerAndCategory(null);
        // var MapedSessions = _mapper.Map<IEnumerable<SessionsViewModel>>(Sessions);
        // foreach(var Session in MapedSessions)
        // {
        //     Session.AvailableSlots = 
        //         Session.Capacity - await _unitOfWork.sessionsRepository.GetCountBookedSlotsAsync(Session.Id);
        //     // N + 1 Query
        // }
        // return Result<IEnumerable<SessionsViewModel>?>.Ok(MapedSessions);
        var sessions = await _unitOfWork.sessionsRepository.GetAllSessionsWithTrainerAndCategory(null);
        var mappedSessions = _mapper.Map<IEnumerable<SessionsViewModel>>(sessions).ToList();

        if (!mappedSessions.Any())
            return Result<IEnumerable<SessionsViewModel>?>.Ok(mappedSessions);

        var sessionIds = mappedSessions.Select(s => s.Id);
        var bookedCounts = await _unitOfWork.sessionsRepository.GetBookedSlotsCountAsync(sessionIds);

        foreach (var session in mappedSessions)
        {
            int bookedCount = bookedCounts.TryGetValue(session.Id, out int count) ? count : 0;
            session.AvailableSlots = session.Capacity - bookedCount;
        }

        return Result<IEnumerable<SessionsViewModel>?>.Ok(mappedSessions);
    
    }

    public async Task<Result> CreateSessionAsync(CreateSessionViewModel model)
    {
        try
        {

            if (model.EndDate <= model.StartDate) return Result.Validation("EndData Must be After StartData");

            if (model.StartDate <= DateTime.Now) return Result.Validation("StartData Must be In The Future");
            if (model.Capacity < 1 || model.Capacity > 25) return Result.Validation("Capacity Must Be Between 1 And 25");
            var Trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);
            if (Trainer is null) return Result.Fail("Trainer Not Found");
            var Category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId);
            if (Trainer is null) return Result.Fail("Category Not Found");
            var IsValid = Enum.TryParse<Specialty>(Category!.CategoryName, true, out var CategorySpecialty);
            if (IsValid && Trainer.Specialty != CategorySpecialty)
                return Result.Validation("Can Not Create This Session because Trainer not Match With Category");
            var Session = _mapper.Map<Session>(model);
            await _unitOfWork.sessionsRepository.AddAsync(Session);
            var result = await _unitOfWork.SaveChangesAsync() > 0;
            return result ? Result.Ok() : Result.Fail("Failed To Create Session");
        }
        catch(Exception ex)
        {
            return Result.Fail("Internal Server Error");
        }

    }

    public async Task<Result<IEnumerable<TrainerSelectedViewModels>>> GetTrainerFromDownAsync()
    {
        var result = await _unitOfWork.GetRepository<Trainer>().GetAllAsync();
        var model = _mapper.Map<IEnumerable<TrainerSelectedViewModels>>(result);
        return Result<IEnumerable<TrainerSelectedViewModels>>.Ok(model);
    }

    public async Task<Result<IEnumerable<CategorySelectedViewModels>>> GetCategoryFromDownAsync()
    {
        var result = await _unitOfWork.GetRepository<Category>().GetAllAsync();
        var model = _mapper.Map<IEnumerable<CategorySelectedViewModels>>(result);
        return Result<IEnumerable<CategorySelectedViewModels>>.Ok(model);
    }

    public async Task<Result<SessionsViewModel?>> GetSessionByIdAsync(int SessionId, CancellationToken ct)
    {
        var Session = await _unitOfWork.sessionsRepository.GetSessionsByIdWithTrainerAndCategory(SessionId, ct);
        if (Session is null) return Result<SessionsViewModel?>.NotFound("Session Not Found");
        var MappedSession = _mapper.Map<SessionsViewModel>(Session);
        MappedSession.AvailableSlots = Session.Capacity - await _unitOfWork.sessionsRepository.GetCountBookedSlotsAsync(SessionId);
        return Result<SessionsViewModel?>.Ok(MappedSession);

    }
    public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdateAsync(int SessionId)
    {
        var session = await _unitOfWork.sessionsRepository.GetByIdAsync(SessionId);
        if (session is null) return Result<UpdateSessionViewModel>.NotFound("Session Not Found");
        if (session.StartDate <= DateTime.Now)
            return Result<UpdateSessionViewModel>.NotFound("Cannot Update Session That Has Already Started");
        var BookingCount = await _unitOfWork.sessionsRepository.GetCountBookedSlotsAsync(SessionId);
        if(BookingCount > 0)
            return Result<UpdateSessionViewModel>.Fail("Cannot Update Session That Has Already Booking");
        var MappedSession = _mapper.Map<UpdateSessionViewModel>(session);
        return Result<UpdateSessionViewModel>.Ok(MappedSession);


    }
    public async Task<Result> UpdateSessionAsync(int id,UpdateSessionViewModel model)
    {
        var session = await _unitOfWork.sessionsRepository.GetByIdAsync(id);
        if (session is null) return Result.NotFound("Session Not Found");

        if (session.StartDate <= DateTime.Now)
            return Result.Fail("Cannot Update Session That Has Already Started");
        if (model.StartDate <= DateTime.Now)
            return Result.Fail("Start Date Must Be In The Future");
        if(model.EndDate <= model.StartDate)
            return Result.Fail("End Date Must Be After Strat Date");
        var BookingCount = await _unitOfWork.sessionsRepository.GetCountBookedSlotsAsync(id);
        if (BookingCount > 0)
            return Result.Fail("Cannot Update Session That Has Already Booking");
        var Trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);
        if (Trainer is null) return Result.NotFound("Trainer Not Found");
        var Category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(session.CategoryId);
        if (Category is null) return Result.NotFound("Category Not Found");
        var IsValid = Enum.TryParse<Specialty>(Category!.CategoryName, true, out var CategorySpecialty);
        if (IsValid && Trainer.Specialty != CategorySpecialty)
            return Result.Validation("Can Not Create This Session because Trainer not Match With Category");

        _mapper.Map(model, session);
        session.UpdatedAt = DateTime.Now;
        await _unitOfWork.sessionsRepository.UpdateAsync(session);
        var res = await _unitOfWork.SaveChangesAsync() > 0;
        return res ? Result.Ok() : Result.Fail("Failed To Updated Session");
    }

    public async Task<Result> RemoveSessionAsync(int SessionId)
    {
        var session = await _unitOfWork.sessionsRepository.GetByIdAsync(SessionId);
        if (session is null) return Result.NotFound("Session Not Found");
        if (session.EndDate > DateTime.Now) return Result.Fail("Cannot Delete Session That Not Ended Yet");
        var BookingCount = await _unitOfWork.sessionsRepository.GetCountBookedSlotsAsync(SessionId);
        if (BookingCount > 0)
            return Result.Fail("Cannot Update Session That Has Already Booking");
        await _unitOfWork.sessionsRepository.DeleteAsync(session);
        var result = await _unitOfWork.SaveChangesAsync() > 0;
        return result ? Result.Ok() : Result.Fail("Failed To Delete Session");

    }
}
