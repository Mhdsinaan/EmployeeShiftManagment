using EmployeeShiftManagment.Base_Class;

namespace EmployeeShiftManagment.Models
{
    public class Shift:BaseEntity
    {
        public int Id { get; set; }
        public int EmployeeID { get; set; }
        public DateTime StartTime { get; set; }

        public DateTime EndTime { get; set; }


        public Employee employee { get; set; }

    }
}
