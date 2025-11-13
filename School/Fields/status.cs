using System;
using System.ComponentModel.DataAnnotations;

namespace School.Fields
{
	public class status
	{
		[Key]
		public int id { get; set; }
		public int status_id { get; set;}
		public string status_name { get; set; }
	}
}

