using MillitaryService.Models;
using System.ComponentModel.DataAnnotations;

namespace MillitaryService.DTOs
{
    public class LeaveRequestsDto
    {

        public Int64 PersonnelId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string Reason { get; set; } = string.Empty;
        public Int64 StatusId { get; set; }
        public DateTime RequestDate { get; set; }
    }
}
