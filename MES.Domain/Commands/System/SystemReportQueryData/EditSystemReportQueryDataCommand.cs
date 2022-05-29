namespace MES.Domain.Commands.System.SystemReportQueryData
{
    public class EditSystemReportQueryDataCommand : SystemReportQueryDataCommand
    {
        public EditSystemReportQueryDataCommand()
        {

        }

        public EditSystemReportQueryDataCommand(long id, string title, string queryString)
        {
            Id = id;
            Title = title;
            QueryString = queryString;
        }
    }
}
