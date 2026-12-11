using Core.DTOs;
using Core.Models;
using DataAccess.Interfaces;
using Infrastructure.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{

    public class StudentService : IStudentService
    {
        private readonly IGenericRepository<Student> _studentRepository;

        public StudentService(IGenericRepository<Student> studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public List<StudentResponseDto> GetAllStudents()
        {
            return _studentRepository.GetAll()
                .Select(ConvertToResponseDto)
                .ToList();
        }

        public StudentResponseDto? GetStudentById(int id)
        {
            Student? student = _studentRepository.GetById(id);

            if (student == null)
            {
                return null;
            }

            return ConvertToResponseDto(student);
        }

        public StudentResponseDto AddStudent(StudentCreateDto studentDto)
        {
            Student student = new Student
            {
                PersonId = studentDto.PersonId,
                ClassId = studentDto.ClassId,
                EnrollmentDate = studentDto.EnrollmentDate,
                Status = studentDto.Status
            };

            _studentRepository.Add(student);

            return ConvertToResponseDto(student);
        }

        public StudentResponseDto? UpdateStudent(int id, StudentCreateDto studentDto)
        {
            Student? student = _studentRepository.GetById(id);

            if (student == null)
            {
                return null;
            }

            student.PersonId = studentDto.PersonId;
            student.ClassId = studentDto.ClassId;
            student.EnrollmentDate = studentDto.EnrollmentDate;
            student.Status = studentDto.Status;

            _studentRepository.Update(student);

            return ConvertToResponseDto(student);
        }

        public int DeleteStudent(int id)
        {
            Student? student = _studentRepository.GetById(id);

            if (student == null)
            {
                return 0;
            }

            return _studentRepository.Delete(student);
        }

        private StudentResponseDto ConvertToResponseDto(Student student)
        {
            return new StudentResponseDto
            {
                StudentId = student.StudentId,
                PersonId = student.PersonId,
                ClassId = student.ClassId,
                EnrollmentDate = student.EnrollmentDate,
                Status = student.Status
            };
        }

        public PaginatedStudentResponseDto SearchStudents(
            string? search,
            int? classId,
            int page,
            int pageSize,
            bool descending)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;

            List<Student> students = _studentRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                students = students
                    .Where(student => student.Status.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (classId.HasValue)
            {
                students = students
                    .Where(student => student.ClassId == classId.Value)
                    .ToList();
            }

            students = descending
                ? students.OrderByDescending(student => student.StudentId).ToList()
                : students.OrderBy(student => student.StudentId).ToList();

            int totalCount = students.Count;

            return new PaginatedStudentResponseDto
            {
                Students = students
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(ConvertToResponseDto)
                    .ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }
    }
}
