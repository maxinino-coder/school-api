using System;
using System.ComponentModel.DataAnnotations;
namespace School.Fields
{
    public class classes
    {
        [Key]
        public int id { get; set; }
        public string name { get; set; }
        public string class_address { get; set; }
        public string acadamic_year { get; set; }
        public int school_id { get; set; }
        public string school_name {get;set;}
       // public List<int> subject { get; set; }
    }
}

 