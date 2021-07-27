using DocumentFormat.OpenXml.Packaging;
using Microsoft.AspNetCore.Html;

namespace Helpers
{
    public interface IGetHelpHtml : IExportToPdf
    {
        public void GetHelpFunctionHtmlDoc(MES.Data.ApplicationDbContext _db, int functionId);
        public void GetHelpFeildHtmlDoc(MES.Data.ApplicationDbContext _db, int functionId);
    }
    
    public interface IExportToPdf
    {
        IExportToPdf ExportToPdf();
    }
}