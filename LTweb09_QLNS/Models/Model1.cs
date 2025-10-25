using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace LTweb09_QLNS.Models
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model1")
        {
        }

        public virtual DbSet<sysdiagram> sysdiagrams { get; set; }
        public virtual DbSet<tblDeparment> tblDeparments { get; set; }
        public virtual DbSet<tblEmloyee> tblEmloyees { get; set; }
     

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
        }
    }
}
