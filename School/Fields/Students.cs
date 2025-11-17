using System;
using System.ComponentModel.DataAnnotations;

namespace School.Fields
{
	public class students
	{
		[Key]
		public int id { get; set; }
        public string name { get; set; }     
        public DateTime date_of_birth { get; set; }
        public string student_contact { get; set; }
        public string student_address { get; set; }        
        public DateTime dayof_enrolment { get; set; }
        public DateTime? endof_enrolment { get; set; }
        public int gender_id { get; set; }
        public int school_id { get; set; }
        public int class_id { get; set; }
       public string school_name { get; set; }
        public string class_name { get; set; }

    }
}

