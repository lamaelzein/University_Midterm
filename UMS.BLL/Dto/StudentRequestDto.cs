using System.ComponentModel.DataAnnotations;

namespace UMS.BLL.Dto
{
    public class StudentRequestDto
    {
        public int Id { get; set; }

        [Required]
        public string Fname { get; set; } = "";

        [Required]
        public string Lname { get; set; } = "";

        public int ParentID { get; set; }
    }
}