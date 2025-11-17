using System;
using System.ComponentModel.DataAnnotations;
using School.Enum;

namespace School.Fields
{
	public class studentpayment
	{
		[Key]
		public int id { get; set;} //automatically set by DataBase
		public int studentpayment_id { get; set; }
		public decimal balance { get; set; }
		public decimal? amount_paid { get; set;}
		public DateTime recorded_at { get; set; }
		public int student_id { get; set; }
		public int class_id { get; set; }
		public int status_id { get; set; }
		public int school_id { get; set; }
		public string school_name { get; set; }
		public string acadamic_year { get; set; }
		public string student_name { get; set; }
		public string class_name { get; set; }

	}
}

