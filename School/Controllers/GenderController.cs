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
    public class GenderController : Controller
    {
        private readonly SchoolContext _context;
        public readonly IformatInput _iformat;
        public GenderController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;
        }
        // GET: api/values
        [HttpGet("Get_All")]
        public async Task<ActionResult<List<gender>>> GetGender()
        {
            return await _context.gender.ToListAsync();
        }

        // GET api/values/5
        //[HttpGet("{id}")]
        //public string Get(int id)
        //{
        //    return "value";
        //}

        ////// POST api/values
        //[HttpPost("Create_Gender")]
        //public async Task<ActionResult> PostGender( PostEntitiesGender postEntitiesGender)
        //{
        //    if(postEntitiesGender.Gender_Id<=0
        //        && string.IsNullOrEmpty(postEntitiesGender.Gender_Name))
        //    {
        //        return BadRequest("Your querry is invalid");
        //    }
        //    if (_iformat.InvalidFormat1(postEntitiesGender.Gender_Id) == false)
        //    {
        //        return BadRequest("Yor Gender Id input is not in the correct format");
        //    }
        //    if (_iformat.InvalidFormat(postEntitiesGender.Gender_Name) == true)
        //    {
        //        return BadRequest("Yor Gender Id input is not in the correct format");
        //    }
        //    var newGender = new gender
        //    {
        //        gender_id = postEntitiesGender.Gender_Id,
        //        gender_name = postEntitiesGender.Gender_Name
        //    };
        //    await _context.gender.AddAsync(newGender);
        //    await _context.SaveChangesAsync();
        //    return Ok("Gender is created successfully");
            
        //}

        //// PUT api/values/5
        //[HttpPut("{id}")]
        //public void Put(int id, [FromBody]string value)
        //{
        //}

//        // DELETE api/values/5
//        [HttpDelete("DeleteById")]
//        public async Task<ActionResult> DeleteById(DeleteEntitiesGenderById deleteEntitiesGenderById)
//        {
//            if (deleteEntitiesGenderById.Gender_id <= 0)
//            {
//                return BadRequest("Your input is invalid");
//            }
//            if (_iformat.InvalidFormat1(deleteEntitiesGenderById.Gender_id) == false)
//            {
//                return BadRequest("The Format of your input in valid");
//            }
//            var delete = await _context.gender.FindAsync(deleteEntitiesGenderById.Gender_id);
//            if (delete == null)
//            {
//                return BadRequest("Your querry does not exist");
//            }
//            _context.gender.Remove(delete);
//            await _context.SaveChangesAsync();
//            return Ok("School is deleted successfully");
//        }
//        [HttpDelete("BySearch")]
//        public async Task<ActionResult> DeleteBySearch(DeleteEntitiesGenderBySearch deleteEntitiesGenderBySearch)
//        {
//            if (string.IsNullOrWhiteSpace(deleteEntitiesGenderBySearch.Gender_name))
//            {
//                return BadRequest("Your input is invalid");
//            }
//            if (_iformat.InvalidFormat(deleteEntitiesGenderBySearch.Gender_name) == true)
//            {
//                return BadRequest("The Format of your input in valid");
//            }
//            var delete = await _context.gender.Where(s => s.gender_name.Contains(deleteEntitiesGenderBySearch.Gender_name)).ToListAsync();
//            if (!delete.Any())
//            {
//                return BadRequest("Your querry does not exist");
//            }

//            _context.gender.RemoveRange(delete);
//            await _context.SaveChangesAsync();

//            return Ok("Deleted Successfully");
//        }
   }
}

