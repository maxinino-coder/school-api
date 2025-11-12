using System;
using System.ComponentModel.DataAnnotations;

namespace School.Fields
{
	public class studentclass
	{
		[Key]
		public  int student_id { get; set; }
		public int class_id { get; set; }
	}
}

