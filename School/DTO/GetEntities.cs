using System;
namespace School.DTO
{
    public class GetEntitiesSchoolById
        {
            public int School_id { get; set; }


        }
    public class GetEntitiesSchoolBySearch
    {
        public string School_name { get; set; }
    }
    public class GetEntitiesStudentById
        {
         
            public int Student_id { get; set; }
        }
    public class GetEntitiesStudentByName
    {
       
        public string Student_name { get; set; }
    }
    public class GetEntitiesClassById
        {
          public int  Class_id { get; set; }
        }
    public class GetEntitiesClassBySearch
    {
       // public int School_id { get; set; }
        public string Class_name { get; set; }
    }
    public class GetEntitiesGuardianById
    {

            public int Guardian_id { get; set; }
        }
    public class GetEntitiesGuardianBySearch
    {
        //public int Gurdian_id { get; set; }
        public string Guardian_name { get; set; }
    }
    public class GetEntitiesSubjectById
        {
            public int Subject_id { get; set; }

        }
    public class GetEntitiesSubjectBySearch
    {

        public string Subject_name { get; set; }
    }
    public class GetEntitesStaffById
        {

            public int Staff_id { get; set; }
        }
    public class GetEntitesStaffBySearch
    {
       // public int School_id { get; set; }
        public string Staff_name { get; set; }
    }
    public class GetEntiesGender
        {
            public int Gender { get; set; }
        }

    public class GetEntitiesPositionBy_Id
    {
        public int Id { get; set; }
        public int School_Id { get; set; }
    }
    public class GetEntitiesPositionBy_Search
    {
       
        public string Position_name { get; set; }
        public int School_Id { get; set; }
    }


    public class GetEntitiesQualificationBy_Id
    {
        public int Id { get; set; }
        public int School_Id { get; set; }
    }
    public class GetEntitiesQualificationBy_Search
    {
        public int School_Id { get; set; }
        public string Qualification_name { get; set; }
    }

    public class GetEntitiesFieldOf_WorkBy_Id
    {
        public int Id { get; set; }
        public int School_Id { get; set; }
    }
    public class GetEntitiesFieldOf_WorkBy_Search
    {
        public int School_Id { get; set; }
        public string FieldOf_Work_name { get; set; }
    }
    public class GetEntitiesTypeById
    {
        public int Id { get; set; }
        public int School_Id { get; set; }
    }
    public class GetEntitiesFees
    {
        public int Id { get; set; }
    }
    public class GetEntitiesStudentPayment
    {
        public int StudentPaymentId { get; set; }

    }
    public class GetGradeEntitiesById
    {
        public int GradeId { get; set; }
    }
    public class GetStatusEntities
    {
        public int StatusId { get; set; }

    }
    public class GetEntitiesStudentPaymentByStudentId
    {
        public int StudentId { get; set; }
        public int SchoolId { get; set; }
    }

}

