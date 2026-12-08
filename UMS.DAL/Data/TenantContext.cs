namespace UMS.DAL.Data
{
    public class TenantContext
    {
        public int Id { get; }

        public TenantContext(int id)
        {
            Id = id;
        }
    }
}