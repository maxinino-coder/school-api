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
using School.Enum;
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
        [HttpGet("GetStudentsBySchoolId")]
        public async Task<ActionResult<List<students>>> GetBySchoolId(GetEntitiesSchoolById getFeesBySchoolId)
        {
            if (string.IsNullOrEmpty(getFeesBySchoolId.School_id.ToString()))
            {
                return BadRequest("Your School Id is empty");
            }
            if (_iformat.InvalidFormat1(getFeesBySchoolId.School_id) == false)
            {
                return BadRequest("Your input for Scchool Id is worng");
            }
            var search = await _context.students.Where(c => c.school_id == getFeesBySchoolId.School_id).ToListAsync();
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
        [HttpPost("Create_Student")]
        public async Task<ActionResult> PostStudent(PostEntitiesStudent postEntitiesStudent)
        {
            if (string.IsNullOrWhiteSpace(postEntitiesStudent.Dateofbirth.ToString())
                || string.IsNullOrWhiteSpace(postEntitiesStudent.Dayof_enrollment.ToString())
                || string.IsNullOrWhiteSpace(postEntitiesStudent.Class_Id.ToString())
                || postEntitiesStudent.Gender <= 0
                || string.IsNullOrWhiteSpace(postEntitiesStudent.Name)
                || postEntitiesStudent.School_id <= 0
                || string.IsNullOrWhiteSpace(postEntitiesStudent.Student_address)
                || string.IsNullOrWhiteSpace(postEntitiesStudent.Student_contant)
                )
            {
                return BadRequest("You didn't Fill are the fileds");
            }
            if (_iformat.InvalidFormat1(postEntitiesStudent.Gender) == false)
            {
                return BadRequest("Your input for Gender is in the Worng Format");
            }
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
                return BadRequest("Your input for End Of Enrolment is in the Worng Format, Format:YYYY/MM/DD or YYYY-MM-DD");
            }
            if (_iformat.InvalidFormat1(postEntitiesStudent.Class_Id) == false)
            {
                return BadRequest("Your input for Class Id is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(postEntitiesStudent.School_id) == false)
            {
                return BadRequest("Your input for School Id is in the Worng Format");
            }
            if (!DateTime.TryParse(postEntitiesStudent.Dateofbirth.ToString(), out DateTime result1))
            {
                return BadRequest("Invalid date of hire format!, Format:YYYY/MM/DD or YYYY-MM-DD");
            }
            if (!DateTime.TryParse(postEntitiesStudent.Dayof_enrollment.ToString(), out DateTime result2))
            {
                return BadRequest("Invalid date of hire format!, Format:YYYY/MM/DD or YYYY-MM-DD");
            }
            if (_iformat.InvalidFormat1(postEntitiesStudent.Class_Id) == false)
            {
                return BadRequest("Your format for Class Id is in the Worng Format ");
            }
            var CheckIfSchoolId_Exist = await _context.schools.FirstOrDefaultAsync(s => s.id == postEntitiesStudent.School_id);
            if (CheckIfSchoolId_Exist == null)
            {
                return BadRequest("School Id does not exist");
            }
            var CheckIfClassId_Exist = await _context.classes.FirstOrDefaultAsync(s => s.id == postEntitiesStudent.Class_Id &&
            s.school_id == postEntitiesStudent.School_id);
            if (CheckIfClassId_Exist == null)
            {
                return BadRequest("Class Id does not exist");
            }
            var PreventDuplicate = await _context.students.FirstOrDefaultAsync(f => f.school_id == postEntitiesStudent.School_id && f.name == postEntitiesStudent.Name.ToUpper()
        && f.date_of_birth == postEntitiesStudent.Dateofbirth && f.student_contact == postEntitiesStudent.Student_contant && f.student_address == postEntitiesStudent.Student_address);
            if (PreventDuplicate != null)
            {
                return BadRequest("The Student already exist");
            }
            var indexing = await _context.students.OrderByDescending(s => s.id).FirstOrDefaultAsync();

            int newId = (indexing != null ? indexing.id + 1 : 1);


            var newStudent = new students
            {
                date_of_birth = result1,
                dayof_enrolment = result2,
                endof_enrolment = postEntitiesStudent.endof_enrolment == default(DateTime) ? null : postEntitiesStudent.endof_enrolment,
                gender_id = postEntitiesStudent.Gender,
                id = newId,
                name = postEntitiesStudent.Name.ToUpper(),
                school_id = postEntitiesStudent.School_id,
                student_address = postEntitiesStudent.Student_address,
                student_contact = postEntitiesStudent.Student_contant,
                 class_id = postEntitiesStudent.Class_Id,
                   school_name = CheckIfSchoolId_Exist.name,
                    class_name = CheckIfClassId_Exist.name

            };

            await _context.students.AddAsync(newStudent);
            await _context.SaveChangesAsync();
            
            var newStudentClass = new studentclass
            {
                class_id = postEntitiesStudent.Class_Id,
                student_id = newStudent.id
            };
            await _context.studentclass.AddAsync(newStudentClass);
            await _context.SaveChangesAsync();
            return Ok(new {
                message ="Student is created successfully",
            StudentId = newStudent.id});
        }

        // PUT api/values/5
        [HttpPut("UpdateById")]
        public async Task<ActionResult> PutStudent(PutEntitiesStudent putEntitiesStudent)
        {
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
                return BadRequest("Your input for End Of Enrollment feild is in the Worng Format, Format:YYYY/MM/DD or YYYY-MM-DD");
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
            //search = string.IsNullOrEmpty(putEntitiesStudent.GradeId.ToString()) ? search.grade_id : putEntitiesStudent.GradeId;
            _context.Entry(search).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            if (!string.IsNullOrEmpty(putEntitiesStudent.Class_Id.ToString()))
            {
                var searchStudentClass = await _context.studentclass.FirstOrDefaultAsync(s => s.student_id == putEntitiesStudent.Id &&
            s.class_id == putEntitiesStudent.Class_Id);
                if (searchStudentClass == null)
                {
                    return BadRequest("Your Class Id Input does not exist");
                }
                else
                {
                    searchStudentClass.class_id = string.IsNullOrEmpty(putEntitiesStudent.Class_Id.ToString()) ? searchStudentClass.class_id : putEntitiesStudent.Class_Id;
                    searchStudentClass.student_id = string.IsNullOrEmpty(putEntitiesStudent.Id.ToString()) ? searchStudentClass.student_id : putEntitiesStudent.Id;
                }
                _context.Entry(searchStudentClass).State = EntityState.Modified;
                await _context.SaveChangesAsync();
            }
            
            return Ok("Updated Successfully");
        }

        // DELETE api/values/5
        [HttpDelete("DeleteById")]
        public async Task<ActionResult> DeleteById(DeleteEntitiesStudentById deleteEntitiesStudentById)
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
        }
    }
}

