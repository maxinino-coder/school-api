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
    public class GurdianController : Controller
    {
        private readonly SchoolContext _context;
        public readonly IformatInput _iformat;
        public GurdianController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;
        }
        // GET: api/values
        [HttpGet("Get_All")]
        public async Task<ActionResult<List<guardians>>> GetGurdian()
        {
            return await _context.guardians.ToListAsync();
        }
        // GET api/values/5
        [HttpGet("GetById")]
        public async Task<ActionResult<List<guardians>>> GetGurdianById(GetEntitiesGuardianById getEntitiesGuardianById)
        {
            if (getEntitiesGuardianById.Guardian_id <= 0)
            {
                return BadRequest("Your querry is empty");
            }
            if (_iformat.InvalidFormat1(getEntitiesGuardianById.Guardian_id)==false)
            {
                return BadRequest("The Format of your input is invalid");
            }
            var result = await _context.guardians.FindAsync(getEntitiesGuardianById.Guardian_id);
            if (result == null)
            {
                return BadRequest("Your querry dosen't exist in the database");
            }
            else
            {
                return Ok(result);
            }

        }
        [HttpGet("GetGurdianBySearch")]
        public async Task<ActionResult<List<guardians>>> GetGurdianBysearch(GetEntitiesGuardianBySearch getEntitiesGuardianBySearch)
        {
            if (string.IsNullOrWhiteSpace(getEntitiesGuardianBySearch.Guardian_name))
            {
                return BadRequest("You did not enter anything");
            }
            if (_iformat.InvalidFormat(getEntitiesGuardianBySearch.Guardian_name) == true)
            {
                return BadRequest("Your input is not is the correct format");
            }
            try
            {
                var search = await _context.guardians.Where(g => g.name.Contains(getEntitiesGuardianBySearch.Guardian_name)).ToListAsync();
                if (!search.Any())
                {
                    return BadRequest("Your querry is invalid");
                }
                return Ok(search);
            }
            catch (EmptyField)
            {
                throw new EmptyField("You didn't fill all the fields");
            }

        }
        [HttpGet("GetGuardianBySchoolId")]
        public async Task<ActionResult<List<guardians>>> GetBySchoolId(GetEntitiesSchoolById getFeesBySchoolId)
        {
            if (string.IsNullOrEmpty(getFeesBySchoolId.School_id.ToString()))
            {
                return BadRequest("Your School Id is empty");
            }
            if (_iformat.InvalidFormat1(getFeesBySchoolId.School_id) == false)
            {
                return BadRequest("Your input for Scchool Id is worng");
            }
            var search = await _context.guardians.Where(c => c.school_id == getFeesBySchoolId.School_id).ToListAsync();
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
        [HttpPost("CreateGurdian")]
        public async Task<ActionResult> PostGurdian(PostEntitiesGuardian postEntitiesGuardian)
        {
            if (string.IsNullOrWhiteSpace(postEntitiesGuardian.Address)
                || string.IsNullOrWhiteSpace(postEntitiesGuardian.Email_address)
               // && postEntitiesGurdian.Gurdian_id <= 0
                || postEntitiesGuardian.Gender <= 0
                || string.IsNullOrWhiteSpace(postEntitiesGuardian.Guardian_contant)
                || string.IsNullOrWhiteSpace(postEntitiesGuardian.Name)
                || string.IsNullOrWhiteSpace(postEntitiesGuardian.Occupation)
                //&& postEntitiesGurdian.Student_id <= 0
                && postEntitiesGuardian.School_id <= 0)
            {
                return BadRequest("Fill all the provided fields");
            }
            if (_iformat.InvalidFormat(postEntitiesGuardian.Address)==true)
            {
                return BadRequest("Your input for Address is in the Worng Format");
            }
            if (_iformat.InvalidFormat(postEntitiesGuardian.Email_address)==true)
            {
                return BadRequest("Your input for Email Address is in the Worng Format");
            }
            //if (_iformat.InvalidFormat1(postEntitiesGurdian.Gurdian_id)==false)
            //{
            //    return BadRequest("Your format for Gurdian Id is in the Worng Format");
            //}
            if (_iformat.InvalidFormat1(postEntitiesGuardian.Gender)==false)
            {
                return BadRequest("Your input for Gender is in the Worng Format");
            }
            if (_iformat.InvalidFormat(postEntitiesGuardian.Guardian_contant)==true)
            {
                return BadRequest("Your format for Gurdian contant is in the Worng Format ");
            }
            if (_iformat.InvalidFormat(postEntitiesGuardian.Name)==true)
            {
                return BadRequest("Your input for Name is in the Worng Format");
            }
            if (_iformat.InvalidFormat(postEntitiesGuardian.Occupation)==true)
            {
                return BadRequest("Your input for Occupation is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(postEntitiesGuardian.School_id)==false)
            {
                return BadRequest("Your input for School Id is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(postEntitiesGuardian.School_id)==false)
            {
                return BadRequest("Your input for Address is in the Worng Format");
            }
            var CheckIfSchoolId_Exist = await _context.schools.FirstOrDefaultAsync(s => s.id == postEntitiesGuardian.School_id);
            if (CheckIfSchoolId_Exist == null)
            {
                return BadRequest("Subject Id does not exist");
            }
            var PreventDuplicate = await _context.guardians.FirstOrDefaultAsync(f => f.guardian_contact == postEntitiesGuardian.Guardian_contant && f.school_id == postEntitiesGuardian.School_id
            && f.email_address == postEntitiesGuardian.Email_address && f.address == postEntitiesGuardian.Address);
            if (PreventDuplicate != null)
            {
                return BadRequest("The Guardian already exist");
            }
            var indexing = await _context.guardians.OrderByDescending(s => s.guardian_id).FirstOrDefaultAsync();
            int newId = (indexing != null ? indexing.guardian_id + 1 : 1);


            var newGurdian = new guardians
            {
                address = postEntitiesGuardian.Address,
                email_address = postEntitiesGuardian.Email_address,
                gender_id = postEntitiesGuardian.Gender,
                guardian_contact = postEntitiesGuardian.Guardian_contant,
                guardian_id = newId,
                name = postEntitiesGuardian.Name.ToUpper(),
                occupation = postEntitiesGuardian.Occupation,
                //student_id = postEntitiesGurdian.Student_id,
                school_id = postEntitiesGuardian.School_id
            };

            await _context.guardians.AddAsync(newGurdian);
            //var newSchoolGurdian = new schoolguardian
            //{
            //    guardian_id = newGurdian.guardian_id,
            //    school_id = postEntitiesGuardian.School_id
            //};
            //await _context.schoolguardian.AddAsync(newSchoolGurdian);
            foreach(int student in postEntitiesGuardian.Student_id)
            {
                var CheckIfStudentId_Exist = await _context.students.FirstOrDefaultAsync(s => s.id == student);
                if (CheckIfSchoolId_Exist == null)
                {
                    return BadRequest("Student Id does not exist");
                }
                var newStudentGurdian = new studentguardians
                {
                    // school_id = postEntitiesGurdian.School_id,
                    guardian_id = newGurdian.guardian_id,
                    student_id = student
                };
                await _context.studentguardians.AddAsync(newStudentGurdian);
                await _context.SaveChangesAsync();
            }
            await _context.SaveChangesAsync();
            return Ok("Gurdian is created succeefully");

        }

        // PUT api/values/5
        [HttpPut("UpdateById")]
        public async Task<ActionResult> PutGurdian(PutEntitiesGuardian putEntitiesGuardian)
        {
            
            if (putEntitiesGuardian.Guardian_id <= 0)
            {
                return BadRequest("Your Gurdian Id input is not valid");
            }

            var search = await _context.guardians.FindAsync(putEntitiesGuardian.Guardian_id);
            if (search == null)
            {
                return BadRequest("Your querry does not exist");
            }
            else
            {
                //if (string.IsNullOrEmpty(putEntitiesGuardian.Address))
                //{
                //    return BadRequest("You didn't enter Address");
                //}
                if (_iformat.InvalidFormat(putEntitiesGuardian.Address) == true)
                {
                    return BadRequest("Address is not in the correct Format");
                }
               


                //if (string.IsNullOrEmpty(putEntitiesGuardian.Email_address))
                //{
                //    return BadRequest("You didn't enter Email address");
                //}
                if (_iformat.InvalidFormat(putEntitiesGuardian.Email_address) == true)
                {
                    return BadRequest("Email Address is not in the correct Format");
                }
                

                //if (putEntitiesGuardian.Gender <= 0)
                //{
                //    return BadRequest("You didn't enter a valid Gender Id");
                //}
                if (_iformat.InvalidFormat1(putEntitiesGuardian.Gender) == false)
                {
                    return BadRequest("Gender is not in the correct Format");
                }
                
                //if (string.IsNullOrWhiteSpace(putEntitiesGuardian.Guardian_contant))
                //{
                //    return BadRequest("You didn't enter  a valid Gurdian contact");
                //}
                if (_iformat.InvalidFormat(putEntitiesGuardian.Guardian_contant) == true)
                {
                    return BadRequest("Gurdain Contact is not in the correct Format");
                }
               
                //if (string.IsNullOrWhiteSpace(putEntitiesGuardian.Name))
                //{
                //    return BadRequest("You didn't enter a valid  Name");
                //}
                if (_iformat.InvalidFormat(putEntitiesGuardian.Name) == true)
                {
                    return BadRequest("Name is not in the correct Format");
                }               
                //if (string.IsNullOrEmpty(putEntitiesGuardian.Occupation))
                //{
                //    return BadRequest("You didn't enter Occupation");
                //}
                if (_iformat.InvalidFormat(putEntitiesGuardian.Occupation) == true)
                {
                    return BadRequest("Address is not in the correct Format");
                }
                
                
                search.address = string.IsNullOrEmpty(putEntitiesGuardian.Address) ? search.address : putEntitiesGuardian.Address;
                search.email_address = string.IsNullOrEmpty(putEntitiesGuardian.Email_address) ? search.email_address : putEntitiesGuardian.Email_address;
                search.gender_id = string.IsNullOrEmpty(putEntitiesGuardian.Gender.ToString()) ? search.gender_id :putEntitiesGuardian.Gender ;
                search.guardian_contact = string.IsNullOrEmpty(putEntitiesGuardian.Guardian_contant) ? search.guardian_contact : putEntitiesGuardian.Guardian_contant;
                search.name = string.IsNullOrEmpty(putEntitiesGuardian.Name) ? search.name : putEntitiesGuardian.Name.ToUpper();
                search.occupation = string.IsNullOrEmpty(putEntitiesGuardian.Occupation) ? search.occupation  : putEntitiesGuardian.Occupation;
                if (putEntitiesGuardian.Student_id != null && putEntitiesGuardian.Student_id.Any())
                {
                    foreach (int student in putEntitiesGuardian.Student_id)
                    {
                        if (string.IsNullOrEmpty(student.ToString()))
                        {

                        }
                        else
                        {
                            if (_iformat.InvalidFormat1(student) == false)
                            {
                                return BadRequest("Student Id is not in the correct Format");
                            }
                            var CheckIf_StudentExist = await _context.students.FirstOrDefaultAsync(s => s.id == putEntitiesGuardian.School_id);
                            if (string.IsNullOrEmpty(putEntitiesGuardian.School_id.ToString()))
                            {

                            }
                            else
                            {
                                var FindSchool_Guatdian = await _context.studentguardians.FirstOrDefaultAsync(s => s.guardian_id == putEntitiesGuardian.Guardian_id);
                                if (FindSchool_Guatdian != null)
                                {
                                    FindSchool_Guatdian.guardian_id = search.guardian_id;
                                    FindSchool_Guatdian.student_id = student;
                                }
                                else
                                {
                                    return BadRequest("Student Id does not exist");
                                }
                            }


                            //await _context.SaveChangesAsync();
                        }
                        //await _context.SaveChangesAsync();
                    }
                }
                   

                await _context.SaveChangesAsync();
                //var CheckIf_SchoolExist = await _context.schools.FindAsync(putEntitiesGuardian.School_id);
                //if (CheckIf_SchoolExist == null)
                //{

                //}
                //else
                //{
                //    var FindStudent_Guatdian = await _context.schoolguardian.FirstOrDefaultAsync(s => s.guardian_id == putEntitiesGuardian.Guardian_id);
                //    if (FindStudent_Guatdian != null)
                //    {
                //        FindStudent_Guatdian.guardian_id = search.guardian_id;
                //        FindStudent_Guatdian.school_id = string.IsNullOrEmpty(putEntitiesGuardian.School_id.ToString()) ? FindStudent_Guatdian.school_id : putEntitiesGuardian.School_id;
                //    }
                //    await _context.SaveChangesAsync();
                //}
                
                //_context.Entry(search).State = EntityState.Modified;
                
                await _context.SaveChangesAsync();
                return Ok("Gurdian updated successfully");
            }
        }

        // DELETE api/values/5
        [HttpDelete("ById")]
        public async Task<ActionResult> DeleteGurdianById(DeleteEntitiesGuardianById deleteEntitiesGurdianById)
        {
            if (deleteEntitiesGurdianById.Guardian_id <= 0)
            {
                return BadRequest("Your input not valid");
            }
            if (_iformat.InvalidFormat1(deleteEntitiesGurdianById.Guardian_id)==false)
            {
                return BadRequest("Your input not in the correct format");
            }
            var delete_Gurdian = await _context.guardians.FindAsync(deleteEntitiesGurdianById.Guardian_id);
            if (delete_Gurdian == null)
            {
                return BadRequest("Your Id does not exist");
            }
            _context.guardians.Remove(delete_Gurdian);
           // await _context.SaveChangesAsync();

            //var delete_Schoolguardian= await _context.schoolguardian.FirstOrDefaultAsync(d=>d.guardian_id==deleteEntitiesGurdianById.Guardian_id);
            //if(delete_Schoolguardian != null)
            //{
            //    _context.schoolguardian.Remove(delete_Schoolguardian);
            //}
           // _context.schoolguardian.Remove(delete_Schoolguardian);
           // await _context.SaveChangesAsync();

            var delete_Studentguardian = await _context.studentguardians.FirstOrDefaultAsync(d=>d.guardian_id==deleteEntitiesGurdianById.Guardian_id);
            if(delete_Studentguardian != null)
            {
                _context.studentguardians.Remove(delete_Studentguardian);
            }
            

            await _context.SaveChangesAsync();
            return Ok("Gurdian Deleted Successfull");
        }

        //[HttpDelete("ByName")]
        //public async Task<ActionResult> DeleteGurdianByName(DeleteEntitiesGuardianByName deleteEntitiesGuardianByName)
        //{
        //    if (string.IsNullOrEmpty(deleteEntitiesGuardianByName.Guardian_Name))
        //    {
        //        return BadRequest("Your input not valid");
        //    }
        //    if (_iformat.InvalidFormat(deleteEntitiesGuardianByName.Guardian_Name) == true)
        //    {
        //        return BadRequest("Your input not in the correct format");
        //    }
        //    var delete = await _context.guardians.Where(g => g.name.Contains(deleteEntitiesGuardianByName.Guardian_Name)).ToListAsync();
        //    if (!delete.Any())
        //    {
        //        return BadRequest("Your querry does not exist");
        //    }
        //     _context.guardians.RemoveRange(delete);
        //    await _context.SaveChangesAsync();
        //    return Ok("Gurdian is successfully deleted");


        //}
        



    }
}

