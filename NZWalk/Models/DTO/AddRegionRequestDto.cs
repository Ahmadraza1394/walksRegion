using System.ComponentModel.DataAnnotations;

namespace NZWalk.Models.DTO
{
    public class AddRegionRequestDto
    {
        [Required]
        [MinLength(3,ErrorMessage ="the min length should be at least 3 charater")]
        [MaxLength(7,ErrorMessage ="the max length should be at least 7 charater")]
        public string Code { get; set; }   // ✅ matches regionDomain.Code
        [Required]
        [MinLength(3, ErrorMessage = "the min length should be at least 3 charater")]
        [MaxLength(100, ErrorMessage = "the max length should be at least 100 charater")]
        public string Name { get; set; }   // ✅ matches regionDomain.Name
       
        public string RegionImageUrl { get; set; }  // ✅ matches regionDomain.RegionImageUrl
    }
}
