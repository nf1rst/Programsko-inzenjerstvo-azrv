namespace prog_ing_azrv.Server.Models
{
    public class Location
    {
        public int Id{ get; set; }
        public string Address{ get; set; }
        public string? Description{ get; set; }
        public ICollection<Advertisement> Advertisements{ get; set; }
    }
}
