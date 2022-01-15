namespace MES.Infra.Data.MongoClient.Models
{
    public class LogCreateFormData
    {
        public LogCreateFormData(string key, string value)
        {
            Key = key;
            Value = value;
        }

        public string Key { get; set; }
        public string Value { get; set; }
    }
}
