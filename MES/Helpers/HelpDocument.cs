using DocumentFormat.OpenXml.Packaging;
using MES.Infra.Data;
using MES.Infra.Data.Context;
using Microsoft.AspNetCore.Html;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Helpers
{
    public class HelpDocument : IGetHelpHtml
    {
        //private WordprocessingDocument wordDocument;

        public string ExportToPdf()
        {
            throw new NotImplementedException();
        }


        public void GetHelpFeildHtmlDoc(ApplicationDbContext _db, int functionId)
        {
            throw new NotImplementedException();
        }

        public void GetHelpFunctionHtmlDoc(ApplicationDbContext _db, int functionId)
        {
            throw new NotImplementedException();
        }
    }
}
