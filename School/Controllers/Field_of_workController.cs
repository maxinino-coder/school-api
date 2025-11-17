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

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace School.Controllers
{
    [Route("api/[controller]")]
    public class Field_of_workController : Controller
    { 
        private readonly SchoolContext _context;
        public readonly IformatInput _iformat;
        public Field_of_workController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;
        }
        // GET: api/values
        [HttpGet("GetAll")]
        public async Task<ActionResult<List<fieldof_work>>> GetFielsOf_work()
        {
            return  await _context.fieldof_work.ToListAsync();
        } 

        // GET api/values/5
        [HttpGet("{id}")]
        public async Task<ActionResult<List<fieldof_work>>> GetById(GetEntitiesFieldOf_WorkBy_Id getEntitiesFieldOf_WorkBy_Id)
        {
            if (string.IsNullOrEmpty(getEntitiesFieldOf_WorkBy_Id.Id.ToString())
                || string.IsNullOrEmpty(getEntitiesFieldOf_WorkBy_Id.School_Id.ToString()))
            {
                return BadRequest("You didn't  fill all the fields");
            }
            if (_iformat.InvalidFormat1(getEntitiesFieldOf_WorkBy_Id.Id)==false)
            {
                return BadRequest("Your input is in the worng format");
            }
            if (_iformat.InvalidFormat1(getEntitiesFieldOf_WorkBy_Id.School_Id) == false)
            {
                return BadRequest("Your input for School Id is in the worng format");
            }
            var search = await _context.fieldof_work.FirstOrDefaultAsync(f=>f.id==getEntitiesFieldOf_WorkBy_Id.Id && f.school_id==getEntitiesFieldOf_WorkBy_Id.School_Id);
            if (search ==null)
            {
                return BadRequest("Your request does not exst");
            }
            return Ok(search);
        }

        [HttpGet("GetBySearch")]
        public async Task<ActionResult<List<fieldof_work>>> GetBySearch(GetEntitiesFieldOf_WorkBy_Search getEntitiesFieldOf_WorkBy_Search)
        {
            if (string.IsNullOrEmpty(getEntitiesFieldOf_WorkBy_Search.FieldOf_Work_name)
                || string.IsNullOrEmpty(getEntitiesFieldOf_WorkBy_Search.School_Id.ToString()))
            {
                return BadRequest("You didn't fill all the fields");
            }
            if (_iformat.InvalidFormat(getEntitiesFieldOf_WorkBy_Search.FieldOf_Work_name) == true)
            {
                return BadRequest("Your input is in the worng format");
            }
            if (_iformat.InvalidFormat1(getEntitiesFieldOf_WorkBy_Search.School_Id) == false)
            {
                return BadRequest("Your input  for School Idis in the worng format");
            }
            //var search1 = await _context.fieldof_work.Where(s => s.fieldof_work_name.Contains(getEntitiesFieldOf_WorkBy_Search.FieldOf_Work_name)).ToListAsync();
            var search = await _context.fieldof_work.FirstOrDefaultAsync(f => f.school_id == getEntitiesFieldOf_WorkBy_Search.School_Id
            && f.fieldof_work_name==getEntitiesFieldOf_WorkBy_Search.FieldOf_Work_name.ToUpper());
          
            if(search == null)
            {
                return BadRequest("Your request does not exist");
            }
            return Ok(search);
        }
        [HttpGet("GetField_of_workBySchoolId")]
        public async Task<ActionResult<List<fieldof_work>>> GetBySchoolId(GetEntitiesSchoolById getFeesBySchoolId)
        {
            if (string.IsNullOrEmpty(getFeesBySchoolId.School_id.ToString()))
            {
                return BadRequest("Your School Id is empty");
            }
            if (_iformat.InvalidFormat1(getFeesBySchoolId.School_id) == false)
            {
                return BadRequest("Your input for Scchool Id is worng");
            }
            var search = await _context.fieldof_work.Where(c => c.school_id == getFeesBySchoolId.School_id).ToListAsync();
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
        public async Task<ActionResult> PostFieldOf_Work(PostEntitiesFieldOf_Work postEntitiesFieldOf_Work)
        {
            if (string.IsNullOrEmpty(postEntitiesFieldOf_Work.FieldOf_Work_name)
                || string.IsNullOrEmpty(postEntitiesFieldOf_Work.School_Id.ToString()))
            {
                return BadRequest("You didn't fill all the fields ");
            }
            if (_iformat.InvalidFormat(postEntitiesFieldOf_Work.FieldOf_Work_name) == true)
            {
                return BadRequest("Your FieldOf_Work_name input is in the worng format");
            }
            if (_iformat.InvalidFormat1(postEntitiesFieldOf_Work.School_Id) == false)
            {
                return BadRequest("Your School Id input is in the worng format");
            }
            var PreventDuplicate = await _context.fieldof_work.FirstOrDefaultAsync(f => f.fieldof_work_name == postEntitiesFieldOf_Work.FieldOf_Work_name.ToUpper()
            && f.school_id == postEntitiesFieldOf_Work.School_Id);
            if (PreventDuplicate != null)
            {
                return BadRequest("The Field Of Work with the same name and School Id already exist");
            }
            {
                var indexing = await _context.fieldof_work.OrderByDescending(s => s.id).FirstOrDefaultAsync();
                int newId = indexing == null ? 1 : indexing.id + 1;
                var newFieldOf_Work = new fieldof_work
                {
                    fieldof_work_name = postEntitiesFieldOf_Work.FieldOf_Work_name.ToUpper(),
                    id = newId,
                    school_id = postEntitiesFieldOf_Work.School_Id
                };
                await _context.fieldof_work.AddAsync(newFieldOf_Work);
                await _context.SaveChangesAsync();
                return Ok("Field Of Work is created successfully");
            }
        }

            //// PUT api/values/5
            //[HttpPut("{id}")]
            //public void Put(int id, [FromBody]string value)
            //{
            //}

            // DELETE api/values/5
            [HttpDelete("DeleteById")]
            public async Task<ActionResult> DeleteFeildOf_Work(DeleteEntitiesFieldOf_WorkBy_Id deleteEntitiesFieldOf_WorkBy_Id)
            {
                if (string.IsNullOrEmpty(deleteEntitiesFieldOf_WorkBy_Id.Id.ToString())
                    || string.IsNullOrEmpty(deleteEntitiesFieldOf_WorkBy_Id.School_Id.ToString()))
                {
                    return BadRequest("Your request is empty");
                }
                if (_iformat.InvalidFormat1(deleteEntitiesFieldOf_WorkBy_Id.Id) == false)
                {
                    return BadRequest("Your input for Id is in the worng format");
                }
                if (_iformat.InvalidFormat1(deleteEntitiesFieldOf_WorkBy_Id.School_Id) == false)
                {
                    return BadRequest("Your input for School Id is in the worng format");
                }
                var search = await _context.fieldof_work.FirstOrDefaultAsync(f => f.id == deleteEntitiesFieldOf_WorkBy_Id.Id && f.school_id == deleteEntitiesFieldOf_WorkBy_Id.School_Id);
                if (search == null)
                {
                    return BadRequest("Your request does not exist");
                }

                _context.fieldof_work.Remove(search);
                await _context.SaveChangesAsync();
                return Ok("Field Of Work deleted Successfully");

            }  
    }
}

