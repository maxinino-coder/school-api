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
using System.Threading.Channels;
using Microsoft.IdentityModel.Tokens;
using System.Collections;
using School.Enum;
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace School.Controllers
{
    [Route("api/[controller]")]
    public class FeesController : Controller
    {
        private readonly SchoolContext _context;
        public readonly IformatInput _iformat;
        public FeesController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;
        }
        // GET: api/values
        [HttpGet]
        public async Task<ActionResult<List<fees>>> GetALlFees()
        {
            return await _context.fees.ToListAsync();
        }

        // GET api/values/5
        [ApiExplorerSettings(IgnoreApi =true)]
        [HttpGet("ById")]
        public async Task<ActionResult<List<fees>>> GetById(GetEntitiesFees getEntitiesFees)
        {
            if (string.IsNullOrEmpty(getEntitiesFees.Id.ToString()))
            {
                return BadRequest("Your querry is empty");
            }
            if (_iformat.InvalidFormat1(getEntitiesFees.Id)==false)
            {
                return BadRequest("Your input Format is not valid");
            }
            var search = await _context.fees.FindAsync(getEntitiesFees.Id);
            if (search == null)
            {
                return BadRequest("Your querry dosen't exist in the database");
            }
            else
            {
                return Ok(search);
            }
        }
        [HttpGet("GetFeesBySchoolId")]
        public async Task<ActionResult<List<fees>>> GetBySchoolId(GetEntitiesSchoolById  getFeesBySchoolId)
        {
            if (string.IsNullOrEmpty(getFeesBySchoolId.School_id.ToString()))
            {
                return BadRequest("Your School Id is empty");
            }
            if (_iformat.InvalidFormat1(getFeesBySchoolId.School_id) == false)
            {
                return BadRequest("Your input for Scchool Id is worng");
            }
            var search = await _context.fees.Where(c => c.school_id == getFeesBySchoolId.School_id).ToListAsync();   
            if (search==null)
            {
                return BadRequest("There is no Class");
            }
            else
            {
                return Ok(search);
            }
        }

        // POST api/values
        [HttpPost("FeesCreatedBySchool")]
        public async Task<ActionResult> PostFees(PostEntitiesFess postEntitiesFess)
        {
            if(string.IsNullOrEmpty(postEntitiesFess.Amount.ToString())
                || string.IsNullOrEmpty(postEntitiesFess.ClassId.ToString())
                || string.IsNullOrEmpty(postEntitiesFess.SchoolId.ToString()))
            {
                return BadRequest("Fill all the provided fields");
            }
            if (_iformat.InvalidFormat1(postEntitiesFess.Amount)==false)
            {
                return BadRequest("Your input for Amount is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(postEntitiesFess.ClassId) == false)
            {
                return BadRequest("Your input for Grade is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(postEntitiesFess.SchoolId)==false)
            {
                return BadRequest("Your input for School Id is in the Worng Format");
            }

            //Check If Grade Exist..
            var CheckIfClassIdSchoolId_Exist = await _context.classes.FirstOrDefaultAsync(c => c.id == postEntitiesFess.ClassId && c.school_id == postEntitiesFess.SchoolId);

            if (CheckIfClassIdSchoolId_Exist ==null)
            {
                return BadRequest("Your Class Id does not exist");
            }
            var PreventDuplicate = await _context.fees.AnyAsync(f => f.acadamic_year == postEntitiesFess.AcadamicYear && f.class_id == postEntitiesFess.ClassId
            && f.school_id == postEntitiesFess.SchoolId);
            if (!PreventDuplicate)
            {
                var indexing = await _context.fees.OrderByDescending(f => f.fees_id).FirstOrDefaultAsync();
                int newId = indexing == null ? 1 : indexing.fees_id + 1;
                var newFees = new fees
                {
                    amount = postEntitiesFess.Amount,
                    fees_id = newId,
                    class_id = postEntitiesFess.ClassId,
                    //grade_id = postEntitiesFess.GradeId,
                    school_id = postEntitiesFess.SchoolId,
                     acadamic_year = postEntitiesFess.AcadamicYear,
                      class_name = CheckIfClassIdSchoolId_Exist.name,
                        school_name = CheckIfClassIdSchoolId_Exist.school_name,
                         status_id = (int)Status_Enum.Active
                };
                await _context.fees.AddAsync(newFees);
                await _context.SaveChangesAsync();
                return Ok("Fees is created successfully");

            }
            else
            {
                return BadRequest("You have already created a fee for the class with the same acadacamic year, if you want to update it you have to retire it first");
            }

        }

        // PUT api/values/5
        [HttpPut("UpdateFeeAmountById")]
        public async Task<ActionResult> PutFees(PutEntitiesFess putEntitiesFess)
        {
            if (string.IsNullOrEmpty(putEntitiesFess.Amount.ToString())
               || string.IsNullOrEmpty(putEntitiesFess.FeesId.ToString())
               || string.IsNullOrEmpty(putEntitiesFess.SchoolId.ToString()))
            {
                return BadRequest("Fill all the provided fields");
            }
            if (_iformat.InvalidFormat1(putEntitiesFess.Amount) == false)
            {
                return BadRequest("Your input for Amount is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(putEntitiesFess.SchoolId) == false)
            {
                return BadRequest("Your input for School Id is in the Worng Format");
            }
            var CheckIfFeeIdExist = await _context.fees.AnyAsync(s => s.fees_id==putEntitiesFess.FeesId);
            if (!CheckIfFeeIdExist)
            {
                return BadRequest("Your Fees Id input does not exist");
            }
            var search = await _context.fees.FindAsync(putEntitiesFess.FeesId);
            search.amount = string.IsNullOrEmpty(putEntitiesFess.Amount.ToString()) ? search.amount : putEntitiesFess.Amount;
             _context.Entry(search).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok("Fee is Updated Successfully");
        }
        [HttpPut("RetireFeeOfClassForAcadamicYear")]
        public async Task<ActionResult> PutRetireFee(PutRetireFee putRetireFee)
        {
            if( string.IsNullOrEmpty(putRetireFee.FeesId.ToString())
                || string.IsNullOrEmpty(putRetireFee.SchoolId.ToString())
                || string.IsNullOrEmpty(putRetireFee.StatusId.ToString()))
            {
                return BadRequest("Fill all the empty fields");
            }
            if (_iformat.InvalidFormat1(putRetireFee.FeesId) == false)
            {
                return BadRequest("Your input for Fees Id is worng");
            }
            if (_iformat.InvalidFormat1(putRetireFee.SchoolId) == false)
            {
                return BadRequest("Your input for School Id is worng");
            }
            if (_iformat.InvalidFormat1(putRetireFee.StatusId) == false)
            {
                return BadRequest("Your input for Status Id is worng");
            }
            var CheckIfFeeExit = await _context.fees.FirstOrDefaultAsync(f => f.fees_id==putRetireFee.FeesId && f.school_id == putRetireFee.SchoolId
            && f.status_id == (int)Status_Enum.Active);
            if (CheckIfFeeExit == null)
            {
                return BadRequest("Your Fee does not exist");
            }
            CheckIfFeeExit.status_id = putRetireFee.StatusId;
            _context.Entry(CheckIfFeeExit).State = EntityState.Modified; 
            await _context.SaveChangesAsync();
            return Ok("Fee is Retired Successfully");
        }

        // DELETE api/values/5
        [HttpDelete("ById")]
        public async Task<ActionResult> DeleteFee(DeleteEntitiesFees deleteEntitiesFees)
        {
            if (string.IsNullOrEmpty(deleteEntitiesFees.Id.ToString()))
            {
                return BadRequest("Your querry is empty");
            }
            if (_iformat.InvalidFormat1(deleteEntitiesFees.Id) == false)
            {
                return BadRequest("Your input Format is not valid");
            }
            var search = await _context.fees.FindAsync(deleteEntitiesFees.Id);
            if (search == null)
            {
                return BadRequest("Your Fee Id does not exist");
            }
                _context.fees.Remove(search);
            await _context.SaveChangesAsync();
            return Ok("Fee is Deleted Successfully");
        }
    }
}

