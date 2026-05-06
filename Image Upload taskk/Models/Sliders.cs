using Image_Upload_taskk.Models.Base;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Image_Upload_taskk.Models
{
    public class Sliders:BaseEntity
    {
        //ImageUrl
        //[Required(ErrorMessage = "ImgeUrl is required...")]
        [StringLength(255, ErrorMessage = "ImageUrl must be less than 255 characters...")]
        public string? ImageUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }


        //Title Validations
        [Required(ErrorMessage = "Title is required...")]
        [StringLength(100, ErrorMessage = "Title must be less than 100 characters...")]
        public string Title { get; set; }

        //Description Validations
        [Required(ErrorMessage="Description is required...")]
        [StringLength(500, ErrorMessage = "Description must be less than 500 characters...")]
        public string Description { get; set; }

    }
}
