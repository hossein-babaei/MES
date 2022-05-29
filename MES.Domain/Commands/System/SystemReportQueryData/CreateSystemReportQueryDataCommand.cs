namespace MES.Domain.Commands.System.SystemReportQueryData
{
    public class CreateSystemReportQueryDataCommand : SystemReportQueryDataCommand
    {
        public CreateSystemReportQueryDataCommand()
        {

        }

        public CreateSystemReportQueryDataCommand(string title, string queryString)
        {
            Title = title;
            QueryString = queryString;
        }
    }
}
