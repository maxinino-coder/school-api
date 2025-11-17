using System;
namespace School.DTO
{
    public class DeleteEntitiesSchoolById
    {
        public int School_id { get; set; }

    }
    public class DeleteEntitiesSchoolByName
    {
        public string School_Name { get; set; }
    }
    public class DeleteEntitiesStaffById
    {

        public int Staff_id { get; set; }
    }
    public class DeleteEntitiesStaffByName
    {

        public string Staff_name { get; set; }
    }
    public class DeleteEntitiesStudentById
    {

        public int Student_id { get; set; }
    }
    public class DeleteEntitiesStudentName
    {

        public string Student_name { get; set; }
    }
    public class DeleteEntitiesSubjectById
    {

        public int Subject_id { get; set; }

    }
    public class DeleteEntitiesSubjectName
    {

        public string Subject_name { get; set; }
    }
    public class DeleteEntitesClassById
    {

        public int Class_id { get; set; }
    }
    public class DeleteEntitesClassBySearch
    {

        public string Class_name { get; set; }
    }
    public class DeleteEntitiesGuardianById
    {
        public int Guardian_id { get; set; }

    }
    public class DeleteEntitiesGuardianByName
    {
        public string Guardian_Name { get; set; }
    }
    public class DeleteEntitiesGenderById
    {
        public int Gender_id { get; set; }

    }
    
    public class DeleteEntitiesPositionBy_Id
    {
        public int Id { get; set; }
        public int School_Id { get; set; }

    }


    public class DeleteEntitiesQualificationBy_Id
    {
        public int Id { get; set; }
        public int School_Id { get; set; }

    }


    public class DeleteEntitiesFieldOf_WorkBy_Id
    {
        public int Id { get; set; }
        public int School_Id { get; set; }

    }
    public class DeleteEntitiesType
    {
       
        public int School_Id { get; set; }
        public int SchoolType_id { get; set; }

    }
    public class DeleteEntitiesFees
    {
        public int Id { get; set; }
    }
    public class DeleteEntitiesStudentPayment
    {
        public int StudentPaymentId { get; set; }

    }
    public class DeleteGradeEntities
    {
        public int GradeId { get; set; }
    }
}
   
