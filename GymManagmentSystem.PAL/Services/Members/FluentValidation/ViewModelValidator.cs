

using FluentValidation;
using GymManagmentSystem.PLL.Services.Members.ViewModels;

namespace GymManagmentSystem.PLL.Services.Members.FluentValidation;

public class ViewModelValidator : AbstractValidator<CreateMemberViewModel>
{
    public ViewModelValidator()
    {
        CreateMember();
        HealthRecord();
        MemberToUpdate();
    }
    private void CreateMember()
    {
        RuleFor(x => x.PhotoFile)
        .NotNull()
        .WithName("Profile Photo")
        .WithMessage("{PropertyName} Is Required");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name Is Required")
            .Matches(@"^[a-zA-Z\s]+$").WithMessage("Name can only contain letters and spaces");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email Is Required")
            .EmailAddress().WithMessage("Invalid email format");

        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone Number Is Required")
            .Matches(@"^(010|011|012|015)\d{8}$").WithMessage("Phone number must be a valid Egyptian mobile number");

        RuleFor(x => x.DateOfBirth)
            .NotEmpty().WithMessage("Date of Birth is required");

        RuleFor(x => x.Gender)
            .IsInEnum().WithMessage("Gender is required");

        RuleFor(x => x.BuildingNumber)
            .InclusiveBetween(1, 9000).WithMessage("Building Number must be between 1 and 9000");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City Is Required")
            .Length(2, 100).WithMessage("City must be between 2 and 100 characters")
            .Matches(@"^[a-zA-Z\s]+$").WithMessage("City can only contain letters and spaces");

        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("Street Is Required")
            .Length(2, 150).WithMessage("Street must be between 2 and 150 characters")
            .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("Street can only contain letters, numbers, and spaces");

        RuleFor(x => x.HealthRecordViewModel)
            .NotNull().WithMessage("Health record is required");
    }
    private void HealthRecord()
    {

        RuleFor(x => x.HealthRecordViewModel.Height)
            .InclusiveBetween(0.1m, 300m).WithMessage("Height must be greater than 0");


        RuleFor(x => x.HealthRecordViewModel.Weight)
            .InclusiveBetween(0.1m, 500m).WithMessage("Weight must be greater than 0");


        RuleFor(x => x.HealthRecordViewModel.BloodType)
            .NotEmpty().WithMessage("Blood Type Is Required")
            .MaximumLength(3).WithMessage("Blood type must be 3 characters or less");
    }
    private void MemberToUpdate()
    {
        RuleFor(x => x.Phone)
            .NotEmpty().WithMessage("Phone Number Is Required")
            .Matches(@"^(010|011|012|015)\d{8}$").WithMessage("Phone number must be a valid Egyptian mobile number");
        RuleFor(x => x.BuildingNumber)
            .InclusiveBetween(1, 9000).WithMessage("Building Number must be between 1 and 9000");

        RuleFor(x => x.City)
            .NotEmpty().WithMessage("City Is Required")
            .Length(2, 100).WithMessage("City must be between 2 and 100 characters")
            .Matches(@"^[a-zA-Z\s]+$").WithMessage("City can only contain letters and spaces");

        RuleFor(x => x.Street)
            .NotEmpty().WithMessage("Street Is Required")
            .Length(2, 150).WithMessage("Street must be between 2 and 150 characters")
            .Matches(@"^[a-zA-Z0-9\s]+$").WithMessage("Street can only contain letters, numbers, and spaces");
    }
}
