namespace NZWalksUI.Models.DTO
{
    public class RegionDto
    {
        public Guid Id { get; set; }       // ✅ matches regionDomain.Id
        public string Code { get; set; }   // ✅ matches regionDomain.Code
        public string Name { get; set; }   // ✅ matches regionDomain.Name
        public string RegionImageUrl { get; set; }  // ✅ matches regionDomain.RegionImageUrl
    }
}
