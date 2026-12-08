namespace UMS.BLL.Dto
{
    public class StudentResponseDto
    {
        public int Id { get; set; }

        public string Fname { get; set; } = "";

        public string Lname { get; set; } = "";

        public int ParentID { get; set; }

        public ParentResponseDto? Parent { get; set; }

        public int TenantId { get; set; }

        public int CreatedBy { get; set; }

        public DateTime CreationDate { get; set; }

        public int ModifiedBy { get; set; }

        public DateTime ModificationDate { get; set; }
    }
}