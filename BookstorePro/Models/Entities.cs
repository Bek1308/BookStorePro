// Models/Entities.cs (Currency updated to USD – all in English)
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Identity;

namespace BookstorePro.Models
{
    public class AppUser : IdentityUser
    {
        // Additional fields can be added later
    }

    public class Book
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required")]
        [StringLength(200)]
        [Display(Name = "Title")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Author is required")]
        [StringLength(150)]
        [Display(Name = "Author")]
        public string Author { get; set; } = string.Empty;

        [StringLength(100)]
        [Display(Name = "Publisher")]
        public string? Publisher { get; set; }

        [Required(ErrorMessage = "Price is required")]
        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Price (USD)")]
        public decimal Price { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Cost Price (USD)")]
        public decimal CostPrice { get; set; } = 0;

        [Required]
        [Display(Name = "Stock Quantity")]
        public int StockQuantity { get; set; } = 0;

        [StringLength(13)]
        [Display(Name = "ISBN")]
        public string? ISBN { get; set; }

        [Display(Name = "Year Published")]
        public int? YearPublished { get; set; }

        [StringLength(1000)]
        [DataType(DataType.MultilineText)]
        [Display(Name = "Description")]
        public string? Description { get; set; }

        [Display(Name = "Cover Image")]
        public string? CoverImageUrl { get; set; }

        [Display(Name = "Section")]
        [StringLength(100)]
        public string? Section { get; set; }

        [Display(Name = "Shelf Number")]
        [StringLength(50)]
        public string? Shelf { get; set; }

        [Display(Name = "Row / Level")]
        public int? Row { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Sale> Sales { get; set; } = new List<Sale>();
    }

    public class Sale
    {
        public int Id { get; set; }

        public int BookId { get; set; }

        [Required]
        [Range(1, int.MaxValue)]
        [Display(Name = "Quantity")]
        public int Quantity { get; set; } = 1;

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Unit Price (USD)")]
        public decimal UnitPrice { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        [Display(Name = "Total Price (USD)")]
        public decimal TotalPrice { get; set; }

        [Display(Name = "Sale Date")]
        public DateTime SaleDate { get; set; } = DateTime.UtcNow;

        [Display(Name = "Cancelled")]
        public bool IsCancelled { get; set; } = false;

        public DateTime? CancelledAt { get; set; }

        [StringLength(500)]
        [Display(Name = "Cancel Reason")]
        public string? CancelReason { get; set; }

        public Book Book { get; set; } = null!;
    }
}