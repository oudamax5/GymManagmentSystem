using GymManagmentSystem.PLL.Services.Trainers.TrainersViewModel;

namespace GymManagmentSystem.PLL.Services.Trainers.Interface;
public interface ItrainerServices
{
    public Task<IEnumerable<TrainerViewModel>> GetTrainerAsync();
    public Task<TrainersDetailsViewModels?> TrainersDetails(int? Id);
    public Task<bool> AddTrainer(CreateTrainerViewModel model);
    public Task<TrainerToUpdateViewModel?>EditTrainer(int? Id);
    public Task<bool>UpdateTrainer(TrainerToUpdateViewModel model);
    public Task<bool> DeleteTrainerAsync(int? Id);




}
