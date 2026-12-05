namespace CinemaWebAppliation.Models
{
    public class ShowTime
    {
        public int Id { set; get; }

        public DateTime StartDate { set; get; }

        public DateTime EndDate { set; get; }

        public int MovieId { set; get; }

        public int HallId { set; get; }

        public Movie Movie { set; get; }
                                        /*
                                        each movie has many show times and the one show time belongs one movie (1-M)  
                                        */
        public Hall Hall { set; get; }
                                    /*
                                    each Hall supports many show times and the one show time is showed in one hall (1-M)  
                                    */

    }
}
