using System.ComponentModel.DataAnnotations;

namespace Restful_API_Project.DTO
{
    public class UserDto
    {
        [Required(ErrorMessage ="Id is required")]
        public int ID { get; set; }

        public string FullName { get; set; }

        [EmailAddress(ErrorMessage = "Invalid email format")]
        public string EmailId { get; set; }
    }
}
