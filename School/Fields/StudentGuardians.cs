using System;
using System.ComponentModel.DataAnnotations;

namespace School.Fields
{
	public class  studentguardians
	{
		[Key]
		public int student_id { get; set; }
		public int guardian_id { get; set; }
		// public int school_id { get; set; }
	}
}

