namespace MES.Infra.Data.MongoClient.Models
{
    public class LogUpdateFormData
    {
        public LogUpdateFormData(string key, string originalValue, string currentValue, bool hasChanged)
        {
            Key = key;
            OriginalValue = originalValue;
            CurrentValue = currentValue;
            HasChanged = hasChanged;
        }

        public string Key { get; set; }
        public string OriginalValue { get; set; }
        public string CurrentValue { get; set; }
        public bool HasChanged { get; set; }
    }
}
