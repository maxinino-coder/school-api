using System;
using System.ComponentModel.DataAnnotations;

namespace School.Fields
{
	public class staff
	{
		[Key]
		public int id { get; set; }
		public string name { get; set; }
        public string location { get; set; }
        public string telephone_number { get; set; }
        public int position_id { get; set; }
        public int fieldof_work_id { get; set; }
        public DateTime date_of_hire { get; set; }
        public int qualification_id { get; set; }
        public int gender_id { get; set; }
        public DateTime? end_of_service { get; set; }
        public int school_id { get; set; }
        public string email_address { get; set; }
    }
}

