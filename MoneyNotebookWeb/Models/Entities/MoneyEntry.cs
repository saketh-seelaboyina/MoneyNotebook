namespace MoneyNotebookWeb.Models.Entities
{
    public class MoneyEntry
    {
        public int Id { get; set; }
        public DateOnly Date { get; set; }
        public TimeOnly Time { get; set; }
        public decimal Amount { get; set; }
        public string? Reason { get; set; }
    }
}
