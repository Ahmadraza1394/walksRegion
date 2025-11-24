namespace NZWalksUI.Models
{
    public class AddRegionViewModel
    {
        public Guid Id { get; set; }       // ✅ matches regionDomain.Id
        public string Code { get; set; }   
        public string Name { get; set; }   
        public string RegionImageUrl { get; set; }  
    }
}
