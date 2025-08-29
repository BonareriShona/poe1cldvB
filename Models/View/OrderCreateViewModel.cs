using System.ComponentModel.DataAnnotations;

namespace ABCRetailers.Models
{
    public class OrderCreateViewModel
    {
        [Required]
        [Display(Name = "Customer")]
        public int CustomerId { get; set; }

        [Required]
        [Display(Name = "Product")]
        public int ProductId { get; set; }

        [Required]
        [Range(1, 1000, ErrorMessage = "Please enter a valid quantity")]
        public int Quantity { get; set; }

        [Display(Name = "Proof of Payment")]
        public IFormFile? ProofOfPayment { get; set; }  // File upload for receipts
    }
}
