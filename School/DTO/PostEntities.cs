using System;
using School.Enum;

namespace School.DTO
{
	public class PostEntitiesSchool
	{
       // public int School_id { get; set; }
        public string School_name { get; set; }
        public string Address { get; set; }
        public string Phone_number { get; set; }
        public string School_website { get; set; }
        public DateTime Established_date { get; set; }
       // public int Type_Id { get; set; }
    }
	public class PostEntitiesStudent
    {
        //public int Student_id { get; set; }
        public string Name { get; set; }
        //public string Gurdaian_name { get; set; }
        //public int Gurdian_Id { get; set; }
        public DateTime Dateofbirth { get; set; }
        public string Student_contant { get; set; }
        public string Student_address { get; set; }
        //public string Gurdain_address { get; set; }
        public DateTime Dayof_enrollment { get; set; }
        public DateTime endof_enrolment { get; set; }
        public int Gender { get; set; }
        public int School_id { get; set; }
        public int Class_Id {get; set; }
       // public int GradeId { get; set; }
    }
	public class PostEntitiesClass
    {
      // public int Class_id { get; set; }
        public string Name { get; set; }
        public string Class_address { get; set; }
        public string Acadamic_year { get; set; }
        public int School_id { get; set; }
        //public List<int> Subject_id { get; set; }
    }
	public class PostEntitiesGuardian
    {
        //public int Gurdian_id { get; set; }
        public string Address { get; set; }
        public string Name { get; set; }
        public string Guardian_contant { get; set; }
        public List<int> Student_id { get; set; }
        public string Occupation { get; set; }
        public int Gender { get; set; }
        public string Email_address { get; set; }
        public int School_id { get; set; }

    }
    public class PostEntitiesSubject
    {
       // public int Subject_id { get; set; }
        public string Name { get; set; }
        public int Subject_code { get; set; }
        public int Credit_hours { get; set; }
        public List<int> Teacher_Id { get; set; }
        public int School_Id { get; set; }
        public int ClassId { get; set; }
    }
	public class PostEntitesStaff
    {
       // public int Staff_id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Telephone_number { get; set; }
        public int Position_Id { get; set; }
        public int Fieldofwork_Id { get; set; }
        public DateTime Dateofhire { get; set; }
        public int Qualification_Id { get; set; }
        public int Gender { get; set; }
        public DateTime Endofservice { get; set; }
        public int School_id { get; set; }
        public string Email_address { get; set; }
       // public string Specialization { get; set; }
    }
    //public class PostEntitiesGender
    //{
    //    //public int Gender_Id { get; set; }
    //    public string Gender_Name { get; set; }

    //}
    public class PostEntitiesPosition
    {
       // public int Id { get; set; }
        public string Position_name { get; set; }
        public int School_Id { get; set; }
    }

    public class PostEntitiesQualification
    {
       // public int Id { get; set; }
        public string Qualification_name { get; set; }
        public int School_Id { get; set; }
    }

    public class PostEntitiesFieldOf_Work
    {
//public int Id { get; set; }
        public string FieldOf_Work_name { get; set; }
        public int School_Id { get; set; }
    }

    public class PostEntitiesType
    {
       // public int Id { get; set; }
        public string Type_Name { get; set; }
        public int School_Id { get; set; }
    }
    public class PostEntitiesFess
    {
        public int SchoolId { get; set; }
        public int Amount { get; set; }
        public int ClassId { get; set; }
        public string AcadamicYear { get; set; }
    }
    public class PostEntitiesStudentPayment
    {
       // public int StudentPaymentId { get; set; }
       // public decimal Balance { get; set; }
        //public decimal Amount_paid { get; set; }
        public int StudentId { get; set; }
        //public int Time { get; set; }
        public int ClassId { get; set; }
        //public int StatusId { get; set; }
        public int SchoolId { get; set; }
        public string AcadamicYear { get; set; }
        //public string SchoolName { get; set; }
    }
    //public class PostGradeEntities
    //{
    //    //public int Id { get; set; }
    //   // public int GradeId { get; set; }
    //    public string GradeName { get; set; }
    //    public int SchoolId { get; set; }
    //}
    public class PostStatusEntities
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; }
    }
}

