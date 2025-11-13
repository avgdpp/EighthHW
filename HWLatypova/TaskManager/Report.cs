using LatypovaHW.Conpany.Workers;

namespace HWLatypova.TaskManager
{
    internal class Report
    {
        public string Descriprtion { get; set; }
        public DateTime Date { get; set; }
        public Worker Worker { get; set; }
        public Report(string desctiption, DateTime date, Worker worker)
        {
            Descriprtion = desctiption;
            Date = date;
            Worker = worker;
        }
    }
}
