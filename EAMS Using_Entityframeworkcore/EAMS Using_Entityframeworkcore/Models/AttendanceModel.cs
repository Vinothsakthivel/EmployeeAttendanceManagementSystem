using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EAMS_Using_Entityframeworkcore.Models
{
    public class AttendanceModel
    {
        [Key]
        public int AttendanceId { get; set; }

        [Required]
        public int EmployeeId { get; set; }

        [ForeignKey("EmployeeId")]
        public EmployeeModel? Employee { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime AttendanceDate { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan CheckIn { get; set; }

        [Required]
        [DataType(DataType.Time)]
        public TimeSpan CheckOut { get; set; }

    }
}
