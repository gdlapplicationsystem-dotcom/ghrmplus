namespace gHRM.Data.CodeFirstMigration.Cooperative
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CooperativeConfiguration")]
    public partial class CooperativeConfiguration
    {
        public int CooperativeConfigurationId { get; set; }

        public int EmployeeId { get; set; }

        public decimal CollectionAmount { get; set; }

        public DateTime CollectionDate { get; set; }

        public long? CreateUser { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? CreateDate { get; set; }

        public long? UpdateUser { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime? UpdateDate { get; set; }

        public bool IsActive { get; set; }
        public int CollectionYear { get; set; }
        public int CollectionMonth { get; set; }
    }
}
