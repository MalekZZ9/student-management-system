using Core.Models;
using System;
using System.Linq;

namespace DataAccess
{
    public static class DbInitializer
    {
        public static void Seed(AppDbContext context)
        {
            if (context.Schools.Any())
            {
                return;
            }

            School school = new School
            {
                Name = "Demo School",
                Address = "1 School Street",
                Phone = "0790000000",
                Email = "office@demo-school.test",
                EstablishedDate = new DateOnly(2000, 1, 1)
            };

            Person managerPerson = new Person
            {
                NationalNo = "DEMO-MANAGER-01",
                FirstName = "Demo",
                LastName = "Manager",
                DateOfBirth = new DateOnly(1980, 1, 1),
                Gender = "M",
                Phone = "0790000001",
                Email = "manager@demo-school.test",
                Address = "1 School Street"
            };

            Person studentPerson = new Person
            {
                NationalNo = "DEMO-STUDENT-01",
                FirstName = "Demo",
                LastName = "Student",
                DateOfBirth = new DateOnly(2010, 1, 1),
                Gender = "F",
                Phone = "0790000002",
                Email = "student@demo-school.test",
                Address = "2 School Street"
            };

            Person teacherPerson = new Person
            {
                NationalNo = "DEMO-TEACHER-01",
                FirstName = "Demo",
                LastName = "Teacher",
                DateOfBirth = new DateOnly(1990, 1, 1),
                Gender = "M",
                Phone = "0790000003",
                Email = "teacher@demo-school.test",
                Address = "3 School Street"
            };

            Person parentPerson = new Person
            {
                NationalNo = "DEMO-PARENT-01",
                FirstName = "Demo",
                LastName = "Parent",
                DateOfBirth = new DateOnly(1985, 1, 1),
                Gender = "F",
                Phone = "0790000004",
                Email = "parent@demo-school.test",
                Address = "4 School Street"
            };

            context.Schools.Add(school);
            context.People.AddRange(
                managerPerson,
                studentPerson,
                teacherPerson,
                parentPerson);
            context.SaveChanges();

            Manager manager = new Manager
            {
                PersonId = managerPerson.PersonId,
                SchoolId = school.SchoolId,
                HireDate = new DateOnly(2020, 1, 1),
                Salary = 2500
            };

            Teacher teacher = new Teacher
            {
                PersonId = teacherPerson.PersonId,
                SchoolId = school.SchoolId,
                Specialization = "Mathematics",
                HireDate = new DateOnly(2021, 1, 1),
                Salary = 1800
            };

            Parent parent = new Parent
            {
                PersonId = parentPerson.PersonId,
                Occupation = "Engineer"
            };

            UserAccount managerAccount = new UserAccount
            {
                PersonId = managerPerson.PersonId,
                UserName = "manager",
                Password = "Manager123!",
                Role = "Manager"
            };

            Class schoolClass = new Class
            {
                SchoolId = school.SchoolId,
                GradeLevel = 7,
                Section = "A",
                AcademicYear = "2026-2027"
            };

            Subject subject = new Subject
            {
                Name = "Mathematics",
                Description = "Basic mathematics"
            };

            context.Managers.Add(manager);
            context.Teachers.Add(teacher);
            context.Parents.Add(parent);
            context.UserAccounts.Add(managerAccount);
            context.Classes.Add(schoolClass);
            context.Subjects.Add(subject);
            context.SaveChanges();

            Student student = new Student
            {
                PersonId = studentPerson.PersonId,
                ClassId = schoolClass.ClassId,
                EnrollmentDate = new DateOnly(2026, 9, 1),
                Status = "Active"
            };

            context.Students.Add(student);
            context.SaveChanges();

            ClassSubject classSubject = new ClassSubject
            {
                ClassId = schoolClass.ClassId,
                SubjectId = subject.SubjectId,
                TeacherId = teacher.TeacherId
            };

            context.ClassSubjects.Add(classSubject);
            context.SaveChanges();

            Exam exam = new Exam
            {
                ClassSubjectId = classSubject.ClassSubjectId,
                Title = "First Mathematics Exam",
                ExamType = "Midterm",
                ExamDate = new DateOnly(2026, 10, 1),
                MaxScore = 100
            };

            context.Exams.Add(exam);
            context.StudentParents.Add(new StudentParent
            {
                StudentId = student.StudentId,
                ParentId = parent.ParentId,
                Relationship = "Mother"
            });
            context.Payments.Add(new Payment
            {
                StudentId = student.StudentId,
                ParentId = parent.ParentId,
                Amount = 100,
                PaymentDate = new DateTime(2026, 9, 1),
                PaymentType = "Tuition",
                Method = "Cash"
            });
            context.SaveChanges();

            context.ExamResults.Add(new ExamResult
            {
                ExamId = exam.ExamId,
                StudentId = student.StudentId,
                Score = 90
            });
            context.SaveChanges();
        }
    }
}
