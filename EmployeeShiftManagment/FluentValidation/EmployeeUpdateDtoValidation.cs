using EmployeeShiftManagment.DTO_s;
using FluentValidation;

namespace EmployeeShiftManagment.FluentValidation
{
    public class EmployeeUpdateDtoValidation: AbstractValidator<EmployeeUpdateDto>
    {
        public EmployeeUpdateDtoValidation()
        {
            RuleFor(x => x.Id)
     .GreaterThan(0).WithMessage("Employee Id must be greater than 0.");

            RuleFor(x => x.EmployeeName)
                .NotEmpty().WithMessage("Employee name is required.")
                .MinimumLength(3).WithMessage("Employee name must be at least 3 characters long.")
                .MaximumLength(50).WithMessage("Employee name cannot exceed 50 characters.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Please enter a valid email address.");
        }
    }
}
