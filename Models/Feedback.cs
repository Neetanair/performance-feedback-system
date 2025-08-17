using System.ComponentModel.DataAnnotations;

namespace PerformanceFeedbackSystem.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public string Comments { get; set; }
        public int Rating { get; set; }

        // Foreign key
        public int EmployeeId { get; set; }

        // Navigation property
        public Employee Employee { get; set; }
    }
}


