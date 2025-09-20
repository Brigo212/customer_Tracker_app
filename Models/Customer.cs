using System.ComponentModel.DataAnnotations;

namespace CustomerTrackerApp.Models
{
    public class Customer
    {
        public int Id { get; set; }


        [Required, StringLength(200)]
        public string Name { get; set; } = "";


        [Required, StringLength(400)]
        public string Address { get; set; } = "";


        [Phone, StringLength(50)]
        public string? Telephone { get; set; }


        [Display(Name = "Contact Person Name"), StringLength(200)]
        public string? ContactPersonName { get; set; }


        [Display(Name = "Contact Person Email"), EmailAddress, StringLength(200)]
        public string? ContactPersonEmail { get; set; }


        [Display(Name = "VAT Number"), StringLength(50)]
        public string? VatNumber { get; set; }
    }
}
