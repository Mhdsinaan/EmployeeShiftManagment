namespace EmployeeShiftManagment.Base_Class
{
    public class BaseEntity
    {
        public bool IsDelete { get; set; } = false;
        public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
        public int CreatedBy { get; set; }
        public DateTime? ModifiedOn { get; set; } = null!;
        public int? ModifiedBy { get; set; } = null!;
        public DateTime? DeletedOn { get; set; } = null!;
        public int? DeletedBy { get; set; } = null!;
        public bool IsActive { get; set; } = true;
    }
}
