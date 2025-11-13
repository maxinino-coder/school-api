using System;
using System.ComponentModel.DataAnnotations;

namespace School.Fields
{
	public class fees
	{
		[Key]
		public int id { get; set; } //automatically set by Database
		public int fees_id {get; set;}
		public int school_id { get; set;}
		public decimal amount { get; set; }
		public int class_id { get; set; }

	}
}

