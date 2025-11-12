using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace School.Fields
{
	public class subjectstudent
	{
		[ForeignKey("subjects")]
		public int? subject_id { get; set; }
		public subjects subjects { get; set; }

		[ForeignKey("students")]
		public int student_id { get; set; }
		public students students { get; set; }
	}
}

