using System;
using System.ComponentModel.DataAnnotations;

namespace School.Fields
{
	public class gender
	{
		[Key]
		public int gender_id { get; set; }
		public string gender_name { get; set; }
	}
}

