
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
    public class SchoolTypeController : Controller
    {

        private readonly SchoolContext _context;
        public readonly IformatInput _iformat;
        public SchoolTypeController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;
        }
        // GET: api/values
        [HttpGet]
        public async Task<ActionResult<List<school_type>>> Get()
        {
            return await _context.school_type.ToListAsync();
        }

        // GET api/values/5
        [HttpGet("{id}")]
        public async Task<ActionResult<List<school_type>>> GetById(GetEntitiesTypeById getEntitiesType)
        {
            if (string.IsNullOrEmpty(getEntitiesType.Id.ToString())
                || string.IsNullOrEmpty(getEntitiesType.School_Id.ToString()))
            {
                return BadRequest("You didn't fill all the fields");
            }
            if (_iformat.InvalidFormat1(getEntitiesType.Id) == false)
            {
                return BadRequest("Your input for Id is in the worng format");
            }
            if (_iformat.InvalidFormat1(getEntitiesType.School_Id) == false)
            {
                return BadRequest("Your input for School Id is in the worng format");
            }
            var search = await _context.school_type.FirstOrDefaultAsync(t=>t.id==getEntitiesType.Id
            );
            if (search == null)
            {
                return BadRequest("Your request does not exst");
            }
            return Ok(search);
        }
        [HttpGet("GetSchoolTypeBySchoolId")]
        public async Task<ActionResult<List<school_type>>> GetBySchoolId(GetEntitiesSchoolById getFeesBySchoolId)
        {
            if (string.IsNullOrEmpty(getFeesBySchoolId.School_id.ToString()))
            {
                return BadRequest("Your School Id is empty");
            }
            if (_iformat.InvalidFormat1(getFeesBySchoolId.School_id) == false)
            {
                return BadRequest("Your input for Scchool Id is worng");
            }
            var search = await _context.school_type.Where(c => c.school_id == getFeesBySchoolId.School_id).ToListAsync();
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
        public async Task<ActionResult> PostType(PostEntitiesType postEntitiesType)
        {
            if (string.IsNullOrEmpty(postEntitiesType.Type_Name))
           // || string.IsNullOrEmpty(postEntitiesType.School_Id.ToString()))
            {
                return BadRequest("You didn't fill all the fields ");
            }
            if (_iformat.InvalidFormat(postEntitiesType.Type_Name) == true)
            {
                return BadRequest("Your Type Name input is in the worng format");
            }
            //if (_iformat.InvalidFormat1(postEntitiesType.School_Id) == false)
            //{
            //    return BadRequest("Your FieldOf_Work.Id input is in the worng format");
            //}
            //CheckIf School Exist
            var CheckIdSchool_Exist = await _context.schools.FirstOrDefaultAsync(s => s.id == postEntitiesType.School_Id);
            if (CheckIdSchool_Exist == null)
            {
                return BadRequest("Your School Id input does not exist");
            }
            var PreventDuplicate = await _context.school_type.FirstOrDefaultAsync(f => f.type_name == postEntitiesType.Type_Name.ToUpper()
           && f.school_id == postEntitiesType.School_Id);
            if (PreventDuplicate != null)
            {
                return BadRequest("The Position with the same of the Position name and school Id already exist");
            }

            var indexing = await _context.school_type.OrderByDescending(s => s.id).FirstOrDefaultAsync();
            int newId = indexing == null ? 1 : indexing.id + 1;
            var newSchoolType = new school_type
            {
                 type_name = postEntitiesType.Type_Name.ToUpper(),
                id = newId,
                school_id = postEntitiesType.School_Id,
                  school_name = CheckIdSchool_Exist.name
            };
            await _context.school_type.AddAsync(newSchoolType);
            await _context.SaveChangesAsync();
            return Ok("School Type is created successfully");
        }

        //// PUT api/values/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody]string value)
        //{
        //}

        // DELETE api/values/5
        [HttpDelete]
        public async Task<ActionResult> Delete(DeleteEntitiesType deleteEntitiesType)
        {

            if (string.IsNullOrEmpty(deleteEntitiesType.School_Id.ToString())
                || string.IsNullOrEmpty(deleteEntitiesType.SchoolType_id.ToString()))
            {
                return BadRequest("You didn't fill all the fields");
            }
            if (_iformat.InvalidFormat1(deleteEntitiesType.SchoolType_id) == false)
            {
                return BadRequest("Your input for Id is in the worng format");
            }
            if (_iformat.InvalidFormat1(deleteEntitiesType.School_Id) == false)
            {
                return BadRequest("Your input for School Id is in the worng format");
            }
            var search = await _context.school_type.FirstOrDefaultAsync(t =>
            t.id == deleteEntitiesType.SchoolType_id 
            );
            if (search == null)
            {
                return BadRequest("Your request does not exist");
            }
            else
            {
                _context.school_type.Remove(search);
            await _context.SaveChangesAsync();
            return Ok("School Type is deleted Successfully");
            }
        }
        //[HttpDelete("Testing")]
        //public async Task<ActionResult> Get(Testing testing)
        //{

        //    if (string.IsNullOrEmpty(testing.Test_Id.ToString())
        //        || string.IsNullOrEmpty(testing.Test_SchoolId.ToString()))
        //    {
        //        return BadRequest("You didn't fill all the fields");
        //    }
        //    if (_iformat.InvalidFormat1(testing.Test_Id) == false)
        //    {
        //        return BadRequest("Your input for Id is in the worng format");
        //    }
        //    if (_iformat.InvalidFormat1(testing.Test_SchoolId) == false)
        //    {
        //        return BadRequest("Your input for School Id is in the worng format");
        //    }
        //    var search = await _context.school_type.FirstOrDefaultAsync(t =>
        //    t.id == testing.Test_Id &&
        //    t.school_id == testing.Test_SchoolId);
        //    if (search == null)
        //    {
        //        return BadRequest("Your request does not exist");
        //    }
        //    else
        //    {
        //        _context.school_type.Remove(search);
        //        await _context.SaveChangesAsync();
        //        return Ok("School Type is deleted Successfully");
        //    }

        //}
    }
}

