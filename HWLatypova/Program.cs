using HWLatypova.TaskManager;
using HWLatypova.TaskManager.Statuses;
using LatypovaHW.Conpany.Workers;
namespace HomeWork
{
    class Program
    {
        static bool InPeriod(uint period, DateTime deadLine, DateTime start, DateTime now)
        {
            int daysDiff = (int)(now - start).TotalDays;

            return daysDiff % period == 0;
        }
        static void Main()
        {
            Worker[] workers = new Worker[]
            {
                new Worker("Тимур", JobTitle.CEO),
                new Worker("Рашид", JobTitle.financialDirector),
                new Worker("О Ильхам", JobTitle.automationDirector),
                new Worker("Лукас", JobTitle.developer),
                new Worker("Оркадий", JobTitle.developer),
                new Worker("Володя", JobTitle.developer),
                new Worker("Ильшат", JobTitle.developer),
                new Worker("Иваныч", JobTitle.developer),
                new Worker("Илья", JobTitle.accountant),
                new Worker("Витя", JobTitle.accountant),
                new Worker("Ахмед", JobTitle.developer)
            };
            Project AstraLinux = new Project("VVP", "сделайте крутую операционка на базе unix ядра", 365, workers[0]);
            if (AstraLinux.Status == ProjectsStatus.Project)
            {
                AstraLinux.Tasks.Add(new HWLatypova.TaskManager.Task("скажи челам, чтобы нормально все сделали", 300, workers[0], workers[2], 60));
                AstraLinux.Tasks.Add(new HWLatypova.TaskManager.Task("считай деньги так, чтобы прибыли было больше", 300, workers[0], workers[1], 150));
                AstraLinux.Tasks.Add(new HWLatypova.TaskManager.Task("делай де", 200, workers[2], workers[3], 100));
                AstraLinux.Tasks.Add(new HWLatypova.TaskManager.Task("помогай с дровами", 180, workers[2], workers[4], 30));
                AstraLinux.Tasks.Add(new HWLatypova.TaskManager.Task("тести что у них получается", 220, workers[2], workers[5], 110));
                AstraLinux.Tasks.Add(new HWLatypova.TaskManager.Task("на тебе дрова", 240, workers[2], workers[6], 40));
                AstraLinux.Tasks.Add(new HWLatypova.TaskManager.Task("что нибуль делай", 100, workers[2], workers[7], 50));
                AstraLinux.Tasks.Add(new HWLatypova.TaskManager.Task("считай сколько мы потратили", 300, workers[1], workers[8], 150));
                AstraLinux.Tasks.Add(new HWLatypova.TaskManager.Task("считай сколько мы получили", 180, workers[1], workers[9], 90));
                AstraLinux.Tasks[7].Worker = workers[10];
            }
            AstraLinux.Status = ProjectsStatus.InProgress;
            DateTime start = DateTime.Now.Date;
            foreach (var task in AstraLinux.Tasks)
            {
                task.Status = TasksStatus.InWorking;
            }
            for (int delta = 0; delta < 360; delta += 10)
            {
                foreach (var task in AstraLinux.Tasks)
                {
                    if (task.Status == TasksStatus.InWorking)
                    {
                        if (task.DeadLine > start.AddDays(delta))
                        {
                            if (InPeriod(task.Period, task.DeadLine, start, start.AddDays(delta)))
                            {
                                Console.WriteLine("отчет сдан");
                                task.Reports.Add(new Report("никому ненужное описание", start.AddDays(delta), task.Worker));
                            }
                        }
                    }
                    else
                    {
                        task.Status = TasksStatus.InCheking;
                    }
                }
            }
            foreach (var task in AstraLinux.Tasks)
            {
                task.Status = TasksStatus.Done;
            }
            AstraLinux.Status = ProjectsStatus.Close;
            foreach (var task in AstraLinux.Tasks)
            {
                task.Write();
            }

        }
    }
}