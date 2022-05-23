using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Application.DataSheetModels.System
{
    //format attr
    //column length attr
    public class SystemTranslateSheetModel
    {
        public long Id { get; set; }
        public string Key { get; set; }
        public string Value { get; set; }
        public string CreateDateTime { get; set; }
        public string LastModifiedDate { get; set; }
    }
}
