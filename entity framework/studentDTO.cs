using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace entity_framework
{
    [Table("Student")]
    public class studentDTO
    {
        [Key]
    
        public int StudentId { get; set; }              // student_ID (Primary Key, Identity)
        public string StudentName { get; set; }         // student_name (varchar(30), NOT NULL)
        public string StudentFatherName { get; set; }   // student_father_name (varchar(30), NOT NULL)
        public DateTime DateOfBirth { get; set; }       // date_of_birth (datetime, NOT NULL)
        public string Gender { get; set; }              // gender (varchar(10), NOT NULL)
        public bool? DeleteFlag { get; set; }           // delete_flag (bit, NULL)
    }
}

