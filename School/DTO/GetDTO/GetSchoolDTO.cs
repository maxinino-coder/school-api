using System;
namespace School.DTO.GetDTO
{
	public class GetSchoolDTO
	{
        public int School_id { get; set; }
        public string School_name { get; set; }
        public string Address { get; set; }
        public string Phone_number { get; set; }
        public string School_website { get; set; }
        public DateTime Established_date { get; set; }
        public int? Type_Id { get; set; }
        public string SchoolTypeName { get; set; }
    }
}

