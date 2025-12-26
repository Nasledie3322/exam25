 public class Rental
    {
        public int id { get; set; }
        public int carid { get; set; }
        public int customerid { get; set; }
        public DateTime rentdate { get; set; }
        public DateTime? returndate { get; set; }
        public decimal totalprice { get; set; }
    }