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
    public class PositionController : Controller
    {
        private readonly SchoolContext _context;
        public readonly IformatInput _iformat;
        public PositionController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;
        }
        // GET: api/values
        [HttpGet]
        public async Task<ActionResult<List<position>>> GetAllPosition()
        {
            return await _context.position.ToListAsync();
        }

        // GET api/values/5
        [HttpGet("{id}")]
        public async Task<ActionResult> GetById(GetEntitiesPositionBy_Id getEntitiesPositionBy_Id)
        {
            if (string.IsNullOrEmpty(getEntitiesPositionBy_Id.Id.ToString())
                || string.IsNullOrEmpty(getEntitiesPositionBy_Id.School_Id.ToString()))
            {
                return BadRequest("You didn't fill all the fields");
            }
            if (_iformat.InvalidFormat1(getEntitiesPositionBy_Id.Id) == false)
            {
                return BadRequest("Your input is in the worng format");
            }
            if (_iformat.InvalidFormat1(getEntitiesPositionBy_Id.School_Id) == false)
            {
                return BadRequest("Your input for School Id is in the worng format");
            }
            var search = await _context.position.FirstOrDefaultAsync(p=>p.id==getEntitiesPositionBy_Id.Id
            && p.school_id== getEntitiesPositionBy_Id.School_Id );
            if(search == null)
            {
                return BadRequest("Your request does not exist");
            }
            else
            {
                return Ok(search);
            }
        }

        [HttpGet("BySearch")]
        public async Task<ActionResult> GetPositonBy_Search(GetEntitiesPositionBy_Search getEntitiesPositionBy_Search)
        {
            if (string.IsNullOrEmpty(getEntitiesPositionBy_Search.Position_name)
                || string.IsNullOrEmpty(getEntitiesPositionBy_Search.School_Id.ToString()))
            {
                return BadRequest("You didn't fill all the fields");
            }
            if (_iformat.InvalidFormat(getEntitiesPositionBy_Search.Position_name) == true)
            {
                return BadRequest("Your input is in the worng format");
            }
            if (_iformat.InvalidFormat1(getEntitiesPositionBy_Search.School_Id) == false)
            {
                return BadRequest("Your input for School Id is in the worng format");
            }
            var search = await _context.position.FirstOrDefaultAsync(p => p.position_name==getEntitiesPositionBy_Search.Position_name.ToUpper()
            && p.school_id ==getEntitiesPositionBy_Search.School_Id);
            if (search == null)
            {
                return BadRequest("Your request does not exist");
            }
            else
            {
                return Ok(search);
            }
        }
        [HttpGet("GetPositionBySchoolId")]
        public async Task<ActionResult<List<position>>> GetBySchoolId(GetEntitiesSchoolById getFeesBySchoolId)
        {
            if (string.IsNullOrEmpty(getFeesBySchoolId.School_id.ToString()))
            {
                return BadRequest("Your School Id is empty");
            }
            if (_iformat.InvalidFormat1(getFeesBySchoolId.School_id) == false)
            {
                return BadRequest("Your input for Scchool Id is worng");
            }
            var search = await _context.position.Where(c => c.school_id == getFeesBySchoolId.School_id).ToListAsync();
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
        public async Task<ActionResult> Post_Position(PostEntitiesPosition postEntitiesPosition)
        {
            if(string.IsNullOrEmpty(postEntitiesPosition.Position_name))
                //|| string.IsNullOrEmpty(postEntitiesPosition.Id.ToString()))
            {
                return BadRequest("Fill all the fields");
            }
            //if (_iformat.InvalidFormat1(postEntitiesPosition.Id) == false)
            //{
            //    return BadRequest("Your Id is in the worng format");
            //}
            if (_iformat.InvalidFormat(postEntitiesPosition.Position_name) == true)
            {
                return BadRequest("Your Position_name is in the worng format");
            }
            var PreventDuplicate = await _context.position.FirstOrDefaultAsync(f => f.position_name == postEntitiesPosition.Position_name.ToUpper()
            && f.school_id == postEntitiesPosition.School_Id);
            if (PreventDuplicate != null)
            {
                return BadRequest("The Position with the same of the Position name and school Id already exist");
            }
            
                var indexing = await _context.fieldof_work.OrderByDescending(s => s.id).FirstOrDefaultAsync();
            int newId = indexing == null ? 1 : indexing.id + 1;
            var newPositon = new position
            {
                 id = newId,
                  position_name = postEntitiesPosition.Position_name.ToUpper(),
                   school_id = postEntitiesPosition.School_Id
                  
            };
            await _context.position.AddAsync(newPositon);
            await _context.SaveChangesAsync();
            return Ok("Positon created successfully");
        }

        //// PUT api/values/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody]string value)
        //{
        //}

        // DELETE api/values/5
        [HttpDelete("DeleteById")]
        public async Task<ActionResult> DeleteById(DeleteEntitiesPositionBy_Id deleteEntitiesPositionBy_Id)
        {
            if (string.IsNullOrEmpty(deleteEntitiesPositionBy_Id.Id.ToString())
                || string.IsNullOrEmpty(deleteEntitiesPositionBy_Id.School_Id.ToString()))
            {
                return BadRequest("You didn't fill all the fields");
            }
            if (_iformat.InvalidFormat1(deleteEntitiesPositionBy_Id.Id) == false)
            {
                return BadRequest("Your input for Id is in the worng format");
            }
            if (_iformat.InvalidFormat1(deleteEntitiesPositionBy_Id.School_Id) == false)
            {
                return BadRequest("Your input for School Id is in the worng format");
            }
            var search = await _context.position.FirstOrDefaultAsync(p=>p.id==deleteEntitiesPositionBy_Id.Id
            && p.school_id==deleteEntitiesPositionBy_Id.School_Id);
            if(search == null)
            {
                return BadRequest("Your request does not exist");
            }
            else
            {
                 _context.position.Remove(search);
                await _context.SaveChangesAsync();
                return Ok("Positon is deleted successfully");
            }
        }
    }
}

