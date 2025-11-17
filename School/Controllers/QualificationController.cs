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
// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace School.Controllers
{
    [Route("api/[controller]")]
    public class QualificationController : Controller
    {

        private readonly SchoolContext _context;
        public readonly IformatInput _iformat;
        public QualificationController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;
        }
        // GET: api/values
        [HttpGet]
        public async Task<ActionResult<List<qualification>>> GetQualification()
        {
            return await _context.qualification.ToListAsync();
        }

        // GET api/values/5
        [HttpGet("{id}")]
        public async Task<ActionResult<List<qualification>>> GetQualificationBy_Id(GetEntitiesQualificationBy_Id getEntitiesQualificationBy_Id)
        {
            if (string.IsNullOrEmpty(getEntitiesQualificationBy_Id.Id.ToString())
                || string.IsNullOrEmpty(getEntitiesQualificationBy_Id.School_Id.ToString()))
            {
                return BadRequest("You didn't fill all the feilds");
            }
            if (_iformat.InvalidFormat1(getEntitiesQualificationBy_Id.Id) == false)
            {
                return BadRequest("Your input is in the worng format");
            }
            if (_iformat.InvalidFormat1(getEntitiesQualificationBy_Id.School_Id) == false)
            {
                return BadRequest("Your input is in the worng format");
            }
            var search = await _context.qualification.FirstOrDefaultAsync(q=>q.id==getEntitiesQualificationBy_Id.Id
            && q.school_id==getEntitiesQualificationBy_Id.School_Id);
            if (search == null)
            {
                return BadRequest("Your request does not exist");
            }
            else
            {
                return Ok(search);
            }
        }

        [HttpGet("GetBySearch")]
        public async Task<ActionResult<List<qualification>>> GetQualification_Search(GetEntitiesQualificationBy_Search getEntitiesQualificationBy_Search)
        {
            if (string.IsNullOrEmpty(getEntitiesQualificationBy_Search.Qualification_name)
                || string.IsNullOrEmpty(getEntitiesQualificationBy_Search.School_Id.ToString()))
            {
                return BadRequest("You didn't fill the fields");
            }
            if (_iformat.InvalidFormat(getEntitiesQualificationBy_Search.Qualification_name) == true)
            {
                return BadRequest("Your input for Qualification name is in the worng format");
            }
            if (_iformat.InvalidFormat1(getEntitiesQualificationBy_Search.School_Id) == false)
            {
                return BadRequest("Your input for School Id is in the worng format");
            }
            var search = await _context.qualification.FirstOrDefaultAsync(ing => ing.qualification_name==getEntitiesQualificationBy_Search.Qualification_name
            && ing.school_id == getEntitiesQualificationBy_Search.School_Id);
            if(search == null)
            {
                return BadRequest("Your request does not exist");
            }
            else
            {
                return Ok(search);
            }
        }
        [HttpGet("GetQualificationBySchoolId")]
        public async Task<ActionResult<List<qualification>>> GetBySchoolId(GetEntitiesSchoolById getFeesBySchoolId)
        {
            if (string.IsNullOrEmpty(getFeesBySchoolId.School_id.ToString()))
            {
                return BadRequest("Your School Id is empty");
            }
            if (_iformat.InvalidFormat1(getFeesBySchoolId.School_id) == false)
            {
                return BadRequest("Your input for Scchool Id is worng");
            }
            var search = await _context.qualification.Where(c => c.school_id == getFeesBySchoolId.School_id).ToListAsync();
            if (search == null)
            {
                return BadRequest("There is no Class");
            }
            else
            {
                return Ok(search);
            }
        }
        // POST api/values
        [HttpPost]
        public async Task<ActionResult> PostQualification(PostEntitiesQualification postEntitiesQualification)
        {
            if(string.IsNullOrEmpty(postEntitiesQualification.Qualification_name)
                || string.IsNullOrEmpty(postEntitiesQualification.School_Id.ToString()))
            {
                return BadRequest("You didn't fill all the fields");
            }
            //if (_iformat.InvalidFormat1(postEntitiesQualification.Id) == false)
            //{
            //    return BadRequest("Your input for Id is worng");
            //}
            if (_iformat.InvalidFormat(postEntitiesQualification.Qualification_name) == true)
            {
                return BadRequest("Your input for Qualification_name is worng");
            }
            if (_iformat.InvalidFormat1(postEntitiesQualification.School_Id) == false)
            {
                return BadRequest("Your input for School Id is worng");
            }

            var PreventDuplicate = await _context.qualification.FirstOrDefaultAsync(f => f.qualification_name == postEntitiesQualification.Qualification_name.ToUpper()
           && f.school_id == postEntitiesQualification.School_Id);
            if (PreventDuplicate != null)
            {
                return BadRequest("The Qualification with the same of the Qualification name and school Id already exist");
            }

            var indexing = await _context.fieldof_work.OrderByDescending(s => s.id).FirstOrDefaultAsync();
            int newId = indexing == null ? 1 : indexing.id + 1;
            var newQualification = new qualification
            {
                 id = newId,
                  qualification_name = postEntitiesQualification.Qualification_name.ToUpper(),
                   school_id  = postEntitiesQualification.School_Id
            };
            await _context.qualification.AddAsync(newQualification);
            await _context.SaveChangesAsync();
            return Ok("Qualification is created successfully");
        }

        //// PUT api/values/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody]string value)
        //{
        //}

        // DELETE api/values/5
        [HttpDelete("DeleteById")]
        public async Task<ActionResult> DeleteQualification(DeleteEntitiesQualificationBy_Id deleteEntitiesQualificationBy_Id)
        {
            if (string.IsNullOrEmpty(deleteEntitiesQualificationBy_Id.Id.ToString())
                || string.IsNullOrEmpty(deleteEntitiesQualificationBy_Id.School_Id.ToString()))
            {
                return BadRequest("You didn't fill all the fields");
            }
            if (_iformat.InvalidFormat1(deleteEntitiesQualificationBy_Id.Id) == false)
            {
                return BadRequest("Your input for Id is in the worng format");
            }
            if (_iformat.InvalidFormat1(deleteEntitiesQualificationBy_Id.School_Id) == false)
            {
                return BadRequest("Your input for School Id is in the worng format");
            }
            var search = await _context.qualification.FirstOrDefaultAsync(q=>q.id==deleteEntitiesQualificationBy_Id.Id
            && q.school_id==deleteEntitiesQualificationBy_Id.School_Id);
            if(search == null)
            {
                return BadRequest("Your request does not exist");
            }
            else
            {
                _context.qualification.Remove(search);
                await _context.SaveChangesAsync();
                return Ok("Qualification deleted successfully");
            }
        }
    }
}

