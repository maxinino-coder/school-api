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
using School.Enum;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace School.Controllers
{
    [Route("api/[controller]")]
    public class StatusController : Controller
    {
        private readonly SchoolContext _context;
        public readonly IformatInput _iformat;
        public StatusController(SchoolContext context, IformatInput iformat)
        {
            _context = context;
            _iformat = iformat;
        }
        // GET: api/values
        [HttpGet]
        public async Task<ActionResult<List<status>>> GetAll()
        {
            return await _context.status.ToListAsync();
        }

        // GET api/values/5
        [ApiExplorerSettings(IgnoreApi =true)]
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/values
        [ApiExplorerSettings(IgnoreApi =true)]
        [HttpPost]
        public async Task<ActionResult> Post()
        {
            var newStatusActive = new status
            {
                status_id = (int)Status_Enum.Active,
                status_name = Status_Enum.Active.ToString()
            };
            await _context.status.AddAsync(newStatusActive);

            await _context.SaveChangesAsync();

            var newStatusInActive = new status
            {
                status_id = (int)Status_Enum.InActive,
                status_name = Status_Enum.InActive.ToString()
            };
            await _context.status.AddAsync(newStatusInActive);
            await _context.SaveChangesAsync();
            return Ok("Status is created successfully");

        }

        // PUT api/values/5
        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpPut("{id}")]
        public void Put(int id, [FromBody]string value)
        {
        }

        // DELETE api/values/5
        [ApiExplorerSettings(IgnoreApi = true)]
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}

