using SRMS.Data.Commons;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SRMS.Data.Entities
{
    [Table("Employee")]
    public partial class Employee : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]

        //[ForeignKey(nameof(Party))]
        public override int Id { get; set; }     // 1

        [StringLength(255)]
        public string ImageUrl { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18, 0)")]
        public decimal? Salary { get; set; }

        [StringLength(255)]
        public string JobName { get; set; } = string.Empty;

        [Column(TypeName = "datetime")]
        public DateTime HireDate { get; set; }

        //[ForeignKey(nameof(Account))]
        public int AccountId { get; set; }               // 2


        //[ForeignKey(nameof(DepartmentEmployee))]
        public int DepartmentId { get; set; }        // 3

        // public bool? IsActive { get; set; }

        // Party  ok ok
        //[InverseProperty(nameof(Party.Employee))]            // 1
        //public virtual Party Party { get; set; } = null!;

        //// Account  ok ok 
        //[InverseProperty(nameof(Account.Employee))]
        //public virtual Account Account { get; set; } = null!;     //  2

        //// department Employee ok ok 
        //[InverseProperty(nameof(DepartmentEmployee.Employees))]
        //public virtual DepartmentEmployee DepartmentEmployee { get; set; } = null!;

        //// Production Manager ok ok -> children
        //[InverseProperty(nameof(ProductionManager.Employee))]
        //public virtual ProductionManager? ProductionManager { get; set; }

        //// Admin -> children 
        //[InverseProperty(nameof(Admin.Employee))]
        //public virtual Admin? Admin { get; set; }

        //// OtherEmployee -> children 
        //[InverseProperty(nameof(OtherEmployee.Employee))]
        //public virtual OtherEmployee? OtherEmployee { get; set; }

        //// DeliveryPerson -> children 
        //[InverseProperty(nameof(DeliveryPerson.Employee))]
        //public virtual DeliveryPerson? DeliveryPerson { get; set; }

        ////  Inventory Manager -> children

        //[InverseProperty(nameof(InventoryManager.Employee))]
        //public virtual InventoryManager? InventoryManager { get; set; }

        //// Cashier -> children

        //[InverseProperty(nameof(Cashier.Employee))]
        //public virtual Cashier? Cashier { get; set; }

        //// Attendance  Has
        //[InverseProperty(nameof(Attendance.HasAttendance))]
        //public virtual ICollection<Attendance> AttendanceHas { get; set; } = new List<Attendance>();

     

        //// Bouns Employee
        //[InverseProperty(nameof(BonusEmployee.Employee))]
        //public virtual ICollection<BonusEmployee> BonusEmployees { get; set; } = new List<BonusEmployee>();

        ////  Employee Add Cost
        //[InverseProperty(nameof(Cost.Employee))]
        //public virtual ICollection<Cost> Costs { get; set; } = new List<Cost>();

        //// Employee Have Navigation

        //[InverseProperty(nameof(Deduction.EmployeeHave))]
        //public virtual ICollection<Deduction> Deductions { get; set; } = new List<Deduction>();


        //// Employee loan Give 
        //[InverseProperty(nameof(Loan.EmployeeGives))]
        //public virtual ICollection<Loan> LoanEmployeeGives { get; set; } = new List<Loan>();

        //// Employee Loan Takes
        //[InverseProperty(nameof(Loan.EmployeeTakes))]
        //public virtual ICollection<Loan> LoanEmployeeTakes { get; set; } = new List<Loan>();

        //// Employee Gives Salary Due
        //[InverseProperty(nameof(SalaryDue.EmployeeGives))]
        //public virtual ICollection<SalaryDue> SalaryDueEmployeeGives { get; set; } = new List<SalaryDue>();

        //// Employee Takes Salary Due
        //[InverseProperty(nameof(SalaryDue.EmployeeReceives))]
        //public virtual ICollection<SalaryDue> SalaryDueEmployeeReceives { get; set; } = new List<SalaryDue>();

        ////  Employee Meals
        //[InverseProperty(nameof(EmployeeMeal.Employee))]
        //public virtual ICollection<EmployeeMeal> EmployeeMeals { get; set; } = new List<EmployeeMeal>();

        //// Employee Shift
        //[InverseProperty(nameof(EmployeeShift.Employee))]
        //public virtual ICollection<EmployeeShift> EmployeeShifts { get; set; } = new List<EmployeeShift>();

        ////  Journal Entry
        //[InverseProperty(nameof(JournalEntry.Employee))]
        //public virtual ICollection<JournalEntry> JournalEntries { get; set; } = new List<JournalEntry>();


    }
}
