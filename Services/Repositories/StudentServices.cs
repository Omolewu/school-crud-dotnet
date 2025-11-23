using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using school.Data;
using school.DTO.Student;
using school.Helpers;
using school.Mapper;
using school.Model;
using school.Services.Interface;

namespace school.Services.Repositories
{
    public class StudentServices : IStudentService
    {
        public readonly AppDbContext _context;
        public readonly ILogger<StudentServices> _logger;
        public StudentServices(AppDbContext context, ILogger<StudentServices> logger)
        {
            _context = context;
            _logger = logger;
        }
       public async Task<IEnumerable<StudentGetDto>> GetStudentsAsync(PaginationParams pageParams)
        {
            pageParams.PageNumber = pageParams.PageNumber < 1 ? 1 : pageParams.PageNumber;
            pageParams.PageSize = pageParams.PageSize < 1 ? 15 : pageParams.PageSize;
            try
            {
                var students = await _context.Students
                               .OrderByDescending(s => s.Id)
                               .Skip((pageParams.PageNumber - 1) * pageParams.PageSize)
                               .Take(pageParams.PageSize)
                               .ToListAsync();
                return students.Select(s => s.ToStudentDto());
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Something went wrong", ex);
            }
        }
        public async Task<StudentGetDto?> GetByIdAsync(int id)
        {

            var student = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
                if (student == null) return null;
            return student.ToStudentDto();
           
                 
           
        }
       public async Task<StudentGetDto> CreateAsync(StudentCreateDto studentDto)
        {
            try
            {
                var student = studentDto.TostudentDto();
                await _context.Students.AddAsync(student);
                await _context.SaveChangesAsync();
                return student.ToStudentDto();

            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Invalid optiontions", ex);
            }
        }
        public async Task<bool> UpdateAsync(int id, StudentUpdateDto studentDto)
        {
            var existingStudent = await _context.Students.FirstOrDefaultAsync(s => s.Id == id);
            if (existingStudent == null) return false;
            existingStudent.Name = studentDto.Name;
            existingStudent.HostelId = studentDto.HostelId;
            try
            {
                await _context.SaveChangesAsync();
                return true;

            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Could not update student", ex);
            }

        }
        public async Task<int> TotalStudent()
        {
            return await _context.Students.CountAsync();
        }
      
    }
}