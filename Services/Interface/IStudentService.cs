using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using school.DTO.Student;
using school.Helpers;
using school.Model;

namespace school.Services.Interface
{
    public interface IStudentService
    {
        Task<IEnumerable<StudentGetDto>> GetStudentsAsync(PaginationParams pageParams);
        Task<StudentGetDto?> GetByIdAsync(int id);
        Task<StudentGetDto> CreateAsync(StudentCreateDto studentDto);
        Task<bool> UpdateAsync(int id, StudentUpdateDto studentDto);
        Task<int> TotalStudent();
    }
}