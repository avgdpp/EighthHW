using HWLatypova.TaskManager.Statuses;
using LatypovaHW.Conpany.Workers;
namespace HWLatypova.TaskManager
{
    internal class Task
    {
        public string Description { get; set; }
        public DateTime DeadLine { get; set; }
        public Worker Boss { get; set; }
        public Worker Worker { get; set; }
        public TasksStatus Status { get; set; }
        public List<Report> Reports;
        public uint Period { get; set; }
        public Task(string description, uint timeForWork, Worker boss, Worker worker, uint period)
        {
            Description = description;
            DeadLine = DateTime.Now.Date.AddDays(timeForWork);
            Boss = boss;
            Worker = worker;
            Status = TasksStatus.Appointed;
            Reports = new List<Report>();
            Period = period;
        }
        public void Write()
        {
            Console.WriteLine($"описание {Description}, дедлайн {DeadLine}, дал задачу {Boss.JobTitle}, сделал {Worker.JobTitle} {Worker.Name}, количество репортов {Reports.Count()}, отчеты раз в {Period} дней");
        }
    }
}
