using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using school.DTO.Student;
using school.Helpers;
using school.Model;
using school.Services.Interface;

namespace school.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _istudentservice;
        private readonly ILogger<StudentsController> _logger;
        public StudentsController(IStudentService istudentservice, ILogger<StudentsController> logger)
        {
            _logger = logger;
            _istudentservice = istudentservice;

        }
        // [HttpGet("id:int")]
        // public async Task<IActionResult> GetById([FromQuery] int id)
        // {
        //     //
        // }
        [HttpGet]
     public async Task<ActionResult<IEnumerable<StudentGetDto>>> GetAll([FromQuery] PaginationParams pagination)
        {
            pagination.PageNumber = pagination.PageNumber < 1 ? 1 : pagination.PageNumber;
            pagination.PageSize = pagination.PageSize < 1 ? 20 : pagination.PageSize;
            var result = await _istudentservice.GetStudentsAsync(pagination);
            var totalstudents = await _istudentservice.TotalStudent();
            return Ok( new PageResult<StudentGetDto>{
                 Items = result, 
                 TotalCount = totalstudents
            });
            // return CreatedAtAction(typeof(GetById), {new id = student.Id}, student);
        }
    }
}