using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gHRM.Data.CodeFirstMigration.Inventory
{
	[Table("inv.PurchaseAdjustment")]
	public class PurchaseAdjustment
    {
		[Key]
		public long Id { get; set; }
		public string PAdjustmentNo { get; set; }
		public int StoreId { get; set; }
		public DateTime Date { get; set; }
		public long StockInId { get; set; }
		public long CreateUser { get; set; }
		public DateTime CreateDate { get; set; }
	}
}
