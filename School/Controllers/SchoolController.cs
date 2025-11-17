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
using School.DTO.GetDTO;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace School.Controllers
{
    [Route("api/[controller]")]
    public class SchoolController : Controller
    {
        private readonly SchoolContext _context;
        public readonly IformatInput _iformat;
        public SchoolController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;

        }

       
        // GET: api/values
        [HttpGet("GetALl")]
        public async Task<ActionResult<List<GetSchoolDTO>>> GetSchool()
        {
            return await _context.schools.Select(s => new GetSchoolDTO
            {
              Address = s.address,
                Established_date = s.established_date,
                 Phone_number = s.phone_number,
                  SchoolTypeName = s.schooltype_name,
                   School_id = s.id,
                    School_name = s.name,
                     School_website = s.website,
                Type_Id = s.type_id,
            }).ToListAsync();
        }

        // GET api/values/5
        [HttpGet("GetById")]
        public async Task<ActionResult<List<GetSchoolDTO>>> GetSchoolById(GetEntitiesSchoolById getEntitiesSchoolById)
        {
            if (getEntitiesSchoolById.School_id <= 0)
            {
                return BadRequest("Your input is invalid");
            }
            if (_iformat.InvalidFormat1(getEntitiesSchoolById.School_id) == false)
            {
                return BadRequest("The Format of your input is invalid");
            }
            var search = await _context.schools.Select(s => new GetSchoolDTO
            {
                Address = s.address,
                Established_date = s.established_date,
                Phone_number = s.phone_number,
                SchoolTypeName = s.schooltype_name,
                School_id = s.id,
                School_name = s.name,
                School_website = s.website,
                Type_Id = s.type_id,
            }).ToListAsync();
            if (search == null)
            {
                return BadRequest("Your querry does not exist");
            }
            return Ok(search);
        }

        [HttpGet("GetBySearch")]
        public async Task<ActionResult<List<schools>>> GetBySearch(GetEntitiesSchoolBySearch getEntitiesSchoolBySearch)
        {
            if (string.IsNullOrEmpty(getEntitiesSchoolBySearch.School_name))
            {
                return BadRequest("Your input is invalid");
            }
            if (_iformat.InvalidFormat(getEntitiesSchoolBySearch.School_name))
            {
                return BadRequest("The Format of your input is invalid");
            }
            var search = await _context.schools.Where(s => s.name.Contains(getEntitiesSchoolBySearch.School_name.ToUpper())).Select(s => new GetSchoolDTO
            {
                Address = s.address,
                Established_date = s.established_date,
                Phone_number = s.phone_number,
                SchoolTypeName = s.schooltype_name,
                School_id = s.id,
                School_name = s.name,
                School_website = s.website,
                Type_Id = s.type_id,
            }).ToListAsync();
            if (!search.Any())
            {
                return BadRequest("Your querry does not exist");
            }
            return Ok(search);

        }

        

        // POST api/values
        [HttpPost("Create_School")]
        public async Task<ActionResult>  PostSchool( PostEntitiesSchool postEntitiesSchool)
        {
            //if (postEntitiesSchool == null)
            //{
            //    return BadRequest("School data is required");
            //}
            if (string.IsNullOrWhiteSpace(postEntitiesSchool.Address)
                || string.IsNullOrWhiteSpace(postEntitiesSchool.Established_date.ToString())
                || string.IsNullOrWhiteSpace(postEntitiesSchool.Phone_number)
               // && postEntitiesSchool.School_id<=0
                || string.IsNullOrWhiteSpace(postEntitiesSchool.School_name)
                || string.IsNullOrWhiteSpace(postEntitiesSchool.School_website))
                //|| string.IsNullOrWhiteSpace(postEntitiesSchool.Type_Id.ToString())
                
            {
                return BadRequest("Your input is invalid");
            }

            if (_iformat.InvalidFormat(postEntitiesSchool.Address)==true)
            {
                return BadRequest("Your input for Address is in the Worng Format");
            }
            if (!DateTime.TryParse(postEntitiesSchool.Established_date.ToString(), out DateTime date))
            {
                return BadRequest("Your input for Established year is in the Worng Format, Format:YYYY/MM/DD or YYYY-MM-DD");
            }
            if (_iformat.InvalidFormat(postEntitiesSchool.Phone_number)==true)
            {
                return BadRequest("Your input for Phone Number is in the Worng Format");
            }
            //if (_iformat.InvalidFormat1(postEntitiesSchool.School_id) == false)
            //{
            //    return BadRequest("Your input for School Id is in the Worng Format");
            //}
            if (_iformat.InvalidFormat(postEntitiesSchool.School_name) == true)
            {
                return BadRequest("Your input for School Name is in the Worng Format");
            }
            if (_iformat.InvalidFormat(postEntitiesSchool.School_website) == true)
            {
                return BadRequest("Your input for School Website is in the Worng Format");
            }
            //if (_iformat.InvalidFormat1(postEntitiesSchool.Type_Id) == false)
            //{
            //    return BadRequest("Your input for Type is in the Worng Format");
                
            //}
            var indexing = await _context.schools.OrderByDescending(s => s.id).FirstOrDefaultAsync();
            int newId = (indexing != null ? indexing.id + 1 : 1);
            //var CheckIfTypeExist = await _context.school_type.FirstOrDefaultAsync(s =>s.school_id == newId);
            //if (CheckIfTypeExist == null)
            //{
            //    return BadRequest("Your School type Id does not exist");
            //}
            var PreventDuplicate = await _context.schools.FirstOrDefaultAsync(f => f.name == postEntitiesSchool.School_name.ToUpper() || f.phone_number== postEntitiesSchool.Phone_number || f.website==postEntitiesSchool.School_website );
            if (PreventDuplicate != null)
            {
                return BadRequest("The  School with the same School name already exist");
            }

            

            
            var newSchool = new schools
            {
                 address = postEntitiesSchool.Address,
                  established_date =date,
                   id = newId,
                    name = postEntitiesSchool.School_name.ToUpper(),
                     phone_number = postEntitiesSchool.Phone_number,
                      type_id =null,
                       website = postEntitiesSchool.School_website,
                        schooltype_name = null
            };

           
       
            await _context.schools.AddAsync(newSchool);
            await  _context.SaveChangesAsync();
           

            
            return Ok(new {
               message = "School created successfully",
            SchoolId = newSchool.id});
        }

        // PUT api/values/5
        [HttpPut("UpdateById/ChooseSchoolType")]
        public async Task<ActionResult> PutSchool(PutEntitiesSchool putEntitiesSchool)
        {
            if (string.IsNullOrWhiteSpace(putEntitiesSchool.Address)
            //    && string.IsNullOrWhiteSpace(putEntitiesSchool.Established_date)
            //    &&string.IsNullOrWhiteSpace( putEntitiesSchool.Phone_number)
            //    && putEntitiesSchool.School_id <= 0
            //    && string.IsNullOrWhiteSpace(putEntitiesSchool.School_name)
            //    && string.IsNullOrWhiteSpace(putEntitiesSchool.School_website)
                && string.IsNullOrWhiteSpace(putEntitiesSchool.Type_Id.ToString())
                )
            {
                return BadRequest("Your you have to input at least School type Id");
            }

          

            if (_iformat.InvalidFormat(putEntitiesSchool.Address) == true)
            {
                return BadRequest("Your input for Address is in the Worng Format");
            }
            if (!DateTime.TryParse(putEntitiesSchool.Established_date.ToString(), out DateTime date))
            {
                return BadRequest("Your input for Established year is in the Worng Format, Format:YYYY/MM/DD or YYYY-MM-DD");
            }
            if (_iformat.InvalidFormat(putEntitiesSchool.Phone_number) == true)
            {
                return BadRequest("Your input for Phone Number is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(putEntitiesSchool.School_id) == false)
            {
                return BadRequest("Your input for School Id is in the Worng Format");
            }
            if (_iformat.InvalidFormat(putEntitiesSchool.School_name) == true)
            {
                return BadRequest("Your input for School Name is in the Worng Format");
            }
            if (_iformat.InvalidFormat(putEntitiesSchool.School_website) == true)
            {
                return BadRequest("Your input for School Website is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(putEntitiesSchool.Type_Id) == false)
            {
                return BadRequest("Your input for Type is in the Worng Format");
            }
           
            
            var search =await _context.schools.FindAsync(putEntitiesSchool.School_id);
            if (search ==null)
            {
                return BadRequest("Your School Id does not exist");
            }
            else
            {
                var CheckIfTypeExist = await _context.school_type.FirstOrDefaultAsync(s => s.id == putEntitiesSchool.Type_Id && s.school_id==putEntitiesSchool.School_id) ;
                if (CheckIfTypeExist == null)
                {
                    search.address = string.IsNullOrEmpty(putEntitiesSchool.Address) ? search.address : putEntitiesSchool.Address;
                    search.established_date = string.IsNullOrEmpty(putEntitiesSchool.Established_date.ToString()) ? search.established_date : putEntitiesSchool.Established_date;
                    search.name = string.IsNullOrEmpty(putEntitiesSchool.School_name) ? search.name : putEntitiesSchool.School_name.ToUpper();
                    search.phone_number = string.IsNullOrEmpty(putEntitiesSchool.Phone_number) ? search.phone_number : putEntitiesSchool.Phone_number;
                    search.type_id =  search.type_id ;
                    search.schooltype_name = search.schooltype_name;
                    search.website = string.IsNullOrEmpty(putEntitiesSchool.School_website) ? search.website : putEntitiesSchool.School_website;
                    return BadRequest(new
                    {
                        message = "Your School Type Id does not exist"
                    });
                }
                else
                {
                    search.address = string.IsNullOrEmpty(putEntitiesSchool.Address) ? search.address : putEntitiesSchool.Address;
                    search.established_date = string.IsNullOrEmpty(putEntitiesSchool.Established_date.ToString()) ? search.established_date : putEntitiesSchool.Established_date;
                    search.name = string.IsNullOrEmpty(putEntitiesSchool.School_name) ? search.name : putEntitiesSchool.School_name.ToUpper();
                    search.phone_number = string.IsNullOrEmpty(putEntitiesSchool.Phone_number) ? search.phone_number : putEntitiesSchool.Phone_number;
                    search.type_id =  putEntitiesSchool.Type_Id;
                    search.schooltype_name = CheckIfTypeExist.type_name;
                    search.website = string.IsNullOrEmpty(putEntitiesSchool.School_website) ? search.website : putEntitiesSchool.School_website;

                }

            }                                                                                        //int num = 5;
                                                                                                     //string.IsNullOrEmpty(num.ToString());


            _context.Entry(search).State = EntityState.Modified;

            
            await _context.SaveChangesAsync();
            return Ok("Updated successfully");
        }

        // DELETE api/values/5
        [HttpDelete("ById")]
        public async Task<ActionResult> DeleteSchool(DeleteEntitiesSchoolById deleteEntitiesSchoolById)
        {
            try
            {
                if (deleteEntitiesSchoolById.School_id <= 0)
                {
                    return BadRequest("Your input is invalid");
                }
                if (_iformat.InvalidFormat1(deleteEntitiesSchoolById.School_id) == false)
                {
                    return BadRequest("The Format of your input in valid");
                }
                var delete = await _context.schools.FindAsync(deleteEntitiesSchoolById.School_id);
                if (delete == null)
                {
                    return BadRequest("Your querry does not exist");
                }
                _context.schools.Remove(delete);
                await _context.SaveChangesAsync();
                return Ok("School is deleted successfully");
            }
            catch (Exception)
            {
                return BadRequest("You can't delete school, other class dpends on it");
            }
            
        }

        //[HttpDelete("BySearch")]
        //public async Task<ActionResult> DeleteBySearch(DeleteEntitiesSchoolByName deleteEntitiesSchoolByName)
        //{
        //    if (string.IsNullOrWhiteSpace(deleteEntitiesSchoolByName.School_Name))
        //    {
        //        return BadRequest("Your input is invalid");
        //    }
        //    if (_iformat.InvalidFormat(deleteEntitiesSchoolByName.School_Name) == true)
        //    {
        //        return BadRequest("The Format of your input in valid");
        //    }
        //    // var delete = await _context.schools.Where(s => s.name.Contains(deleteEntitiesSchoolByName.School_Name)).ToListAsync();
        //    var delete = await _context.schools.Where(s => s.name.Contains(deleteEntitiesSchoolByName.School_Name.ToUpper())).ToListAsync();
        //    if (!delete.Any())
        //    {
        //        return BadRequest("Your querry does not exist");
        //    }

        //    _context.schools.RemoveRange(delete);
        //    await _context.SaveChangesAsync();

        //  return Ok(delete);
        //}

        // GET: api/values
        [HttpGet("GetCurrent_School")]
        public async Task<ActionResult<schools>>  GetCurrentSchool()
        {
            var indexing = await _context.schools.OrderByDescending(s => s.id).FirstOrDefaultAsync();
            var current_id = indexing == null ? 1 : indexing.id + 1;
            return Ok(new
            {
                message= "This is your current School Id",
                id =  current_id
            });
        }
    }
}

