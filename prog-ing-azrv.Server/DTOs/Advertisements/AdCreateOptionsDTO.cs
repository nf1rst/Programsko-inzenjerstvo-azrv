using prog_ing_azrv.Server.DTOs.Location;

namespace prog_ing_azrv.Server.DTOs.Advertisements
{
    public class OfferedSkillDTO
    {
        public int SkillId { get; set; }
        public string SkillName { get; set; } = "";
        public int Level { get; set; }
    }

    // Sve što forma "Novi oglas" treba znati, u jednom odgovoru.
    public class AdCreateOptionsDTO
    {
        public List<OfferedSkillDTO> OfferedSkills { get; set; } = new();
        public List<LocationDTO> Locations { get; set; } = new();
    }
}
