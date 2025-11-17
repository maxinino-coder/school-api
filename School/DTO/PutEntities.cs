using System;
namespace School.DTO
{
    public class PutEntitiesSchool
    {
    public int School_id { get; set; }
    public string School_name { get; set; }
    public string Address { get; set; }
    public string Phone_number { get; set; }
    public string School_website { get; set; }
    public DateTime Established_date { get; set; }
    public int Type_Id { get; set; }
    }
    public class PutEntitiesStudent
    {
        public int Id { get; set; }
        public string Name { get; set; }
            
        public int Gurdian_Id { get; set; }
        public DateTime Dateofbirth { get; set; }
        public string Student_contant { get; set; }
        public string Student_address { get; set; }
        public int School_id { get; set; }
        public DateTime Dayof_enrollment { get; set; }
        public DateTime endof_enrolment { get; set; }
        public int Gender { get; set; }
        public int Class_Id    { get; set; }
        

    }
    public class PutEntitiesClass
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Class_address { get; set; }
        public string Acadamic_year { get; set; }
        public int School_id { get; set; }
        //public  List<int> Subject_id { get; set; }
    }
    public class PutEntitiesGuardian
    {
        public int Guardian_id { get; set; }
        public string Address { get; set; }
        public string Name { get; set; }
        public string Guardian_contant { get; set; }
        public List<int> Student_id { get; set; }
        public string Occupation { get; set; }
        public int Gender { get; set; }
        public string Email_address { get; set; }
        public int School_id { get; set; }
        
    }
    public class PutEntitiesSubject
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Subject_code { get; set; }
        public int Credit_hours { get; set; }
        public List<int> Teacher_Id { get; set; }
        public int School_id { get; set; }
        public int ClassId { get; set; }
    }

    public class PutEntitesStaff
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public string Telephone_number { get; set; }
        public int  Position_Id{ get; set; }
        public int Fieldofwork_Id { get; set; }
        public DateTime Dateofhire { get; set; }
        public int Qualification_Id { get; set; }
        public int Gender { get; set; }
        public DateTime Endofservice { get; set; }
        public int School_id { get; set; }
        public string Email_address { get; set; }
    }
    public class PutEntitiesFess
    {
        public int FeesId { get; set; }
        public int SchoolId { get; set; }
        public int Amount { get; set; }
    //    public string AcadamicYear { get; set; }
    }
    public class PutEntitiesStudentPayment
    {
       // public int StudentPaymentId { get; set; }
        //public int Balance { get; set; }
        public int Amount_paid { get; set; }
        public int StudentId { get; set;}
        public int ClassId { get; set; }
        public string AcadamicYear { get; set; }
        public int SchoolId { get; set; }
    }
    public class PutRetireFee
    {
        public int FeesId { get; set; }
        public int SchoolId { get; set; }
        //public int Amount { get; set; }
        public int StatusId { get; set; }
    }

    //public class PutEntitiesGender
    //{
    //    public int Gender { get; set; }
    //}
    //public class PutEntitiesPosition
    //{
    //    public int Id { get; set; }
    //    public string Position_name { get; set; }
    //}

    //public class PutEntitiesQualification
    //{
    //    public int Id { get; set; }
    //    public string Qualification_name { get; set; }
    //}

    //public class PutEntitiesFieldOf_Work
    //{
    //    public int Id { get; set; }
    //    public string FieldOf_Work_name { get; set; }
    //}



}

