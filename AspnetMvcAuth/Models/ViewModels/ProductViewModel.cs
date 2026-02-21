using System.ComponentModel.DataAnnotations;

namespace AspnetMvcAuth.Models.ViewModels
{
    public class ProductViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Məhsul adı daxil edilməlidir")]
        [StringLength(100, ErrorMessage = "Ad 100 simvoldan uzun ola bilməz")]
        [Display(Name = "Məhsul adı")]
        public string Name { get; set; }

        [StringLength(500, ErrorMessage = "Təsvir 500 simvoldan uzun ola bilməz")]
        [Display(Name = "Təsvir")]
        public string Description { get; set; }

        [Required(ErrorMessage = "Qiymət daxil edilməlidir")]
        [Range(0.01, 10000, ErrorMessage = "Qiymət 0.01 ilə 10000 arasında olmalıdır")]
        [Display(Name = "Qiymət")]
        public decimal Price { get; set; }
    }
}