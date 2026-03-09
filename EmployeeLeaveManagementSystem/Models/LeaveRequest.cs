using System.ComponentModel.DataAnnotations;

namespace EmployeeLeaveManagementSystem.Models
{
    public class LeaveRequest : IValidatableObject
    {
        public int Id { get; set; }

        public int EmployeeId { get; set; }

        public DateTime FromDate { get; set; }

        public DateTime ToDate { get; set; }

        public string Reason { get; set; }

        public string Status { get; set; }

        public Employee Employee { get; set; }
        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (FromDate > ToDate)
            {
                yield return new ValidationResult(
                    "From date must be earlier than or equal to To date.",
                    new[] { nameof(FromDate), nameof(ToDate) });
            }
        }
    }
}