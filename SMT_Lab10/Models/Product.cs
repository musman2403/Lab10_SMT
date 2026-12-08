using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SMT_Lab10.Models
{
    [Table("products")]
    public class Product
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        [Column("description")]
        public string Description { get; set; } = string.Empty;

        [StringLength(255)]
        [Column("image")]
        public string? Image { get; set; }

        [Column("price")]
        public int Price { get; set; }

        [Column("quantity")]
        public int Quantity { get; set; }

        [Required]
        [StringLength(150)]
        [Column("status")]
        public string Status { get; set; } = "Active";
    }
}
