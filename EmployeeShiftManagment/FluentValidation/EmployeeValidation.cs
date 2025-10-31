using EmployeeShiftManagment.Models;
using FluentValidation;

namespace EmployeeShiftManagment.FluentValidation
{
    public class EmployeeValidation:AbstractValidator<Employee>

    {
        public EmployeeValidation()
        {
            RuleFor(e => e.EmployeeName)
                .NotEmpty().WithMessage("Employee name is required.")
                .MinimumLength(3).WithMessage("Employee name must be at least 3 characters long.");

            RuleFor(e => e.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
        }
    }
}
