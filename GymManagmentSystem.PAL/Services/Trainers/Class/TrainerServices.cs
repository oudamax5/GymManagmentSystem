
using GymManagmentSystem.DAL.Models;
using GymManagmentSystem.DAL.Repository.Interface;
using GymManagmentSystem.PLL.Services.Trainers.Interface;
using GymManagmentSystem.PLL.Services.Trainers.TrainersViewModel;

namespace GymManagmentSystem.PLL.Services.Trainers.Class;

public class TrainerServices : ItrainerServices
{
    private readonly IUnitOfWork _UnitOfWork;
    public TrainerServices(IUnitOfWork unitOfWork)
    {
        _UnitOfWork = unitOfWork;
    }

    public async Task<IEnumerable<TrainerViewModel>> GetTrainerAsync()
    {
        var Trainers = await _UnitOfWork.GetRepository<Trainer>().GetAllAsync();

        return Trainers.Select(x => new TrainerViewModel()
        {
            id = x.id,
            Name = x.Name,
            Email = x.Email,
            Phone = x.Phone,
            Specialty = x.Specialty,

        });
    }

    public async Task<TrainersDetailsViewModels?> TrainersDetails(int? Id)
    {
        if (Id == null || Id.Value == 0)
            return null;
        var trainers = await _UnitOfWork.GetRepository<Trainer>().GetByIdAsync(Id.Value);
        if (trainers == null)
            return null;
        var Model = new TrainersDetailsViewModels()
        {
            Name = trainers.Name,
            Email = trainers.Email,
            Phone = trainers.Phone,
            DateOfBirth = trainers.DateOfBirth,
            Specialty = trainers.Specialty,
            Address = $"{trainers.Address?.BuildingNumber} - {trainers.Address?.City} - {trainers.Address?.Street}"
        };
        return Model;
    }
    public async Task<bool> AddTrainer(CreateTrainerViewModel model)
    {
        try
        {
            var trainer = await _UnitOfWork.GetRepository<Trainer>().GetAllAsync();
            bool IsNotUniquePhone = trainer.Any(x => x.Phone == model.Phone);
            bool IsNotUniqueEmail = trainer.Any(x => x.Email == model.Email);
            if (IsNotUniquePhone || IsNotUniqueEmail)
                return false;
            var trainers = new Trainer()
            {
                Name = model.Name,
                Email = model.Email,
                Phone = model.Phone,
                DateOfBirth = model.DateOfBirth,
                Gender = model.Gender,
                Specialty = model.Specialty,
                Address = new Address()
                {
                    BuildingNumber = model.BuildingNumber,
                    City = model.City,
                    Street = model.Street,
                }
            };
             await _UnitOfWork.GetRepository<Trainer>().AddAsync(trainers) ;
            return await _UnitOfWork.SaveChangesAsync() > 0;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    public async Task<TrainerToUpdateViewModel?> EditTrainer(int? Id)
    {
        if (Id == null || Id.Value == 0)
            return null;
        var trainers = await _UnitOfWork.GetRepository<Trainer>().GetByIdAsync(Id.Value);
        if (trainers == null)
            return null;
        var model = new TrainerToUpdateViewModel()
        {
            id = trainers.id,
            Name = trainers.Name,
            Phone = trainers.Phone,
            Email = trainers.Email,
            BuildingNumber = trainers.Address.BuildingNumber,
            Specialty = trainers.Specialty,
            City = trainers.Address.City,
            Street = trainers.Address.Street,


        };
        return model;

    }

    public async Task<bool> UpdateTrainer(TrainerToUpdateViewModel model)
    {
        try
        {

            if (model == null)
                return false;
            var trainers = await _UnitOfWork.GetRepository<Trainer>().GetAllAsync();
            bool IsNotUniquePhone = trainers.Any(x => x.Phone == model.Phone && x.id != model.id);
            bool IsNotUniqueEmail = trainers.Any(x => x.Email == model.Email && x.id != model.id);
            if (IsNotUniqueEmail || IsNotUniquePhone)
                return false;
            var Trainer = await _UnitOfWork.GetRepository<Trainer>().GetByIdAsync(model.id);
            if (trainers == null)
                return false;
            Trainer.Email = model.Email;
            Trainer.Specialty = model.Specialty;
            Trainer.Phone = model.Phone;
            Trainer.Address.BuildingNumber = model.BuildingNumber;
            Trainer.Address.City = model.City;
            Trainer.Address.Street = model.Street;
             await _UnitOfWork.GetRepository<Trainer>().UpdateAsync(Trainer) ;
            return await _UnitOfWork.SaveChangesAsync() > 0;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    public async Task<bool> DeleteTrainerAsync(int? Id)
    {
        try
        {
            if(Id == null)
                return false;
            var trainer = await _UnitOfWork.GetRepository<Trainer>().GetByIdAsync(Id.Value);
            if(trainer == null)
                return false;
             await _UnitOfWork.GetRepository<Trainer>().DeleteAsync(trainer) ;
            return await _UnitOfWork.SaveChangesAsync() > 0;
        }

        catch
        {
            return false;
        }
    }
}

