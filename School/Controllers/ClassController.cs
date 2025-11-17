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
    public class ClassController : Controller
    {
        private readonly SchoolContext _context;
        public readonly IformatInput _iformat;
        // GET: api/values
        public ClassController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;
        }
        [HttpGet("Get_All")]
        public async Task<ActionResult<List<classes>>> GetClass()
        {
            return await _context.classes.ToListAsync();
        }

        [HttpGet("GetById")]
        public async Task<ActionResult<List<classes>>> GetById( GetEntitiesClassById getEntitiesClassById)
        {
            if (getEntitiesClassById.Class_id<=0)
            {
                return BadRequest("Your querry is empty");
            }
            if (_iformat.InvalidFormat1(getEntitiesClassById.Class_id) == false)
            {
                return BadRequest("Your input Format is not valid");
            }
            
                var search = await _context.schools.FindAsync(getEntitiesClassById.Class_id);
                if (search == null)
                {
                    return BadRequest("Your querry dosen't exist in the database");
                }
                else
                {
                    return Ok(search);
                }
          
        }
        [HttpGet("GetClassBySchoolId")]
        public async Task<ActionResult<List<classes>>> GetBySchoolId(GetEntitiesSchoolById getClassBySchoolId)
        {
            if (string.IsNullOrEmpty(getClassBySchoolId.School_id.ToString()))
            {
                return BadRequest("Your School Id is empty");
            }
            if (_iformat.InvalidFormat1(getClassBySchoolId.School_id) == false)
            {
                return BadRequest("Your input for Scchool Id is worng");
            }
            var search = await _context.classes.Where(c => c.school_id == getClassBySchoolId.School_id).ToListAsync();
            if (search==null)
            {
                return BadRequest("There is no Class");
            }
            else
            {
                return Ok(search);
            }
        }

        // GET api/values/5
        [HttpGet("GetBySearch")]
        public async Task<ActionResult<List<classes>>> GetBySearch(GetEntitiesClassBySearch getEntitiesClassBySearch)
        {
            if (string.IsNullOrEmpty(getEntitiesClassBySearch.Class_name))
            {
                return BadRequest("Your querry is empty");
            }
            if (_iformat.InvalidFormat(getEntitiesClassBySearch.Class_name) == true)
            {
                return BadRequest("The Format of your input is invalid");
            }
          
            try
            {
                var search = await _context.classes.Where(ing => ing.name.Contains(getEntitiesClassBySearch.Class_name)).ToListAsync();

                if (!search.Any() )
                {
                    return BadRequest("Your search dosen't exist in the database");
                }
                else
                {
                    return Ok(search);
                }
            }
            catch (EmptyField)
            {
                throw new EmptyField("You didn't fill all the fields ");
            }
            
        }

        // PUT api/values
        [HttpPut("Update_Class")]
        public async Task<ActionResult> PutClass(PutEntitiesClass putEntitiesClass)
        {
            try
            {
                if (_iformat.InvalidFormat1(putEntitiesClass.Id) == false && putEntitiesClass.Id<=0)
                {
                    return BadRequest("Yor Class Id input is not in the correct format");
                }
                var search = await _context.classes.FindAsync(putEntitiesClass.Id);
                if (search == null)
                {
                    return BadRequest("Class does not exist");
                }
                else
                {
                    if (search.acadamic_year == null)
                    {
                        return BadRequest("You didn't Enter Acadamic year, Format:YYYY/YYYY or YYYY-YYYY");
                    }
                    if (_iformat.InvalidFormat(search.acadamic_year) == true)
                    {
                        return BadRequest("Your input is not in the valid format ");
                    }
                    if (search.class_address == null)
                    {
                        return BadRequest("You didn't Enter Class Address");
                    }
                    if (_iformat.InvalidFormat(search.class_address) == true)
                    {
                        return BadRequest("Your input is not in the valid format ");
                    }

                    if (search.name == null)
                    {
                        return BadRequest("You didn't Enter Class Name");
                    }
                    if (_iformat.InvalidFormat(search.name) == true)
                    {
                        return BadRequest("Your input is not in the valid format ");
                    }

                    if (search.school_id <= 0)
                    {
                        return BadRequest("You didn't Enter a valid School_id");
                    }
                    if (_iformat.InvalidFormat1(search.school_id) == false)
                    {
                        return BadRequest("Your input is not in the valid format ");
                    }
                    search.acadamic_year = string.IsNullOrEmpty(putEntitiesClass.Acadamic_year) ? search.acadamic_year : putEntitiesClass.Acadamic_year;
                    search.class_address = string.IsNullOrEmpty(putEntitiesClass.Class_address) ? search.class_address : putEntitiesClass.Class_address;
                    search.name = string.IsNullOrEmpty(putEntitiesClass.Name) ? search.name : putEntitiesClass.Name.ToUpper();
                    search.school_id = string.IsNullOrEmpty(putEntitiesClass.School_id.ToString()) ? search.school_id : putEntitiesClass.School_id;

                }
                return Ok("Update was Successful");
            }
            catch (EmptyField)
            {
                throw new EmptyField("You didn't enter the class id");
            }
        }    

        // POST api/values/5
        [HttpPost("Create_Class")]
        public async Task<ActionResult> PostClass(PostEntitiesClass postEntitiesClass)
        {
            if (string.IsNullOrWhiteSpace(postEntitiesClass.Acadamic_year)
                || string.IsNullOrWhiteSpace(postEntitiesClass.Class_address)
                || string.IsNullOrWhiteSpace(postEntitiesClass.Name)
                || postEntitiesClass.School_id <= 0
                )
            {
                return BadRequest("Fill all the provided fields");
            }
            if (_iformat.InvalidFormat(postEntitiesClass.Acadamic_year)==true)
            {
                return BadRequest("Your input for Acadamic is in the Worng Format, Format:YYYY-YYYY or YYYY/YYYY");
            }
            if (_iformat.InvalidFormat(postEntitiesClass.Class_address)==true)
            {
                return BadRequest("Your input for Class Address is in the Worng Format");
            }   
            if (_iformat.InvalidFormat(postEntitiesClass.Name)==true)
            {
                return BadRequest("Your input for Name is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(postEntitiesClass.School_id)==false)
            {
                return BadRequest("Your format for School Id is in the Worng Format ");
            }
            var CheckIfSchoolId_Exist = await _context.schools.FirstOrDefaultAsync(s => s.id == postEntitiesClass.School_id);
            if (CheckIfSchoolId_Exist == null)
            {
                return BadRequest("School Id does not exist");
            }
            var indexing = await _context.classes.OrderByDescending(s => s.id).FirstOrDefaultAsync();

            int newId = (indexing != null ? indexing.id + 1 : 1);
            var PreventDuplicate = await _context.classes.FirstOrDefaultAsync(c => c.acadamic_year == postEntitiesClass.Acadamic_year
            && c.name == postEntitiesClass.Name.ToUpper() && c.school_id == postEntitiesClass.School_id);
            if (PreventDuplicate == null)
            {
                var NewClass = new classes
                {
                    acadamic_year = postEntitiesClass.Acadamic_year,
                    class_address = postEntitiesClass.Class_address,
                    id = newId,
                    name = postEntitiesClass.Name.ToUpper(),
                    school_id = postEntitiesClass.School_id,
                    school_name = CheckIfSchoolId_Exist.name.ToUpper(),
                };

                await _context.classes.AddAsync(NewClass);
                await _context.SaveChangesAsync();
                return Ok(new {
                    message ="Class is created Succefully",
                ClassId = NewClass.id});

            }
            else
            {
                return BadRequest("You have already this class created the with same class name and acadamic year");
            }

            

        }

        // DELETE api/values/5
        [HttpDelete("DeleteById")]
        public async Task<ActionResult> DeleteById(DeleteEntitesClassById deleteEntitesClassById)
        {
            if (deleteEntitesClassById.Class_id<= 0)
            {
                return BadRequest("Youe input is not valid");
            }
            if (_iformat.InvalidFormat1(deleteEntitesClassById.Class_id) == false)
            {
                return BadRequest("Your input is not in the correct format");
            }


            var delete_class = await _context.classes.FindAsync(deleteEntitesClassById.Class_id);
            if (delete_class == null)
            {
                return BadRequest("Your Id does not exist exist");
            }
           _context.classes.Remove(delete_class);
            var delete_Subjectclass = await _context.subjectclass.FindAsync(deleteEntitesClassById.Class_id);
            if (delete_Subjectclass != null)
            {
                _context.subjectclass.Remove(delete_Subjectclass);
            }
            await _context.SaveChangesAsync();
            return Ok("Class is deleted successfully");
        }
    }
}