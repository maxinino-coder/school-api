using System;
using System.ComponentModel.DataAnnotations;

namespace School.Fields
{
	public class guardians
	{
        [Key]
		public int guardian_id { get; set; }
        public string address { get; set; }
        public string name { get; set; }
        public string guardian_contact { get; set; }
        //public int student_id { get; set; }
        public string occupation { get; set; }
        public int gender_id { get; set; }
        public string email_address { get; set; }
        public int school_id { get; set; }
    }
}

