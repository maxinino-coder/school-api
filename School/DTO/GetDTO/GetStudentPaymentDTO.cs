using System;
namespace School.DTO.GetDTO
{
	public class GetStudentPaymentDTO
	{
        public int StudentpaymentId { get; set; }
        public string Balance { get; set; }
        public decimal? AmountPaid { get; set; }
        public DateTime Recorded_at { get; set; }
        public int StudentId { get; set; }
        public int ClassId { get; set; }
        public string StudentName { get; set; }
        public int SchoolId { get; set; }
        public string SchoolName { get; set; }
        public string AcadamicYear { get; set; }
        public string ClassName { get; set; }
    }
}

