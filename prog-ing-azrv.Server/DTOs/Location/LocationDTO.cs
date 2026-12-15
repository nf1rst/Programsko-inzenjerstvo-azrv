using prog_ing_azrv.Server.Models;

namespace prog_ing_azrv.Server.DTOs.Location
{
    public class LocationDTO
    {
        public int Id { get; set; }
        public string Address { get; set; } = String.Empty;
        public string? Description { get; set; }
    }
}
