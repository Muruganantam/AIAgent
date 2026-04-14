using System.ComponentModel.DataAnnotations;

namespace AIAgentApi.Models
{
    public class QuestionRequest
    {
        [Required(ErrorMessage = "Question is required")]
        [MinLength(1, ErrorMessage = "Question cannot be empty")]
        [MaxLength(2000, ErrorMessage = "Question cannot exceed 2000 characters")]
        public string Question { get; set; } = string.Empty;
    }
}