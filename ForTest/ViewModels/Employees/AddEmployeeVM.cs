using ForTest.Data.Models;
using System.ComponentModel.DataAnnotations.Schema;

namespace ForTest.ViewModels.Employees
{
    public class AddEmployeeVM
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }

        public int SalaryId { get; set; }
        public int DepartmentId { get; set; }
    }
}
