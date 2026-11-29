using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ShoolProject.Data.Entities;

public class DepartmetSubject
{
    
        [Key]
        public int DeptSubID { get; set; }
        public int DID { get; set; }
        public int SubID { get; set; }

        [ForeignKey("DID")]
        public virtual Departments Department { get; set; }

        [ForeignKey("SubID")]
        public virtual Subject Subjects { get; set; }


}
