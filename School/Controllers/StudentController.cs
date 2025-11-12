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
    public class StudentController : Controller
    {

        private readonly SchoolContext _context;
        public readonly IformatInput _iformat;
        public StudentController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;
        }
        // GET: api/values
        [HttpGet("Get_All")]
        public async Task<ActionResult<List<students>>> GetStudent()
        {
            return await _context.students.ToListAsync();
        }

        // GET api/values/5
        [HttpGet("GetById")]
        public async Task<ActionResult<List<students>>> GetStudentById(GetEntitiesStudentById getEntitiesStudentById)
        {
            if (getEntitiesStudentById.Student_id <= 0)
            {
                return BadRequest("Your input is invalid");
            }
            if (_iformat.InvalidFormat1(getEntitiesStudentById.Student_id) == false)
            {
                return BadRequest("Your input is in the correct Format");

            }
            var search = await _context.students.FindAsync(getEntitiesStudentById.Student_id);
            if (search == null)
            {
                return BadRequest("Your querry does not exist");
            }
            return Ok(search);
        }

        [HttpGet("GetBySearch")]
        public async Task<ActionResult<List<students>>> GetBySearch(GetEntitiesStudentByName getEntitiesStudentByName)
        {
            if (string.IsNullOrWhiteSpace(getEntitiesStudentByName.Student_name))
            {
                return BadRequest("Your input is invalid");
            }
            if (_iformat.InvalidFormat(getEntitiesStudentByName.Student_name) == true)
            {
                return BadRequest("Your input is in the correct Format");

            }
            var search = await _context.students.Where(s => s.name.Contains(getEntitiesStudentByName.Student_name.ToUpper())).ToListAsync();
            if (!search.Any())
            {
                return BadRequest("Your querry does not exist");
            }
            return Ok(search);
        }

        // POST api/values
        [HttpPost("Create_Student")]
        public async Task<ActionResult> PostStudent(PostEntitiesStudent postEntitiesStudent)
        {
            if (string.IsNullOrWhiteSpace(postEntitiesStudent.Dateofbirth.ToString())
                || string.IsNullOrWhiteSpace(postEntitiesStudent.Dayof_enrollment.ToString())
                //|| string.IsNullOrWhiteSpace(postEntitiesStudent.endof_enrolment)
                || postEntitiesStudent.Gender <= 0
                // && postEntitiesStudent.Gurdian_Id<=0
                || string.IsNullOrWhiteSpace(postEntitiesStudent.Name)
                || postEntitiesStudent.School_id <= 0
                || string.IsNullOrWhiteSpace(postEntitiesStudent.Student_address)
                || string.IsNullOrWhiteSpace(postEntitiesStudent.Student_contant)
                // && postEntitiesStudent.Student_id <=0
                )
            {
                return BadRequest("You didn't Fill are the fileds");
            }
            if (_iformat.InvalidFormat1(postEntitiesStudent.Gender) == false)
            {
                return BadRequest("Your input for Gender is in the Worng Format");
            }

            //if (_iformat.InvalidFormat1(postEntitiesStudent.Gurdian_Id) == false)
            //{
            //    return BadRequest("Your input for Gurdian Name is in the Worng Format");
            //}
            if (_iformat.InvalidFormat(postEntitiesStudent.Name) == true)
            {
                return BadRequest("Your input for Name is in the Worng Format");
            }

            if (_iformat.InvalidFormat(postEntitiesStudent.Student_address) == true)
            {
                return BadRequest("Your input for Student Address is in the Worng Format");
            }
            if (_iformat.InvalidFormat(postEntitiesStudent.Student_contant) == true)
            {
                return BadRequest("Your input for Student Contant is in the Worng Format");
            }
            if (!DateTime.TryParse(postEntitiesStudent.endof_enrolment.ToString(), out DateTime format))
            {
                return BadRequest("Your input for End Of Enrolment is in the Worng Format");
            }
            //if (_iformat.InvalidFormat1(postEntitiesStudent.Student_id) == false)
            //{
            //    return BadRequest("Your input for Student Id is in the Worng Format");
            //}
            if (_iformat.InvalidFormat1(postEntitiesStudent.School_id) == false)
            {
                return BadRequest("Your input for School Id is in the Worng Format");
            }
            if (!DateTime.TryParse(postEntitiesStudent.Dateofbirth.ToString(), out DateTime result1))
            {
                return BadRequest("Invalid date of hire format!");
            }


            if (!DateTime.TryParse(postEntitiesStudent.Dayof_enrollment.ToString(), out DateTime result2))
            {
                return BadRequest("Invalid date of hire format!");
            }



            var CheckIfSchoolId_Exist = await _context.schools.FirstOrDefaultAsync(s => s.id == postEntitiesStudent.School_id);
            if (CheckIfSchoolId_Exist == null)
            {
                return BadRequest("School Id does not exist");
            }
            var indexing = await _context.students.OrderByDescending(s => s.id).FirstOrDefaultAsync();

            int newId = (indexing != null ? indexing.id + 1 : 1);


            var newStudent = new students
            {
                date_of_birth = result1,
                dayof_enrolment = result2,
                endof_enrolment = string.IsNullOrEmpty(postEntitiesStudent.endof_enrolment.ToString()) ? null : format,
                gender_id = postEntitiesStudent.Gender,
                id = newId,
                name = postEntitiesStudent.Name.ToUpper(),
                school_id = postEntitiesStudent.School_id,
                student_address = postEntitiesStudent.Student_address,
                student_contact = postEntitiesStudent.Student_contant,

            };

            await _context.students.AddAsync(newStudent);
            //var newstudentgurdians = new studentgurdians
            //{

            //    gurdain_id = postEntitiesStudent.Gurdian_Id,
            //    student_id = postEntitiesStudent.Student_id
            //};
            // await _context.studentgurdians.AddAsync(newstudentgurdians);
            await _context.SaveChangesAsync();

            if (string.IsNullOrEmpty(postEntitiesStudent.Class_Id.ToString()))
            {
                foreach (int Class in postEntitiesStudent.Class_Id)
                {
                    var NewSubjectStudent = new subjectstudent
                    {
                        student_id = newStudent.id,
                        subject_id = null
                    };
                }
            }

            else
            {
                foreach (int Class in postEntitiesStudent.Class_Id)
                {

                    if (_iformat.InvalidFormat1(Class) == false)
                    {
                        return BadRequest("Your format for Subject Id is in the Worng Format ");
                    }

                    var CheckIfClassId_Exist = await _context.classes.FirstOrDefaultAsync(s => s.id == Class);
                    if (CheckIfClassId_Exist == null)
                    {
                        return BadRequest("Class Id does not exist");
                    }
                    var NewSubjectStudent = new subjectstudent
                    {
                        student_id = newStudent.id,
                        subject_id = Class
                    };
                    await _context.subjectstudent.AddAsync(NewSubjectStudent);


                    await _context.SaveChangesAsync();

                }
            }
            return Ok("Student is created successfully");

        }

        // PUT api/values/5
        [HttpPut("UpdateById")]
        public async Task<ActionResult> PutStudent(PutEntitiesStudent putEntitiesStudent)
        {
            //    if (putEntitiesStudent.Dateofbirth == null
            //        && putEntitiesStudent.Dayof_enrollment ==null
            //        && string.IsNullOrWhiteSpace(putEntitiesStudent.endof_enrolment)
            //        && putEntitiesStudent.Gender <= 0
            //        && putEntitiesStudent.Gurdian_Id <= 0
            //        && string.IsNullOrWhiteSpace(putEntitiesStudent.Name)
            //        && putEntitiesStudent.School_id<=0
            //        && string.IsNullOrWhiteSpace(putEntitiesStudent.Student_address)
            //        && string.IsNullOrWhiteSpace(putEntitiesStudent.Student_contant)

            //        )
            //    {
            //        return BadRequest("Your input is invalid");
            //    }
            if (_iformat.InvalidFormat1(putEntitiesStudent.Gender) == false)
            {
                return BadRequest("Your input for Gender is in the Worng Format");
            }

            if (_iformat.InvalidFormat1(putEntitiesStudent.Gurdian_Id) == false)
            {
                return BadRequest("Your input for Gurdian Name is in the Worng Format");
            }
            if (_iformat.InvalidFormat(putEntitiesStudent.Name) == true)
            {
                return BadRequest("Your input for Name is in the Worng Format");
            }

            if (_iformat.InvalidFormat(putEntitiesStudent.Student_address) == true)
            {
                return BadRequest("Your input for Student Address is in the Worng Format");
            }
            if (!DateTime.TryParse(putEntitiesStudent.endof_enrolment.ToString(), out DateTime result))
            {
                return BadRequest("Your input for End Of Enrollment feild is in the Worng Format");
            }
            if (_iformat.InvalidFormat(putEntitiesStudent.Student_contant) == true)
            {
                return BadRequest("Your input for Student Contant is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(putEntitiesStudent.School_id) == false)
            {
                return BadRequest("Your input for School Id is in the Worng Format");
            }
            var search = await _context.students.FindAsync(putEntitiesStudent.Id);
            if (search == null)
            {
                return BadRequest("Your querry does not exist");
            }
            search.date_of_birth = string.IsNullOrEmpty(putEntitiesStudent.Dateofbirth.ToString()) ? search.date_of_birth : putEntitiesStudent.Dateofbirth;
            search.dayof_enrolment = string.IsNullOrEmpty(putEntitiesStudent.Dayof_enrollment.ToString()) ? search.dayof_enrolment : putEntitiesStudent.Dayof_enrollment;
            search.endof_enrolment = string.IsNullOrEmpty(putEntitiesStudent.endof_enrolment.ToString()) ? search.endof_enrolment : result;
            search.gender_id = string.IsNullOrEmpty(putEntitiesStudent.Gender.ToString()) ? search.gender_id : putEntitiesStudent.Gender;
            search.name = string.IsNullOrEmpty(putEntitiesStudent.Name) ? search.name : putEntitiesStudent.Name.ToUpper();
            search.student_address = string.IsNullOrEmpty(putEntitiesStudent.Student_address) ? search.student_address : putEntitiesStudent.Student_address;
            search.student_contact = string.IsNullOrEmpty(putEntitiesStudent.Student_contant) ? search.student_contact : putEntitiesStudent.Student_contant;
            search.school_id = string.IsNullOrEmpty(putEntitiesStudent.School_id.ToString()) ? search.school_id : putEntitiesStudent.School_id;
            _context.Entry(search).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            if (putEntitiesStudent.Class_Id != null && putEntitiesStudent.Class_Id.Any())
            {
                //if (string.IsNullOrEmpty(putEntitiesStudent.Class_Id.ToString()))
                //{

                //}
                //else
                //{

                foreach (int Subject in putEntitiesStudent.Class_Id)
                {
                    var CheckIfSubjectId_Exist = await _context.subjects.FindAsync(Subject);
                    if (CheckIfSubjectId_Exist == null)
                    {
                        return BadRequest("Class Id does not exist");
                    }
                    else
                    {
                        var FindStudent_Subject = await _context.studentclass.FirstOrDefaultAsync(s => s.student_id == putEntitiesStudent.Id);
                        if (FindStudent_Subject == null)
                        {

                        }
                        else
                        {
                            FindStudent_Subject.student_id = putEntitiesStudent.Id;
                            FindStudent_Subject.class_id = Subject;
                        }

                    }

                    //}
                }


            }
            return Ok("Updated Successfully");
        }

        // DELETE api/values/5
        [HttpDelete("DeleteById")]
        public async Task<ActionResult> Delete(DeleteEntitiesStudentById deleteEntitiesStudentById)
        {
            if (deleteEntitiesStudentById.Student_id <= 0)
            {
                return BadRequest("Your input is invalid");
            }
            if (_iformat.InvalidFormat1(deleteEntitiesStudentById.Student_id) == false)
            {
                return BadRequest("The Format of your input in valid");
            }
            var delete = await _context.students.FindAsync(deleteEntitiesStudentById.Student_id);
            if (delete == null)
            {
                return BadRequest("Your querry does not exist");
            }
            _context.students.Remove(delete);
            await _context.SaveChangesAsync();


            var Delete_Student_Class = await _context.studentclass.FirstOrDefaultAsync(d => d.student_id == deleteEntitiesStudentById.Student_id);
            if (Delete_Student_Class != null)
            {
                _context.studentclass.Remove(Delete_Student_Class);
            }

            return Ok("School is deleted successfully");


            //[HttpDelete("BySearch")]
            //public async Task<ActionResult> DeleteBySearch(DeleteEntitiesStudentName deleteEntitiesStudentName)
            //{
            //    if (string.IsNullOrWhiteSpace(deleteEntitiesStudentName.Student_name))
            //    {
            //        return BadRequest("Your input is invalid");
            //    }
            //    if (_iformat.InvalidFormat(deleteEntitiesStudentName.Student_name) == true)
            //    {
            //        return BadRequest("The Format of your input in valid");
            //    }
            //    var delete = await _context.students.Where(s => s.name.Contains(deleteEntitiesStudentName.Student_name.ToUpper())).ToListAsync();
            //    if (!delete.Any())
            //    {
            //        return BadRequest("Your querry does not exist");
            //    }

            //    _context.students.RemoveRange(delete);
            //    await _context.SaveChangesAsync();

            //    return Ok(delete);
            //}

        }
    }
}

