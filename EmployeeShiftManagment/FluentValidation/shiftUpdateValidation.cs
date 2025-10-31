using EmployeeShiftManagment.DTO_s;
using FluentValidation;

namespace EmployeeShiftManagment.FluentValidation
{
    public class shiftUpdateValidation: AbstractValidator<ShiftUpdateDto>
    {
        public shiftUpdateValidation()
        {
            RuleFor(x => x.Id)
                .GreaterThan(0).WithMessage("Shift ID must be greater than 0.");

            RuleFor(x => x.StartTime)
                .NotEmpty().WithMessage("Start time is required.");

            RuleFor(x => x.EndTime)
                .NotEmpty().WithMessage("End time is required.")
                .GreaterThan(x => x.StartTime)
                .WithMessage("End time must be greater than start time.");
        }
    }
}
