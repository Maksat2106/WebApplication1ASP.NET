using System;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1ASP.NET.Models
{
    public class Event
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Введите название")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Введите описание")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "Укажите дату")]
        [DataType(DataType.DateTime)]
        public DateTime EventDate { get; set; }

        [Required(ErrorMessage = "Укажите место")]
        [StringLength(200)]
        public string Location { get; set; } = string.Empty;

        [Range(1, 1000)]
        public int MaxParticipants { get; set; }

        [DataType(DataType.Currency)]
        public decimal Price { get; set; }

        public bool IsActive { get; set; } = true;
    }
}