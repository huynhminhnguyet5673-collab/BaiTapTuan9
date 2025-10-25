namespace LTweb09_QLNS.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("tblEmloyee")]
    public partial class tblEmloyee
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int Id { get; set; }

        [StringLength(50)]
        public string Name { get; set; }

        [StringLength(30)]
        public string Gender { get; set; }

        [StringLength(100)]
        public string City { get; set; }

        public int? DeptId { get; set; }

        public virtual tblDeparment tblDeparment { get; set; }
    }
}
