using EmployeeShiftManagment.DTO_s;
using FluentValidation;

namespace EmployeeShiftManagment.FluentValidation
{
    public class WorkingHourValidation: AbstractValidator<WorkingHoursDto>
    {
        public WorkingHourValidation()
        {
            RuleFor(x => x.EmployeeId)
                .GreaterThan(0).WithMessage("Employee ID must be greater than 0.");

            RuleFor(x => x.EmployeeName)
                .NotEmpty().WithMessage("Employee name is required.")
                .MaximumLength(100).WithMessage("Employee name must not exceed 100 characters.");

            RuleFor(x => x.TotalHours)
                .GreaterThanOrEqualTo(0).WithMessage("Total hours cannot be negative.");
        }
    }
}
