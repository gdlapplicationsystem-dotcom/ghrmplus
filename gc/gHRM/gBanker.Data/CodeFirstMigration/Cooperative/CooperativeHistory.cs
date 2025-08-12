namespace gHRM.Data.CodeFirstMigration.Cooperative
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CooperativeHistory")]
    public class CooperativeHistory
    {
        [Key]
        public int CooperativeHistoryId { get; set; }

        public int CooperativeConfigurationId { get; set; }

        public int EmployeeId { get; set; }

        public decimal CollectionAmount { get; set; }

        public DateTime CollectionHistoryDate { get; set; }

        public long CreateUser { get; set; }

        [Column(TypeName = "smalldatetime")]
        public DateTime CreateDate { get; set; }
    }
}
