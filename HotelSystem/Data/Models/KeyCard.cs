using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Data.Models
{
    public class KeyCard
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        [Required]
        [MaxLength(50)]
        public string CardCode { get; set; } = string.Empty;
        [MaxLength(20)]
        public string Status { get; set; } = "Активний";
        [ForeignKey("Room")]
        public int RoomId { get; set; }
        public virtual Room Room { get; set; } = null!;
        [ForeignKey("Guest")]
        public int? GuestId { get; set; }
        public virtual Guest? Guest { get; set; }
        public DateTime ActivationDate { get; set; } = DateTime.UtcNow;
        public DateTime ExpiryDate { get; set; }
    }
}