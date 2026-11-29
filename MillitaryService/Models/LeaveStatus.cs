using System.ComponentModel.DataAnnotations;

namespace MillitaryService.Models
{
    public class LeaveStatus
    {
        [Key]
        public Int64 Id { get; set; }

        [Required, MaxLength(50)]
        public string Name { get; set; } = string.Empty;
    }
}
