using System;
using System.ComponentModel.DataAnnotations;

namespace School.Fields
{
	public class subjectschool
	{
		[Key]
		public int subject_id { get; set; }
		
		public int school_id { get; set; }
	}
}

