using HWLatypova.TaskManager.Statuses;
using LatypovaHW.Conpany.Workers;

namespace HWLatypova.TaskManager
{
    internal class Project
    {
        public string Description { get; set; }
        public DateTime DeadLine { get; set; }
        public string Client {  get; set; }
        public Worker TeamLeed { get; set; }
        public List<Task> Tasks;
        public ProjectsStatus Status { get; set; }
        public Project(string client, string description, uint timeForWork,Worker CEO)
        {
            Description = description;
            DeadLine = DateTime.Now.Date.AddDays(timeForWork);
            Client = client;
            TeamLeed = CEO;
            Status = ProjectsStatus.Project;
            Tasks = new List<Task>();
        }
    }
}
