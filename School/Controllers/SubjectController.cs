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
    public class SubjectController : Controller
    {
        private readonly SchoolContext _context;
        public readonly IformatInput _iformat;
        public SubjectController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;
        }
        // GET: api/values
        [HttpGet("Get_All")]
        public async Task<ActionResult<List<subjects>>> GetById()
        {
            return await _context.subjects.ToListAsync();
        }

        // GET api/values/5
        [HttpGet("GetById")]
        public async Task<ActionResult<List<subjects>>> GetById(GetEntitiesSubjectById getEntitiesSubjectById)
        {
            if (getEntitiesSubjectById.Subject_id <= 0)
            {
                return BadRequest("Your input is invalid");
            }
            if (_iformat.InvalidFormat1(getEntitiesSubjectById.Subject_id) == false)
            {
                return BadRequest("Your input is in the correct Format");

            }
            var search = await _context.subjects.FindAsync(getEntitiesSubjectById.Subject_id);
            if (search == null)
            {
                return BadRequest("Your querry does not exist");
            }
            return Ok(search);
        }

        [HttpGet("GetBySearch")]
        public async Task<ActionResult<List<students>>> GetBySearch(GetEntitiesSubjectBySearch getEntitiesSubjectBySearch)
        {
            if (string.IsNullOrWhiteSpace(getEntitiesSubjectBySearch.Subject_name))
            {
                return BadRequest("Your input is invalid");
            }
            if (_iformat.InvalidFormat(getEntitiesSubjectBySearch.Subject_name) == true)
            {
                return BadRequest("Your input is in the correct Format");

            }
            var search = await _context.students.Where(s => s.name.Contains(getEntitiesSubjectBySearch.Subject_name.ToUpper())).ToListAsync();
            if (!search.Any())
            {
                return BadRequest("Your querry does not exist");
            }
            else
            {
                return Ok(search);
            }
            
        }

        // POST api/values
        [HttpPost("Create_Subject")]
        public async Task<ActionResult<List<subjects>>> PostSubject(PostEntitiesSubject postEntitiesSubject)
        {
            if (postEntitiesSubject.Credit_hours <= 0
                || string.IsNullOrEmpty(postEntitiesSubject.Name)
                || postEntitiesSubject.Subject_code <= 0
                // &&  postEntitiesSubject.Subject_id<=0
                || postEntitiesSubject.School_Id <= 0
                )
            {
                return BadRequest("Your input is invalid");
            }
            if (_iformat.InvalidFormat1(postEntitiesSubject.Credit_hours) == false)
            {
                return BadRequest("Your input for Cerdit Hours is in the Worng Format");
            }
            if (_iformat.InvalidFormat(postEntitiesSubject.Name) == true)
            {
                return BadRequest("Your input for Name is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(postEntitiesSubject.Subject_code) == false)
            {
                return BadRequest("Your input for Subject Code is in the Worng Format");
            }
            //if (_iformat.InvalidFormat1(postEntitiesSubject.Subject_id) == false)
            //{
            //    return BadRequest("Your input for Subject Id is in the Worng Format");
            //}

            if (_iformat.InvalidFormat1(postEntitiesSubject.School_Id) == false)
            {
                return BadRequest("Your input for School Id is in the Worng Format");
            }
            var PreventDuplicate = await _context.subjects.FirstOrDefaultAsync(f => f.name == postEntitiesSubject.Name.ToUpper()
        && f.school_id == postEntitiesSubject.School_Id);
            if (PreventDuplicate != null)
            {
                return BadRequest("The Subject already exist");
            }
            var indexing = await _context.subjects.OrderByDescending(s => s.id).FirstOrDefaultAsync();
            int newId = indexing != null ? indexing.id + 1 : 1;
            var newsubject = new subjects
            {
                credit_hours = postEntitiesSubject.Credit_hours,
                id = newId,
                name = postEntitiesSubject.Name.ToUpper(),
                subject_code = postEntitiesSubject.Subject_code,
                 school_id = postEntitiesSubject.School_Id
            };

            await _context.subjects.AddAsync(newsubject);
            await _context.SaveChangesAsync();

            
            
            if (string.IsNullOrEmpty(postEntitiesSubject.Teacher_Id.ToString()))
            {
                foreach (int teacher in postEntitiesSubject.Teacher_Id)
                {

                    var newsubject_Teacher = new subject_teacher
                    {

                        subject_id = newsubject.id,
                        teacher_id = null,
                    };
                }
            }
            else
            {
               // var subjectTeachers = new List<subject_teacher>();
                foreach (int teacher in postEntitiesSubject.Teacher_Id)
                {

                    if (_iformat.InvalidFormat1(teacher) == false)
                    {
                        return BadRequest("Your input for Teacher Id is in the Worng Format");
                    }
                    var CheckIfFieldOf_WorkIdExist = await _context.fieldof_work.FirstOrDefaultAsync(f => f.id == teacher);
                    if (CheckIfFieldOf_WorkIdExist == null)
                    {
                        return BadRequest("Your Teacher Id does not exist");
                    }
                    var find_id = _context.subject_teacher.OrderByDescending(s => s.id).FirstOrDefaultAsync();
                    int auto_increment =  find_id == null ? 1 : find_id.Id + 1;
                    var newsubject_Teacher = new subject_teacher
                    {

                        id = auto_increment,
                        subject_id = newsubject.id,
                        teacher_id = teacher,
                    };
                  
                    await _context.subject_teacher.AddAsync(newsubject_Teacher);
                }
               
                await _context.SaveChangesAsync();
            }
            var CheckIfSchoolId_Exist = await _context.schools.FirstOrDefaultAsync(s => s.id == postEntitiesSubject.School_Id);
            if (CheckIfSchoolId_Exist == null)
            {
                return BadRequest("School  Id does not exist");
            }
            var newsubjectschool = new subjectschool
            {
                 school_id = postEntitiesSubject.School_Id,
                  subject_id = newsubject.id
            };
            await _context.subjectschool.AddAsync(newsubjectschool);
            await _context.SaveChangesAsync();

            var CheckIfClassId_Exist = await _context.classes.AnyAsync(c => c.id == postEntitiesSubject.ClassId);
            if (!CheckIfClassId_Exist)
            {
                return BadRequest("Class  Id does not exist");

            }
            var newStudentClass = new studentclass
            {
                class_id = postEntitiesSubject.ClassId,
                student_id = newsubject.id
            };
            await _context.subjectschool.AddAsync(newsubjectschool);
            await _context.SaveChangesAsync();
            return Ok("Subject Created Succcessfully");
        }
        [HttpGet("GetSubjectsBySchoolId")]
        public async Task<ActionResult<List<subjects>>> GetBySchoolId(GetEntitiesSchoolById getFeesBySchoolId)
        {
            if (string.IsNullOrEmpty(getFeesBySchoolId.School_id.ToString()))
            {
                return BadRequest("Your School Id is empty");
            }
            if (_iformat.InvalidFormat1(getFeesBySchoolId.School_id) == false)
            {
                return BadRequest("Your input for Scchool Id is worng");
            }
            var search = await _context.subjects.Where(c => c.school_id == getFeesBySchoolId.School_id).ToListAsync();
            if (search == null)
            {
                return BadRequest("There is no Class");
            }
            else
            {
                return Ok(search);
            }
        }
        // PUT api/values/5
        [HttpPut("ById")]
        public async Task<ActionResult> PutSubject( PutEntitiesSubject putEntitiesSubject)
        {
            if(putEntitiesSubject.Id <= 0)  
            {
                return BadRequest("Your input for the Id is invalid");
            }
            if (_iformat.InvalidFormat1(putEntitiesSubject.Id) == false)
            {
                return BadRequest("Your input for Subject Id is in the Worng Format");
            }

            var search = await _context.subjects.FindAsync(putEntitiesSubject.Id);
            if(search == null)
            {
                return BadRequest("Your Subject Id does not exist does not exist");
            }
            if (_iformat.InvalidFormat1(putEntitiesSubject.Credit_hours) == false)
            {
                return BadRequest("Your input for Cerdit Hours is in the Worng Format");
            }
            if (_iformat.InvalidFormat(putEntitiesSubject.Name) == true)
            {
                return BadRequest("Your input for Name is in the Worng Format");
            }
            if (_iformat.InvalidFormat1(putEntitiesSubject.Subject_code) == false)
            {
                return BadRequest("Your input for Subject Code is in the Worng Format");
            }
            //if (_iformat.InvalidFormat1(putEntitiesSubject.Teacher_Id) == false)
            //{
            //    return BadRequest("Your input for Subject Code is in the Worng Format");
            //}
            if (_iformat.InvalidFormat1(putEntitiesSubject.School_id) == false)
            {
                return BadRequest("Your input for Subject Code is in the Worng Format");
            }
            search.credit_hours = string.IsNullOrEmpty(putEntitiesSubject.Credit_hours.ToString()) ? search.credit_hours : putEntitiesSubject.Credit_hours;
            search.name = string.IsNullOrEmpty(putEntitiesSubject.Name.ToString()) ? search.name : putEntitiesSubject.Name.ToUpper();
            search.subject_code = string.IsNullOrEmpty(putEntitiesSubject.Subject_code.ToString()) ? search.subject_code : putEntitiesSubject.Subject_code;

            //search2.teacher_id = putEntitiesSubject.Teacher_Id;
            //search3.school_id = putEntitiesSubject.School_id;
            if(putEntitiesSubject.Teacher_Id!=null && putEntitiesSubject.Teacher_Id.Any())
            {
                var subject_Teacher = await _context.subject_teacher.FirstOrDefaultAsync(s => s.subject_id == putEntitiesSubject.Id);
                if (subject_Teacher != null)
                {
                    foreach (int teacher in putEntitiesSubject.Teacher_Id)
                    {
                        if (string.IsNullOrEmpty(teacher.ToString()))
                        {

                        }
                        else
                        {
                            if (_iformat.InvalidFormat1(teacher) == false)
                            {
                                return BadRequest("Your input for Teacher Id is in the Worng Format");
                            }
                            var CheckIfFieldOf_WorkIdExist = await _context.fieldof_work.FirstOrDefaultAsync(f => f.id == teacher);
                            if (CheckIfFieldOf_WorkIdExist == null)
                            {
                                return BadRequest("Your Field Of Work Id does not exist");
                            }
                            subject_Teacher.subject_id = search.id;
                            subject_Teacher.teacher_id = teacher;
                            await _context.SaveChangesAsync();
                        }

                    }
                }
            }
           
            var subject_School = await _context.subjectschool.FirstOrDefaultAsync(s => s.subject_id == putEntitiesSubject.Id);

            if (subject_School != null)
            {
                
                subject_School.school_id = search.id;
                subject_School.subject_id = string.IsNullOrEmpty(putEntitiesSubject.Id.ToString()) ? subject_School.subject_id : putEntitiesSubject.Id;
            }
            _context.subjectschool.Entry(subject_School).State = EntityState.Modified; 
            await _context.SaveChangesAsync();

            var searchSubjectClass = await _context.subjectclass.FirstOrDefaultAsync(s => s.class_id == putEntitiesSubject.ClassId);

            searchSubjectClass.subject_id = string.IsNullOrEmpty(putEntitiesSubject.School_id.ToString()) ? searchSubjectClass.subject_id  : putEntitiesSubject.School_id;
            _context.Entry(search).State = EntityState.Modified;
            await _context.SaveChangesAsync();
            return Ok("Updated Successfully");
            
        }

        // DELETE api/values/5
        [HttpDelete("DeleteById")]
        public async Task<ActionResult>  DeleteById(DeleteEntitiesSubjectById deleteEntitiesSubjectById)
        {
            if (deleteEntitiesSubjectById.Subject_id <= 0)
            {
                return BadRequest("Your input is invalid");
            }
            if (_iformat.InvalidFormat1(deleteEntitiesSubjectById.Subject_id) == false)
            {
                return BadRequest("The Format of your input in valid");
            }
            var delete = await _context.subjects.FindAsync(deleteEntitiesSubjectById.Subject_id);
            if (delete == null)
            {
                return BadRequest("Your querry does not exist");
            }
            _context.subjects.Remove(delete);
            await _context.SaveChangesAsync();
            var Delete_Subject_teacher = await _context.subject_teacher.FirstOrDefaultAsync(d=>d.subject_id==deleteEntitiesSubjectById.Subject_id);
            if (Delete_Subject_teacher != null)
            {
                _context.subject_teacher.Remove(Delete_Subject_teacher);
                await _context.SaveChangesAsync();
            }
            var Delete_Subject_School = await _context.subjectschool.FirstOrDefaultAsync(d=>d.subject_id==deleteEntitiesSubjectById.Subject_id);
            if (Delete_Subject_School!=null)
            {
                _context.subjectschool.Remove(Delete_Subject_School);
                await _context.SaveChangesAsync();

            }



            return Ok("School is deleted successfully");
        }

        //[HttpDelete("BySearch")]
        //public async Task<ActionResult> DeleteBySearch(DeleteEntitiesSubjectName deleteEntitiesSubjectName)
        //{
        //    if (string.IsNullOrWhiteSpace(deleteEntitiesSubjectName.Subject_name))
        //    {
        //        return BadRequest("Your input is invalid");
        //    }
        //    if (_iformat.InvalidFormat(deleteEntitiesSubjectName.Subject_name) == true)
        //    {
        //        return BadRequest("The Format of your input in valid");
        //    }
        //    var delete = await _context.subjects.Where(s => s.name.Contains(deleteEntitiesSubjectName.Subject_name.ToUpper())).ToListAsync();
        //    if (!delete.Any())
        //    {
        //        return BadRequest("Your querry does not exist");
        //    }

        //    _context.subjects.RemoveRange(delete);
        //    await _context.SaveChangesAsync();

        //    return Ok(delete);
        //}
    }
}

