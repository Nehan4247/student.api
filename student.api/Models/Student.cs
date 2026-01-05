using student.api.Models;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace student.api.Models
{
    [Table("studentMaster")]
    public class Student
    {
        [Key]
        public int StudentId { get; set; }
        [Required]
        public string StudentName { get; set; } = string.Empty;
        [Required,MaxLength(10)]
        public string MobileNo { get; set; } = string.Empty;
        [Required]
        public string email { get; set; } = string.Empty;
        public string city { get; set; } = string.Empty;
        public string state { get; set; } = string.Empty;
        public string pincode { get; set; } = string.Empty;
        public string addressLine1 { get; set; } = string.Empty;
        public string addressLine2 { get; set; } = string.Empty;


    }
}


//MobileNo
//email
//city
//state
//pincode
//addressLine1
//addressLine2
