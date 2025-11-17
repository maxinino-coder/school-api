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
using System.Net.Mail;
using System.Net.NetworkInformation;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace School.Controllers
{
    [Route("api/[controller]")]
    public class StaffController : Controller   
    {
        private readonly SchoolContext _context;
        public readonly IformatInput _iformat;
        public StaffController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;
        }

        // GET: api/values
        [HttpGet("Get_All")]
        public async Task<ActionResult<List<staff>>> GetStaff()
        {
            return await _context.staff.ToListAsync();
        }

        // GET api/values/5
        [HttpGet("BgetById")]
        public async Task<ActionResult<List<staff>>> GetById(GetEntitesStaffById getEntitesStaffById)
        {
            if (getEntitesStaffById.Staff_id<=0)
            {
                return BadRequest("Your input is invalid");
            }
            if (_iformat.InvalidFormat1(getEntitesStaffById.Staff_id) == false)
            {
                return BadRequest("Your input is in the correct Format");
            }
            var get_staff = await _context.staff.FindAsync(getEntitesStaffById.Staff_id);
            if (get_staff == null)
            {
                return BadRequest("Your querry does not exist");
            }
            return Ok(get_staff);
        }

        [HttpGet("GetBySearch")]
        public async Task<ActionResult<List<staff>>> GetBySearch(GetEntitesStaffBySearch getEntitesStaffBySearch)
        {
            if (string.IsNullOrWhiteSpace(getEntitesStaffBySearch.Staff_name))
            {
                return BadRequest("Your input is invalid");
            }
            if (_iformat.InvalidFormat(getEntitesStaffBySearch.Staff_name) == true)
            {
                return BadRequest("Your input is in the correct Format");
            }
            var search = await _context.staff.Where(s => s.name.Contains(getEntitesStaffBySearch.Staff_name.ToUpper())).ToListAsync();
            if(!search.Any())
            {
                return BadRequest("Your querry does not exist");
            }
            return Ok(search);
        }
        [HttpGet("GetStaffBySchoolId")]
        public async Task<ActionResult<List<staff>>> GetBySchoolId(GetEntitiesSchoolById getFeesBySchoolId)
        {
            if (string.IsNullOrEmpty(getFeesBySchoolId.School_id.ToString()))
            {
                return BadRequest("Your School Id is empty");
            }
            if (_iformat.InvalidFormat1(getFeesBySchoolId.School_id) == false)
            {
                return BadRequest("Your input for Scchool Id is worng");
            }
            var search = await _context.staff.Where(c => c.school_id == getFeesBySchoolId.School_id).ToListAsync();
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
        [HttpPost("Create_Staff")]
        public async Task<ActionResult> PostStaff(PostEntitesStaff postEntitesStaff )
        {
            


                if (postEntitesStaff.Dateofhire == null || string.IsNullOrWhiteSpace(postEntitesStaff.Dateofhire.ToString())
                || string.IsNullOrWhiteSpace(postEntitesStaff.Email_address)
               //|| string.IsNullOrWhiteSpace(postEntitesStaff.Endofservice)
               || string.IsNullOrWhiteSpace(postEntitesStaff.Fieldofwork_Id.ToString())
               || postEntitesStaff.Gender <= 0
               //&& postEntitesStaff.Staff_id<=0
               || string.IsNullOrWhiteSpace(postEntitesStaff.Location)
               || string.IsNullOrWhiteSpace(postEntitesStaff.Name)
               || string.IsNullOrWhiteSpace(postEntitesStaff.Qualification_Id.ToString())
               || postEntitesStaff.School_id <= 0
               || string.IsNullOrWhiteSpace(postEntitesStaff.Telephone_number)
               || string.IsNullOrWhiteSpace(postEntitesStaff.Position_Id.ToString())
                )
                {
                    return BadRequest("You did not fill all the fields");
                }
                if (_iformat.InvalidFormat(postEntitesStaff.Email_address) == true)
                {
                    return BadRequest("Your input for Email Address is in the Worng Format");
                }
                if (!DateTime.TryParse(postEntitesStaff.Endofservice.ToString(), out DateTime EndOf_service))
                {
                            return BadRequest("Invalid End Of Service format!");
                }
                if (_iformat.InvalidFormat1(postEntitesStaff.Fieldofwork_Id) == false)
                {
                    return BadRequest("Your input for Field of Work is in the Worng Format");
                }
                if (_iformat.InvalidFormat1(postEntitesStaff.Gender) == false)
                {
                    return BadRequest("Your input for Gender is in the Worng Format");
                }
                //if (_iformat.InvalidFormat1(postEntitesStaff.Staff_id) == false)
                //{
                //    return BadRequest("Your input for Staff_id is in the Worng Format");
                //}
                if (_iformat.InvalidFormat(postEntitesStaff.Location) == true)
                {
                    return BadRequest("Your input for Staff Location is in the Worng Format");
                }
                if (_iformat.InvalidFormat(postEntitesStaff.Name) == true)
                {
                    return BadRequest("Your input for Staff Name is in the Worng Format");
                }
                if (_iformat.InvalidFormat1(postEntitesStaff.Qualification_Id) == false)
                {
                    return BadRequest("Your input for Qualification is in the Worng Format");
                }

                if (_iformat.InvalidFormat(postEntitesStaff.Telephone_number) == true)
                {
                    return BadRequest("Your input for Telephone number is in the Worng Format");
                }
                if (_iformat.InvalidFormat1(postEntitesStaff.Position_Id) == false)
                {
                    return BadRequest("Your input for Staff is in the Worng Format");
                }
                if (_iformat.InvalidFormat1(postEntitesStaff.School_id) == false)
                {
                    return BadRequest("Your input for School Id is in the Worng Format");
                }

            
                if (!DateTime.TryParse(postEntitesStaff.Dateofhire.ToString(), out DateTime result))
                {  
                   return BadRequest("Invalid date of hire format!, Format:YYYY/MM/DD or YYYY-MM-DD");
                }



                var CheckIfSchoolId_Exist = await _context.schools.FirstOrDefaultAsync(s => s.id == postEntitesStaff.School_id);
                    if (CheckIfSchoolId_Exist == null)
                    {
                        return BadRequest("School Id does not exist");
                    }
            var CheckIfPositionId_Exist = await _context.position.FirstOrDefaultAsync(p => p.id == postEntitesStaff.Position_Id
            && p.school_id==postEntitesStaff.School_id);
            if(CheckIfPositionId_Exist == null)
            {
                return BadRequest("Positon_Id does not exist");
            }
            var CheckIfFieldOf_WorkIdExist = await _context.fieldof_work.FirstOrDefaultAsync(f => f.id == postEntitesStaff.Fieldofwork_Id
            && f.school_id == postEntitesStaff.School_id);
            if(CheckIfFieldOf_WorkIdExist == null)
            {
                return BadRequest("Your Field Of Work Id does not exist");
            }
            var CheckIfQualificationId_Exist = await _context.qualification.FirstOrDefaultAsync(q => q.id == postEntitesStaff.Qualification_Id
            && q.school_id == postEntitesStaff.School_id);
            if (CheckIfQualificationId_Exist == null)
            {
                return BadRequest("Your Qualification Id does not exist");
            }
            var PreventDuplicate = await _context.staff.FirstOrDefaultAsync(f => f.email_address == postEntitesStaff.Email_address && f.telephone_number==postEntitesStaff.Telephone_number
      && f.school_id == postEntitesStaff.School_id && f.location == postEntitesStaff.Location);
            if (PreventDuplicate != null)
            {
                return BadRequest("The Saff is already created");
            }
            var indexing = await _context.staff.OrderByDescending(s => s.id).FirstOrDefaultAsync();
                int newId = (indexing != null ? indexing.id + 1 : 1);
            if (string.IsNullOrEmpty(postEntitesStaff.Endofservice.ToString()))
            {
                var newStaff = new staff
                {
                    date_of_hire = result,
                    email_address = postEntitesStaff.Email_address,
                    end_of_service = null,
                    fieldof_work_id = postEntitesStaff.Fieldofwork_Id,
                    gender_id = postEntitesStaff.Gender,
                    id = newId,
                    location = postEntitesStaff.Location,
                    name = postEntitesStaff.Name.ToUpper(),
                    qualification_id = postEntitesStaff.Qualification_Id,
                    school_id = postEntitesStaff.School_id,
                    position_id = postEntitesStaff.Position_Id,
                    telephone_number = postEntitesStaff.Telephone_number,
                };

                await _context.staff.AddAsync(newStaff);
                await _context.SaveChangesAsync();
                return Ok("Staff Created Successfully");
            }
            else
            {
                var newStaff = new staff
                {
                    date_of_hire = result,
                    email_address = postEntitesStaff.Email_address,
                    end_of_service = postEntitesStaff.Endofservice,
                    fieldof_work_id = postEntitesStaff.Fieldofwork_Id,
                    gender_id = postEntitesStaff.Gender,
                    id = newId,
                    location = postEntitesStaff.Location,
                    name = postEntitesStaff.Name.ToUpper(),
                    qualification_id = postEntitesStaff.Qualification_Id,
                    school_id = postEntitesStaff.School_id,
                    position_id = postEntitesStaff.Position_Id,
                    telephone_number = postEntitesStaff.Telephone_number,
                };

                await _context.staff.AddAsync(newStaff);
                await _context.SaveChangesAsync();
                return Ok("Staff Created Successfully");
            }
               


               

           
               
                //var Field ="Teacher".ToLower();    
                //    if (postEntitesStaff.Fieldofwork.Contains(Field)) 
                //{
                //    var newSubjectStaff = new subject_teacher
                //    {
                //        subject_id = postEntitesStaff.Specialization,
                //         teacher_id = postEntitesStaff.
                //    };
                //}
                
           
        }

        // PUT api/values/5
        [HttpPut("UpdateById")]
        public async Task<ActionResult> PutStaff(PutEntitesStaff putEntitesStaff)
        {
            

            //if (putEntitesStaff.Dateofhire == null
            //    && string.IsNullOrWhiteSpace(putEntitesStaff.Email_address)
            //   && string.IsNullOrWhiteSpace(putEntitesStaff.Endofservice)
            //   && string.IsNullOrWhiteSpace(putEntitesStaff.Fieldofwork)
            //   && putEntitesStaff.Gender <= 0
              
            //   && string.IsNullOrWhiteSpace(putEntitesStaff.Location)
            //   && string.IsNullOrWhiteSpace(putEntitesStaff.Name)
            //   && string.IsNullOrWhiteSpace(putEntitesStaff.Qualification)
            //   && putEntitesStaff.School_id <= 0
            //   && string.IsNullOrWhiteSpace(putEntitesStaff.Telephone_number)
            //   && string.IsNullOrWhiteSpace(putEntitesStaff.Status)
            //    )
            //{
            //    return BadRequest("Your input is invalid");
            //}
            if (_iformat.InvalidFormat(putEntitesStaff.Email_address) == true)
            {
                return BadRequest("Your input for Email Address is in the Worng Format");
            }
            if (!DateTime.TryParse(putEntitesStaff.Endofservice.ToString(), out DateTime end_date))
            {
                return BadRequest("Your input for End of Service is in the Worng Format, Format:YYYY/MM/DD or YYYY-MM-DD");
            }
            if (_iformat.InvalidFormat1(putEntitesStaff.Fieldofwork_Id) == false)
            {
                return BadRequest("Your input for Field of Work is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(putEntitesStaff.Gender) == false)
            {
                return BadRequest("Your input for Gender is in the Worng Format");
            }
            
            if (_iformat.InvalidFormat(putEntitesStaff.Location) == true)
            {
                return BadRequest("Your input for Staff Location is in the Worng Format");
            }
            if (_iformat.InvalidFormat(putEntitesStaff.Name) == true)
            {
                return BadRequest("Your input for Staff Name is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(putEntitesStaff.Qualification_Id) == false)
            {
                return BadRequest("Your input for Qualification is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(putEntitesStaff.School_id) == false)
            {
                return BadRequest("Your input for School Id is in the Worng Format");
            }
            if (_iformat.InvalidFormat(putEntitesStaff.Telephone_number) == true)
            {
                return BadRequest("Your input for Telephone number is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(putEntitesStaff.Position_Id) == false)
            {
                return BadRequest("Your input for Staff is in the Worng Format");
            }
            //if (putEntitesStaff.Id <= 0)
            //{
            //    return BadRequest("Your input is invalid");
            //}
            if(_iformat.InvalidFormat1(putEntitesStaff.Id) == false)
            {
                return BadRequest("Your input for Staff Id is in the Worng Format");
            }

            var search = await _context.staff.FindAsync(putEntitesStaff.Id);
            if (search == null)
            {
                return BadRequest("Your querry does not exist");
            }
            var CheckIfSchoolId_Exist = await _context.schools.FirstOrDefaultAsync(s => s.id == putEntitesStaff.School_id);
            if (CheckIfSchoolId_Exist == null)
            {
                return BadRequest("School Id does not exist");
            }
            var CheckIfPositionId_Exist = await _context.position.FirstOrDefaultAsync(p => p.id == putEntitesStaff.Position_Id);
            if (CheckIfPositionId_Exist == null)
            {
                return BadRequest("Positon_Id does not exist");
            }
            var CheckIfFieldOf_WorkIdExist = await _context.fieldof_work.FirstOrDefaultAsync(f => f.id == putEntitesStaff.Fieldofwork_Id);
            if (CheckIfFieldOf_WorkIdExist == null)
            {
                return BadRequest("Your Field Of Work Id does not exist");
            }
            var CheckIfQualificationId_Exist = await _context.qualification.FirstOrDefaultAsync(q => q.id == putEntitesStaff.Qualification_Id);
            if (CheckIfQualificationId_Exist == null)
            {
                return BadRequest("Your Qualification Id does not exist");
            }
            search.date_of_hire = string.IsNullOrEmpty(putEntitesStaff.Dateofhire.ToString()) ? search.date_of_hire : putEntitesStaff.Dateofhire ;
            search.email_address = string.IsNullOrEmpty(putEntitesStaff.Email_address) ? search.email_address : putEntitesStaff.Email_address;
            search.end_of_service = string.IsNullOrEmpty(putEntitesStaff.Endofservice.ToString()) ? search.end_of_service  : putEntitesStaff.Endofservice;
            search.fieldof_work_id = string.IsNullOrEmpty(putEntitesStaff.Fieldofwork_Id.ToString()) ? search.fieldof_work_id : putEntitesStaff.Fieldofwork_Id;
            search.gender_id = string.IsNullOrEmpty(putEntitesStaff.Gender.ToString()) ? search.gender_id : putEntitesStaff.Gender;
            //search.id = putEntitesStaff.Id;
            search.location = string.IsNullOrEmpty(putEntitesStaff.Location) ? search.location : putEntitesStaff.Location; 
            search.name = string.IsNullOrEmpty(putEntitesStaff.Name) ? search.name : putEntitesStaff.Name.ToUpper();
            search.qualification_id = string.IsNullOrEmpty(putEntitesStaff.Qualification_Id.ToString()) ? search.qualification_id : putEntitesStaff.Qualification_Id;
            search.school_id = string.IsNullOrEmpty(putEntitesStaff.School_id.ToString()) ? search.school_id : putEntitesStaff.School_id;
            search.position_id = string.IsNullOrEmpty(putEntitesStaff.Position_Id.ToString()) ? search.position_id : putEntitesStaff.Position_Id; 
            search.telephone_number = string.IsNullOrEmpty(putEntitesStaff.Telephone_number) ? search.telephone_number : putEntitesStaff.Telephone_number;

            _context.Entry(search).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok("Updated Successfully");
        }

        // DELETE api/values/5
        [HttpDelete("DeleteById")]
        public async Task<ActionResult> DeleteSchool(DeleteEntitiesStaffById deleteEntitiesStaffById)
        {
            if (deleteEntitiesStaffById.Staff_id <= 0)
            {
                return BadRequest("Your input is invalid");
            }
            if (_iformat.InvalidFormat1(deleteEntitiesStaffById.Staff_id) == false)
            {
                return BadRequest("The Format of your input in valid");
            }
            var delete = await _context.staff.FindAsync(deleteEntitiesStaffById.Staff_id);
            if (delete == null)
            {
                return BadRequest("Your querry does not exist");
            }
            _context.staff.Remove(delete);
            await _context.SaveChangesAsync();
            return Ok("Staff is deleted successfully");
        }

        //[HttpDelete("BySearch")]
        //public async Task<ActionResult> DeleteBySearch(DeleteEntitiesStaffByName deleteEntitiesStaffByName)
        //{
        //    if (string.IsNullOrWhiteSpace(deleteEntitiesStaffByName.Staff_name))
        //    {
        //        return BadRequest("Your input is invalid");
        //    }
        //    if (_iformat.InvalidFormat(deleteEntitiesStaffByName.Staff_name) == true)
        //    {
        //        return BadRequest("The Format of your input in valid");
        //    }
        //    var delete = await _context.staff.Where(s => s.name.Contains(deleteEntitiesStaffByName.Staff_name.ToUpper())).ToListAsync();
        //    if (!delete.Any())
        //    {
        //        return BadRequest("Your querry does not exist");
        //    }

        //    _context.staff.RemoveRange(delete);
        //    await _context.SaveChangesAsync();

        //    return Ok(delete);
        //}
        [HttpGet("GetCurrent_Staff")]
        public async Task<ActionResult<staff>> GetCurrentStaff()
        {
            var indexing = await _context.staff.OrderByDescending(s => s.id).FirstOrDefaultAsync();
            var current_id = indexing == null ? 1 : indexing.id + 1;

            //return Ok(new { $ "This your current Staff Id:{current_id}" ,});
            return Ok(new
            {
                message = "This is your current id",
                id = current_id
            });
        }
    }
}

