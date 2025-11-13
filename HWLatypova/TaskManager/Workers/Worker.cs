using System.Runtime;

namespace LatypovaHW.Conpany.Workers
{
    internal class Worker
    {
        private string _name;
        private JobTitle _jobTitle;
        private DateTime? _busy;
        private JobTitle? _from;
        public string Name { get; set; }
        public JobTitle JobTitle { get; set; }
        public DateTime? Busy { get; set; }
        public JobTitle? From { get; set; }

        public Worker(string name, JobTitle jobTitle)
        {
            Name = name;
            JobTitle = jobTitle;
            Busy = null;
            From = null;
        }
        public void Write()
        {
            Console.WriteLine($"{Name}, {JobTitle}, {(Busy is null? "халявит": $"занят до {Busy}")}, {(From is null? "радуется жинзни": $"ненавидит сотрудника с должносью {From}")}");
        }
    }
}
