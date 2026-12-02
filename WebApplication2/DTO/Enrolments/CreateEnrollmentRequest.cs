using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using IE3_P1.Data;

namespace IE3_P1.DTO.Enrolments
{
    public class CreateEnrollmentRequest
    {
        [Required]
        public string Name { get; set; } = default!;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = default!;

        public Gender Gender { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        public DateTime EnrollDate { get; set; }

        public List<int> SubjectIds { get; set; } = new List<int>();
    }
}
