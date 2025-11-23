using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using school.DTO.Student;
using school.Model;

namespace  school.Mapper
{
    public static class StudentCreateMapper
    {
        public static Student TostudentDto(this StudentCreateDto dto)
        {
            return new Student
            {
                Name = dto.Name,
                Age = dto.Age,
                HostelId = dto.HostelId
            };
        }
    }
}