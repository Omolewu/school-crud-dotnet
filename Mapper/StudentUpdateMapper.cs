using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using school.DTO.Student;
using school.Model;

namespace school.Mapper
{
    public static class StudentUpdateMapper
    {
        public static Student ToUpdateModel(this StudentUpdateDto dto)
        {
            return new Student
            {
                Id  = dto.Id,
                Name = dto.Name,
                Age = dto.Age,
                HostelId = dto.HostelId,
                UpdatedAt = dto.UpdatedAt
            };       
         }
    }
}