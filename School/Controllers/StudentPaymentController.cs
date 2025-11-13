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
        public async Task<ActionResult<List<studentpayment>>> GetAll()
        {
            var search = await _context.studentpayment.Where(s => s.status_id == (int)Status_Enum.Active).ToListAsync();

            return search;
        }

        // GET api/values/5
        [HttpGet("ByIid")]
        public async Task<ActionResult<List<studentpayment>>> GetById(GetEntitiesStudentPayment getEntitiesStudentPayment)
        {
            if (string.IsNullOrEmpty(getEntitiesStudentPayment.StudentPaymentId.ToString()))
            {
                return BadRequest("Your querry is empty");
            }
            if (_iformat.InvalidFormat1(getEntitiesStudentPayment.StudentPaymentId) == false)
            {
                return BadRequest("Your input Student_Payment_Id is not valid");
            }
            var search = await _context.studentpayment.Where(s=>s.studentpayment_id==getEntitiesStudentPayment.StudentPaymentId
            && s.status_id == (int)Status_Enum.Active).ToListAsync();
            if (search == null)
            {
                return BadRequest("Your querry dosen't exist in the database");
            }
            else
            {
                return Ok(search);
            }
        }

        // POST api/values
        [ApiExplorerSettings(IgnoreApi =true)]
        [HttpPost]
        public void Post([FromBody]string value)
        {
        }

        // PUT api/values/5
        [HttpPut("ById")]
        public async Task<ActionResult> PutStudentPayment(PutEntitiesStudentPayment putEntitiesStudentPayment)
        {
            if (string.IsNullOrEmpty(putEntitiesStudentPayment.Amount_paid.ToString())
                || string.IsNullOrEmpty(putEntitiesStudentPayment.StudentId.ToString())
                || string.IsNullOrEmpty(putEntitiesStudentPayment.StudentPaymentId.ToString()))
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
            if (_iformat.InvalidFormat1(putEntitiesStudentPayment.StudentPaymentId) == false)
            {
                return BadRequest("Your input StudentPaymentId is not valid");

            }
            var CheckIfValidity_Exist = await _context.studentpayment.AnyAsync(s => s.studentpayment_id == putEntitiesStudentPayment.StudentId
            && s.studentpayment_id == putEntitiesStudentPayment.StudentPaymentId);
            if (!CheckIfValidity_Exist)
            {
                return BadRequest("Student_Id or Student_Payment_Id does not exist");
            }
            var search = await _context.studentpayment.FindAsync(putEntitiesStudentPayment.StudentPaymentId);
            search.amount_paid = string.IsNullOrEmpty(putEntitiesStudentPayment.Amount_paid.ToString()) ? search.amount_paid : putEntitiesStudentPayment.Amount_paid;
            search.balance = string.IsNullOrEmpty(putEntitiesStudentPayment.Amount_paid.ToString()) ? search.balance : search.balance - putEntitiesStudentPayment.Amount_paid;
            search.recorded_at = DateTime.Today;
            search.status_id = (int)Status_Enum.Active;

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

