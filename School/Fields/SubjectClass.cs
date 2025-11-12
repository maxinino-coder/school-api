using System;
using System.ComponentModel.DataAnnotations;

namespace School.Fields
{
	public class subjectclass
	{
		[Key]
		public int? subject_id { get; set; }
		public int? class_id { get; set; }
	}
}

