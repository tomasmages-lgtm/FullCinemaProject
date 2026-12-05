namespace CinemaWebAppliation.Models
{
    public class Cinema
    {
        public int Id { set; get; } // primary key for relation
        public string Name { set; get; } // must be required
        public string? Logo { set; get; } // optional 
    }
}
