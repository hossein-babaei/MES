using DocumentFormat.OpenXml.Packaging;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Html;

namespace Helpers
{
    public interface IGetHelpHtml : IExportToPdf
    {
        public void GetHelpFunctionHtmlDoc(ApplicationDbContext _db, int functionId);
        public void GetHelpFeildHtmlDoc(ApplicationDbContext _db, int functionId);
        
    }
    
    public interface IExportToPdf
    {
        public string ExportToPdf();
    }
}