using System.ComponentModel.DataAnnotations;

namespace UMS.DAL.Models
{
    public class Parent : BaseEntity
    {
        [MaxLength(50)]
        public string FullName { get; set; } = "";

        public List<Student> Students { get; set; }
            = new List<Student>();
    }
}