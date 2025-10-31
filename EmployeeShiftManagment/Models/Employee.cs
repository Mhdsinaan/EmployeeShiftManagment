using EmployeeShiftManagment.Base_Class;

namespace EmployeeShiftManagment.Models
{
    public class Employee:BaseEntity
    {
        public int ID { get; set; }
        public string EmployeeName { get; set; }
        public string Email { get; set; }


        public ICollection<Shift> Shift { get; set; }


    }
}
