using System;
using System.ComponentModel.DataAnnotations;

namespace School.Fields
{
    public class subject_teacher
	{

		[Key]
		public int id { get; set; }
		public int? subject_id { get; set; }

		public int? teacher_id { get; set; }
	}
}

