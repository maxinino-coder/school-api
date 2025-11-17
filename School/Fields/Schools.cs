using System;
using System.ComponentModel.DataAnnotations;

namespace School.Fields
{
	public class schools
	{
        

        [Key]
		public int id { get; set; }
        public string name { get; set; }
        public string address { get; set; }
        public string phone_number { get; set; }
        public string website { get; set; }
        public DateTime established_date { get; set; }
        public int? type_id { get; set; }
        public string? schooltype_name { get; set; }
        
    }
}

