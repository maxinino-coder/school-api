using System;
using System.ComponentModel.DataAnnotations;

namespace School.Fields
{
	public class subjects
	{
		[Key]
        public int id { get; set; }
        public string name { get; set; }
        public int subject_code { get; set; }
        public int credit_hours { get; set; }
        
        //public int teacher_id { get; set; }
       // public int school_id { get; set; }
    }
}

