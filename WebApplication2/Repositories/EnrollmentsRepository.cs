using Microsoft.EntityFrameworkCore;
using IE3_P1.Data;
using IE3_P1.DTO.Enrolments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IE3_P1.Repositories
{
    public class EnrollmentsRepository : IEnrollmentsRepository
    {
        private readonly SqliteDbContext _context;

        public EnrollmentsRepository(SqliteDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<GetEnrollmentDetailDTO>> GetAllAsync()
        {
            return await _context.Enrollments
                .Select(e => new GetEnrollmentDetailDTO
                {
                    Id = e.Id,
                    StudentId = e.StudentId,
                    CourseId = e.CourseId,
                    EnrollDate = e.EnrollDate
                })
                .ToListAsync();
        }

        public async Task<GetEnrollmentDetailDTO?> GetByIdAsync(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);

            if (enrollment == null)
                return null;

            return new GetEnrollmentDetailDTO
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrollDate = enrollment.EnrollDate
            };
        }

        public async Task<CreateEnrollmentResponse> CreateAsync(
            CreateEnrollmentRequest dto)
        {
            var student = new Student
            {
                Name = dto.Name,
                Email = dto.Email,
                Gender = dto.Gender,
                CourseId = dto.CourseId
            };

            await _context.Students.AddAsync(student);
            await _context.SaveChangesAsync();

            var enrollment = new Enrollment
            {
                StudentId = student.Id,
                CourseId = dto.CourseId,
                EnrollDate = dto.EnrollDate
            };

            if (dto.SubjectIds != null && dto.SubjectIds.Count > 0)
            {
                enrollment.Subjects = await _context.Subjects
                    .Where(s => dto.SubjectIds.Contains(s.Id))
                    .ToListAsync();
            }

            await _context.Enrollments.AddAsync(enrollment);
            await _context.SaveChangesAsync();

            var course = await _context.Courses.FindAsync(enrollment.CourseId);

            return new CreateEnrollmentResponse
            {
                Id = enrollment.Id,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrollDate = enrollment.EnrollDate,

                Subjects = enrollment.Subjects
                    .Select(s => new CreateEnrollmentResponse.SubjectSummary
                    {
                        Id = s.Id,
                        Name = s.Name
                    })
                    .ToList(),

                Student = new CreateEnrollmentResponse.StudentDetails
                {
                    Id = student.Id,
                    Name = student.Name,
                    Email = student.Email,
                    Gender = student.Gender,
                    CourseId = student.CourseId
                },

                Course = new CreateEnrollmentResponse.CourseSummary
                {
                    Id = enrollment.CourseId,
                    Name = course?.Title ?? string.Empty
                }
            };
        }

        public async Task UpdateAsync(int id, UpdateEnrollmentRequest dto)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);

            if (enrollment == null)
                throw new KeyNotFoundException(
                    $"Enrollment with Id {id} not found.");

            if (dto.StudentId.HasValue)
                enrollment.StudentId = dto.StudentId.Value;

            if (dto.CourseId.HasValue)
                enrollment.CourseId = dto.CourseId.Value;

            if (dto.EnrollDate.HasValue)
                enrollment.EnrollDate = dto.EnrollDate.Value;

            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var enrollment = await _context.Enrollments.FindAsync(id);

            if (enrollment == null)
                throw new KeyNotFoundException(
                    $"Enrollment with Id {id} not found.");

            _context.Enrollments.Remove(enrollment);
            await _context.SaveChangesAsync();
        }
    }
}
