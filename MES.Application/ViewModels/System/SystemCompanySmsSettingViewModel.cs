namespace MES.Application.ViewModels.System
{
    public class SystemCompanySmsSettingViewModel
    {
        public long Id { get; set; }
        public string ProviderName { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool IsDefault { get; set; }
        public bool IsActive { get; set; }
        public long SystemCompanyId { get; set; }
        public string RowId { get; set; }
    }

    public class SystemCompanySmsCredentialsViewModel
    {
        public long Id { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
    }
}
