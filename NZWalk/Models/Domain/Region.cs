namespace NZWalk.Models.Domain
{
    public class Region
    {
        public Guid Id { get; set; }
        public String Code { get; set; }

        public String Name { get; set; }
        //It can be null
        public String? RegionImageUrl { get; set; }




    }
}
