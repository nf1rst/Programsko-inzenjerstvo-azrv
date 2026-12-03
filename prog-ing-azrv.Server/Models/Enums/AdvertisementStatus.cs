namespace prog_ing_azrv.Server.Models.Enums
{
    public class AdvertisementStatus
    {
        public int Id{ get; set; }
        public string Name{ get; set; }
        public ICollection<Advertisement>Advertisments{ get; set; }
    }
}
