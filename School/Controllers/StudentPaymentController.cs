using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using School.ErrorHandelers;
using School.Fields;
using School.Models;
using School.DTO;
using Microsoft.EntityFrameworkCore;
using School.Enum;
using School.DTO.GetDTO;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace School.Controllers
{
    [Route("api/[controller]")]
    public class StudentPaymentController : Controller
    {
        private readonly SchoolContext _context;
        public IformatInput _iformat;
        public StudentPaymentController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;
        }

        // GET: api/values
        [HttpGet("All")]
        public async Task<ActionResult<List<GetStudentPaymentDTO>>> GetAll()
        {
            var search = await _context.studentpayment.Where(s => s.status_id == (int)Status_Enum.Active).ToListAsync();

            return Ok(search.Select(s => new GetStudentPaymentDTO
            {
                AcadamicYear= s.acadamic_year,
                SchoolId = s.school_id,
                ClassId = s.class_id,
                Recorded_at = s.recorded_at,
                SchoolName = s.school_name,
                StudentId = s.student_id,
                StudentpaymentId = s.studentpayment_id, 
                ClassName = s.class_name,
                StudentName = s.student_name,
                AmountPaid =s.amount_paid,
                Balance = s.balance<0?  $"You are owed GH₵{Math.Abs(s.balance)}.00" : $"You are owe GH₵{Math.Abs(s.balance)}.00",
            }));
        }

        // GET api/values/5
        [HttpGet("ByIid")]
        public async Task<ActionResult<List<GetStudentPaymentDTO>>> GetById(GetEntitiesStudentPayment getEntitiesStudentPayment)
        {
            if (string.IsNullOrEmpty(getEntitiesStudentPayment.StudentPaymentId.ToString()))
            {
                return BadRequest("Your querry is empty");
            }
            if (_iformat.InvalidFormat1(getEntitiesStudentPayment.StudentPaymentId) == false)
            {
                return BadRequest("Your input Student_Payment_Id is not valid");
            }
            var search = await _context.studentpayment.Where(s => s.studentpayment_id == getEntitiesStudentPayment.StudentPaymentId
            && s.status_id == (int)Status_Enum.Active).ToListAsync();
            if (search == null)
            {
                return BadRequest("Your querry dosen't exist in the database");
            }
            else
            {
                return Ok(search.Select(s => new GetStudentPaymentDTO
                {
                    AcadamicYear = s.acadamic_year,
                    SchoolId = s.school_id,
                    ClassId = s.class_id,
                    Recorded_at = s.recorded_at,
                    SchoolName = s.school_name,
                    StudentId = s.student_id,
                    StudentpaymentId = s.studentpayment_id,
                    ClassName = s.class_name,
                    StudentName = s.student_name,
                    AmountPaid = s.amount_paid,
                    Balance = s.balance < 0 ? $"You are owed GH₵{Math.Abs(s.balance)}.00" : $"You are owe GH₵{Math.Abs(s.balance)}.00",
                }));
            }
        }
        [HttpGet("GetStudentPaymentBySchoolId")]
        public async Task<ActionResult<List<GetStudentPaymentDTO>>> GetBySchoolId(GetEntitiesSchoolById getFeesBySchoolId)
        {
            if (string.IsNullOrEmpty(getFeesBySchoolId.School_id.ToString()))
            {
                return BadRequest("Your School Id is empty");
            }
            if (_iformat.InvalidFormat1(getFeesBySchoolId.School_id) == false)
            {
                return BadRequest("Your input for Scchool Id is worng");
            }
            var search = await _context.studentpayment.Where(c => c.school_id == getFeesBySchoolId.School_id).ToListAsync();
            if (search == null)
            {
                return BadRequest("There is no Class");
            }
            else
            {
                return Ok(search.Select(s => new GetStudentPaymentDTO
                {
                    AcadamicYear = s.acadamic_year,
                    SchoolId = s.school_id,
                    ClassId = s.class_id,
                    Recorded_at = s.recorded_at,
                    SchoolName = s.school_name,
                    StudentId = s.student_id,
                    StudentpaymentId = s.studentpayment_id,
                    ClassName = s.class_name,
                    StudentName = s.student_name,
                    AmountPaid = s.amount_paid,
                    Balance = s.balance < 0 ? $"You are owed GH₵{Math.Abs(s.balance)}.00" : $"You are owe GH₵{Math.Abs(s.balance)}.00",
                }));
            }
        }
        [HttpGet("GetPaymentByStudentSpcificSchool")]
        public async Task<ActionResult<List<GetStudentPaymentDTO>>> GetStudentPaymentById(GetEntitiesStudentPaymentByStudentId getEntitiesStudentPaymentByStudent)
        {
            if(string.IsNullOrEmpty(getEntitiesStudentPaymentByStudent.StudentId.ToString())
                || string.IsNullOrEmpty(getEntitiesStudentPaymentByStudent.SchoolId.ToString()))
            {
                return BadRequest("Fill all the empty fields");
            }
            if (_iformat.InvalidFormat1(getEntitiesStudentPaymentByStudent.SchoolId) == false)
            {
                return BadRequest("Yout input for School Id is in the worng Format");
            }
            if (_iformat.InvalidFormat1(getEntitiesStudentPaymentByStudent.StudentId) == false)
            {
                return BadRequest("Yout input for School Id is in the worng Format");
            }
            var search = await _context.studentpayment.Where(s => s.student_id == getEntitiesStudentPaymentByStudent.StudentId
            && s.school_id == getEntitiesStudentPaymentByStudent.SchoolId).ToListAsync();
            if(search == null)
            {
                return BadRequest("Your request for student payment does not exist");
            }
            return Ok(search.Select(s => new GetStudentPaymentDTO
            {
                AcadamicYear = s.acadamic_year,
                SchoolId = s.school_id,
                ClassId = s.class_id,
                Recorded_at = s.recorded_at,
                SchoolName = s.school_name,
                StudentId = s.student_id,
                StudentpaymentId = s.studentpayment_id,
                ClassName = s.class_name,
                StudentName = s.student_name,
                AmountPaid = s.amount_paid,
                Balance = s.balance < 0 ? $"You are owed GH₵{Math.Abs(s.balance)}.00" : $"You are owe GH₵{Math.Abs(s.balance)}.00",
            }));
        }
        // POST api/values

        [HttpPost("CreatePaymentAccount")]
        public async Task<ActionResult> PostCreateAccount(PostEntitiesStudentPayment postEntitiesStudentPayment)
        {
            if (string.IsNullOrEmpty(postEntitiesStudentPayment.AcadamicYear)
                || string.IsNullOrEmpty(postEntitiesStudentPayment.ClassId.ToString())
                || string.IsNullOrEmpty(postEntitiesStudentPayment.SchoolId.ToString()))
            {
                return BadRequest("You have to fill all the fileds");
            }
            if (_iformat.InvalidFormat(postEntitiesStudentPayment.AcadamicYear)==true)
            {
                return BadRequest("Your input Acadamic Year is not valid,Format: YYYY-YYYY");
            }
            if (_iformat.InvalidFormat1(postEntitiesStudentPayment.ClassId) == false)
            {
                return BadRequest("Your input for Class Id is in the worng format");

            }
            if (_iformat.InvalidFormat1(postEntitiesStudentPayment.SchoolId) == false)
            {
                return BadRequest("Your input for School Id is in the worng format");

            }
            if (_iformat.InvalidFormat1(postEntitiesStudentPayment.StudentId) == false)
            {
                return BadRequest("Your input for Student Id is in the worng format");

            }
        

            var CheckIfStudentExistInSchool = await _context.students.FirstOrDefaultAsync(s => s.school_id == postEntitiesStudentPayment.SchoolId
            && s.id == postEntitiesStudentPayment.StudentId);
            if (CheckIfStudentExistInSchool ==null)
            {
                return BadRequest("Your Student Id or School Id does not exist");
            }
            var PreventDuplicate = await _context.studentpayment.AnyAsync(p => p.student_id == postEntitiesStudentPayment.StudentId
            && p.school_id == postEntitiesStudentPayment.SchoolId && p.acadamic_year == postEntitiesStudentPayment.AcadamicYear);
            if (PreventDuplicate)
            {
                return BadRequest("The Account with Acadamic year has already be created");
            }
            var findschool = await _context.schools.FindAsync(postEntitiesStudentPayment.StudentId);
            var indexing_ = await _context.studentpayment.OrderByDescending(s => s.id).FirstOrDefaultAsync();
            int newId_ = (indexing_ != null ? indexing_.studentpayment_id + 1 : 1);
            var fee = await _context.fees.FirstOrDefaultAsync(a => a.class_id == postEntitiesStudentPayment.ClassId);
            if (fee == null)
            {
                return BadRequest("Class Id does not exist");
            }
            var amount_owed = fee.amount;
            var newStudetPayment = new studentpayment
            {
                amount_paid = 0,
                balance = amount_owed,
                studentpayment_id = newId_,
                student_id = postEntitiesStudentPayment.StudentId,
                recorded_at = DateTime.Today,
                class_id = postEntitiesStudentPayment.ClassId,
                status_id = (int)Status_Enum.Active,
                 acadamic_year = postEntitiesStudentPayment.AcadamicYear,
                  school_id = postEntitiesStudentPayment.SchoolId,
                   school_name = findschool.name,
                    class_name = CheckIfStudentExistInSchool.class_name,
                     student_name = CheckIfStudentExistInSchool.name,
            };
            await _context.studentpayment.AddAsync(newStudetPayment);
            await _context.SaveChangesAsync();
            return Ok(new
            {
                message = "Student Payment Account created successfully",
                balanceStatus = $"You owe GH₵:{newStudetPayment.balance}",
                timestamp = DateTime.Now,
                status = "No Payment made"

            });
        }

        // PUT api/values/5
        [HttpPut("UpdatePayment")]
        public async Task<ActionResult> PutStudentPayment(PutEntitiesStudentPayment putEntitiesStudentPayment)
        {
            if (string.IsNullOrEmpty(putEntitiesStudentPayment.Amount_paid.ToString())
                || string.IsNullOrEmpty(putEntitiesStudentPayment.StudentId.ToString())
                || string.IsNullOrEmpty(putEntitiesStudentPayment.SchoolId.ToString())
                || string.IsNullOrEmpty(putEntitiesStudentPayment.AcadamicYear.ToString())
                 || string.IsNullOrEmpty(putEntitiesStudentPayment.ClassId.ToString()))
            {
                return BadRequest("Fill all the empty fields");
            }
            if (_iformat.InvalidFormat1(putEntitiesStudentPayment.Amount_paid) == false)
            {
                return BadRequest("Your input Amount_paid is not valid");
            }
            
            if (_iformat.InvalidFormat1(putEntitiesStudentPayment.StudentId) == false)
            {
                return BadRequest("Your input StudentId is not valid");

            }
            if (_iformat.InvalidFormat1(putEntitiesStudentPayment.ClassId) == false)
            {
                return BadRequest("Your input Class Id is not valid");
            }
            if (_iformat.InvalidFormat1(putEntitiesStudentPayment.SchoolId) == false)
            {
                return BadRequest("Your input School Id is not valid");
            }
            if (_iformat.InvalidFormat(putEntitiesStudentPayment.AcadamicYear)==true)
            {
                return BadRequest("Your input Acadamic Year is not valid,Format:YYYY/YYYY or YYYY-YYYY");
            }
            var CheckIfValidity_Exist = await _context.studentpayment.AnyAsync(s => s.student_id == putEntitiesStudentPayment.StudentId
            && s.school_id == putEntitiesStudentPayment.ClassId && s.acadamic_year == putEntitiesStudentPayment.AcadamicYear);
            if (!CheckIfValidity_Exist)
            {
                return BadRequest("Then Comnination of the Student Id, School Id, Class Id & Acadamic year does not exist");
               
            }
            var search = await _context.studentpayment.FirstOrDefaultAsync(s => s.student_id == putEntitiesStudentPayment.StudentId
            && s.school_id == putEntitiesStudentPayment.ClassId && s.acadamic_year == putEntitiesStudentPayment.AcadamicYear);
            search.amount_paid = string.IsNullOrEmpty(putEntitiesStudentPayment.Amount_paid.ToString()) ? search.amount_paid : putEntitiesStudentPayment.Amount_paid;
            search.balance = string.IsNullOrEmpty(putEntitiesStudentPayment.Amount_paid.ToString()) ? search.balance : search.balance - putEntitiesStudentPayment.Amount_paid;
            search.recorded_at = DateTime.Today;
            
            _context.Entry(search).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            //if (search.balance < 0)
            //{
            //    return Ok(new
            //    {
            //        message1 = "Amount Paid{0}",
            //        search.amount_paid,
            //        message2 = "You owed ",
            //        search.balance,
            //        message3 = "Time={0}",DateTime.Now,
            //        message4 = "Payment is Updated Successfully",
            //    });
            //}
            //else
            //{
            //    return Ok(new
            //    {
            //        message1 = "Amount Paid{0}",
            //        search.amount_paid,
            //        message2 = "You owe {0}",
            //        search.balance,
            //        message3 = "Time={0}",
            //        DateTime.Now,
            //        message4 = "Payment is Updated Successfully",
            //    });
            //}
            if (search.balance < 0)
            {
                return Ok(new
                {
                    message = $"Amount Paid GH₵:{search.amount_paid}.00",
                    balanceStatus = $"You are owed GH₵:{Math.Abs(search.balance)}",
                    timestamp = DateTime.Now,
                    status = "Payment updated successfully - Credit balance"
                });
            }
            else
            {   
                return Ok(new
                {
                    message = $"Amount Paid GH₵:{search.amount_paid}.00",
                    balanceStatus = $"You owe GH₵:{search.balance}",
                    timestamp = DateTime.Now,
                    status = "Payment updated successfully"
                });
            }

        }

        // DELETE api/values/5
        [HttpDelete("ById")]
        public async Task<ActionResult> DeleteStudentPayment(DeleteEntitiesStudentPayment deleteEntitiesStudentPayment)
        {
            if (string.IsNullOrWhiteSpace(deleteEntitiesStudentPayment.StudentPaymentId.ToString()))
            {
                return BadRequest("Your didn't enter anything");
            }
            if (_iformat.InvalidFormat1(deleteEntitiesStudentPayment.StudentPaymentId) == false)
            {
                return BadRequest("Your input for Student_Payment_Id is invalid");
            }
            var search = await _context.studentpayment.FirstOrDefaultAsync(s => s.studentpayment_id == deleteEntitiesStudentPayment.StudentPaymentId &&
            s.status_id == (int)Status_Enum.Active);
            if (search ==  null)
            {
                return BadRequest("Your Payment for Student Id does not exist");
            }
             _context.studentpayment.Remove(search);
            await _context.SaveChangesAsync();
            return Ok("Student Payment is Deleted Successfully");

        }
        [HttpPut("RetireAnAccount")]
        public async Task<ActionResult> RetireStudentPayment(DeleteEntitiesStudentPayment deleteEntitiesStudentPayment)
        {
            if (string.IsNullOrWhiteSpace(deleteEntitiesStudentPayment.StudentPaymentId.ToString()))
            {
                return BadRequest("Your didn't enter anything");
            }
            if (_iformat.InvalidFormat1(deleteEntitiesStudentPayment.StudentPaymentId) == false)
            {
                return BadRequest("Your input for Student_Payment_Id is invalid");
            }
            var search = await _context.studentpayment.FirstOrDefaultAsync(s => s.studentpayment_id == deleteEntitiesStudentPayment.StudentPaymentId &&
            s.status_id == (int)Status_Enum.Active);
            if (search == null)
            {
                return BadRequest("Your Payment for Student Id does not exist");
            }
            search.status_id = (int)Status_Enum.InActive;
            _context.Entry(search).State= EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok("Student Payment is Retired Successfully");

        }
    }
}

