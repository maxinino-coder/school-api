using System;
namespace School.DTO.GetDTO
{
	public class GetStudentDTO
	{
        public int Student_id { get; set; }
        public string Name { get; set; }
        public DateTime Dateofbirth { get; set; }
        public string Student_contant { get; set; }
        public string Student_address { get; set; }
        public DateTime Dayof_enrollment { get; set; }
        public DateTime? endof_enrolment { get; set; }
        public int Gender { get; set; }
        public int School_id { get; set; }
        public int Class_Id { get; set; }
        public string SchoolName { get; set; }
    }
}

