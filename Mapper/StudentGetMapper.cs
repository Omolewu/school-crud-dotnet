using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using school.DTO.Student;
using school.Model;

namespace school.Mapper
{
    public static class StudentGetMapper
    {
        public static StudentGetDto ToStudentDto(this Student studentModel)
        {
            return new StudentGetDto
            {
                Id = studentModel.Id,
                Name = studentModel.Name,
                Age = studentModel.Age,
                HostelId = studentModel.HostelId,
                CreatedAt = studentModel.CreatedAt,
                UpdatedAt = studentModel.UpdatedAt


            };
        }
    }
}