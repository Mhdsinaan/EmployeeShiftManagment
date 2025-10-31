using EmployeeShiftManagment.DTO_s;
using FluentValidation;

namespace EmployeeShiftManagment.FluentValidation
{
    public class EmployeeDtoValidation: AbstractValidator<EmployeeDto>
    {
        public EmployeeDtoValidation()
        {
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
