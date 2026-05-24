using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace BulkyWebRazor_Temp.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }
        [Required] //Client-side validation
        [MaxLength(30)] //Client-side validation
        [DisplayName("Category Name")]
        public string Name { get; set; }
        [DisplayName("Display Order")]
        [Required]
        [Range(1, 100, ErrorMessage = "Display Order must be between 1 - 100")]//Client-side validation
        public int? DisplayOrder { get; set; }
    }
}
