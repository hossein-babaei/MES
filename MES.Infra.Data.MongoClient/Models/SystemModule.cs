namespace MES.Infra.Data.MongoClient.Models
{
    public class SystemModule
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string ShortName { get; set; }
        public string Code { get; set; }
        public string RowId { get; set; }
        public byte[] RowVersion { get; set; }
    }
}
