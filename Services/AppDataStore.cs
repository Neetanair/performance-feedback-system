using PerformanceFeedbackSystem.Models;
using System.Collections.Concurrent;
using System.Threading;

namespace PerformanceFeedbackSystem.Services
{
    public class AppDataStore
    {
        private int _employeeSeq = 0;
        private int _feedbackSeq = 0;

        public List<Employee> Employees { get; } = new();
        public List<Feedback> Feedbacks { get; } = new();

        public AppDataStore()
        {
            // Seed some demo data
            var e1 = AddEmployee(new Employee { Name = "Alice Tan", Department = "Assembly" });
            var e2 = AddEmployee(new Employee { Name = "Bob Singh", Department = "QA" });
            var e3 = AddEmployee(new Employee { Name = "Chong Lee", Department = "Packaging" });

            AddFeedback(new Feedback { EmployeeId = e1.Id, ReviewerName = "Supervisor A", Rating = 4, Comments = "Consistent performer." });
            AddFeedback(new Feedback { EmployeeId = e2.Id, ReviewerName = "Supervisor B", Rating = 3, Comments = "Good, room to improve testing coverage." });
        }

        public Employee AddEmployee(Employee e)
        {
            e.Id = Interlocked.Increment(ref _employeeSeq);
            Employees.Add(e);
            return e;
        }

        public Feedback AddFeedback(Feedback f)
        {
            f.Id = Interlocked.Increment(ref _feedbackSeq);
            f.Date = f.Date == default ? DateTime.UtcNow : f.Date;
            Feedbacks.Add(f);
            return f;
        }
    }
}
