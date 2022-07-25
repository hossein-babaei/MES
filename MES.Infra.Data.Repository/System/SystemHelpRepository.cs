using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.DirectCommands.System.SystemHelp;
using MES.Domain.Interfaces.System;
using MES.Domain.Models;
using MES.Infra.Data.Base;
using System.Collections.Generic;
using System.Linq;

namespace MES.Infra.Data.Repository.System
{
    public class SystemHelpRepository : Repository<SystemHelp>, ISystemHelpRepository
    {

        public SystemHelpRepository(DbFactory dbFactory) : base(dbFactory) { _validation = Validation; }

        public IQueryable<GetHelpByKeyCommand> GetHelpByKey(string key, long languageId, SystemTranslateTypes type)
        {
            var db = _dbFactory.DbContext;
            var query = from a in db.SystemHelp
                        join b in db.SystemTranslate on a.SystemTranslateId equals b.Id
                        where b.Key.Equals(key) && b.Type.Equals(type) && !a.ValidTo.HasValue && b.LanguageId.Equals(languageId)
                        select new GetHelpByKeyCommand
                        {
                            Title = key,
                            Content = a.Content
                        };

            return query;
        }

        private List<PresentationNotifierModel> Validation(CommandType commandType, SystemHelp systemHelp)
        {
            return new List<PresentationNotifierModel>();
        }
    }
}
