

using AutoMapper;
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Interface;
using GymManagmentSystem.PL.Common;
using GymManagmentSystem.PLL.Services.Booking.BookingViewModels;
using GymManagmentSystem.PLL.Services.Booking.Interface;
using GymManagmentSystem.PLL.Services.MemberShip.ViewModels;
using GymManagmentSystem.PLL.Services.Sessions.ViewModel;
using System.Linq.Expressions;

namespace GymManagmentSystem.PLL.Services.Booking.BookingClasses;

public class BookingServices : IBookingServices
{
    private readonly IUnitOfWork _UnitOfWork;
    private readonly IMapper mapper;

    public BookingServices(IUnitOfWork unitOfWork, IMapper mapper)
    {
        _UnitOfWork = unitOfWork;
        this.mapper = mapper;
    }

    public async Task<Result> CreateNewBookingAsync(CreateBookingViewModels model, CancellationToken ct = default)
    {
        var session = await _UnitOfWork.sessionsRepository.GetByIdAsync(model.SessionId);
        if (session is null) return Result.NotFound("Session Not Found");
        if (session.StartDate <= DateTime.Now)
            return Result.Fail("Session Started Can be Not Booked");
        var HasActiveMemberShip = await _UnitOfWork.memberShip.AnyAsync(m => m.MemberId == model.MemberId && m.EndDate > DateTime.Now, ct);
        if (!HasActiveMemberShip) return Result.Fail("Member Doesnt Have an Active MemberShip");
        var AlreadyBooked = await _UnitOfWork.BookingRepository.AnyAsync(s => s.SessionId == model.SessionId && s.MemberId == model.MemberId, ct);
        if (AlreadyBooked) return Result.Fail("Session Already Booked!");
        var bookedSession = await _UnitOfWork.sessionsRepository.GetCountBookedSlotsAsync(model.SessionId);
        if (bookedSession >= session.Capacity) return Result.Fail("Session Is Full");
        await _UnitOfWork.BookingRepository.AddAsync(new DAL.Models.Booking
        {
            MemberId = model.MemberId,
            SessionId = model.SessionId,
            IsAttended = false,
            CreatedAt = DateTime.Now,
        });
        var result = await _UnitOfWork.SaveChangesAsync() > 0;
        return result ? Result.Ok() : Result.Fail("Failed To Book Session");
    }

    public async Task<IEnumerable<SessionsViewModel>> GetAllSessionAsync(CancellationToken ct = default)
    {
        var Booking = await _UnitOfWork.sessionsRepository.GetAllSessionsWithTrainerAndCategory(x => x.EndDate > DateTime.Now);
        if (!Booking.Any()) return null!;
        var MappedSession = mapper.Map<IEnumerable<SessionsViewModel>>(Booking);
        foreach(var Session in MappedSession)
        {
            Session.AvailableSlots = Session.Capacity - await _UnitOfWork.sessionsRepository.GetCountBookedSlotsAsync(Session.Id);
        }
        return MappedSession;
    }

    public async Task<IEnumerable<MemberForSessionViewModels>> GetMemberForOnComingSessionByIdAsync(int SessionId, CancellationToken ct = default)
    {
        var booking = await _UnitOfWork.BookingRepository.GetSessionByIdAsync(SessionId,ct);
        return booking.Select(x => new MemberForSessionViewModels
        {
            MemberId = x.MemberId,
            SessionId = x.SessionId,
            MemberName = x.Member.Name,
            BookingDate= x.CreatedAt.ToString("yyyy-MM-dd hh:mm"),
            IsAttended = x.IsAttended,
            
        }).ToList();
    }
    public async Task<IEnumerable<MemberForSessionViewModels>> GetMemberForUpComingSessionByIdAsync(int SessionId, CancellationToken ct = default)
    {
        var booking = await _UnitOfWork.BookingRepository.GetSessionByIdAsync(SessionId, ct);
        return booking.Select(x => new MemberForSessionViewModels
        {
            MemberId = x.MemberId,
            SessionId = x.SessionId,
            MemberName = x.Member.Name,
            BookingDate = x.CreatedAt.ToString("yyyy-MM-dd hh:mm")
        }).ToList();
    }
    public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownAsync(int SessionId, CancellationToken ct = default)
    {
        var booking = await _UnitOfWork.BookingRepository.GetAllAsync();
        var bookMember = booking.Where(s => s.SessionId == SessionId);
        var BookedMembers = bookMember.Select(x => x.MemberId);
        var Members = await _UnitOfWork.GetRepository<Member>().GetAllAsync();
        var AvailableMembers = Members.Where(m => !BookedMembers.Contains(m.id));
        return mapper.Map<IEnumerable<MemberSelectListViewModel>>(AvailableMembers);

    }

    public async Task<Result> MarkIsAttend(int Memberid, int SessionId, CancellationToken ct = default)
    {
        var booking = await _UnitOfWork.BookingRepository.GetAllAsync();
        var Booked = booking.FirstOrDefault(m => m.MemberId == Memberid && m.SessionId == SessionId);
        if (Booked is null) return Result.NotFound("Booking Not Found");
        Booked.UpdatedAt = DateTime.Now;
        await _UnitOfWork.BookingRepository.UpdateAsync(Booked);
        var result = await _UnitOfWork.SaveChangesAsync() > 0;
        return result ? Result.Ok() : Result.Fail("Failed To Mark As Attend");
    }
    public async Task<Result> CancelBooking(int MemberId, int SessionId, CancellationToken ct = default)
    {
        var session = await _UnitOfWork.sessionsRepository.GetByIdAsync(SessionId);
        if (session is null) return Result.NotFound("Session Not Found");
        if (session.StartDate <= DateTime.Now) return Result.Fail("Cant Cancel a Booking For a Session That Already Started");
        var Bookings = await _UnitOfWork.BookingRepository.GetAllAsync();
        var Booking = Bookings.FirstOrDefault(x => x.SessionId == SessionId && x.MemberId == MemberId);
        if (Booking is null) return Result.NotFound("Booking Not Found");
        await _UnitOfWork.BookingRepository.DeleteAsync(Booking);
        var result = await _UnitOfWork.SaveChangesAsync() > 0;
        return result ? Result.Ok() : Result.Fail("Failed To Delete Booking");

    }
}