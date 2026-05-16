using System;
using System.ComponentModel.DataAnnotations;

namespace ADAS.Models
{
    public class ForgotPasswordRequest
    {
        [Key]
        public int Id { get; set; }

        public string UserId { get; set; }

        public DateTime RequestDate { get; set; } = DateTime.Now;

        public bool IsResolved { get; set; } = false;
    }
}