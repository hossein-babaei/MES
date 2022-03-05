using Microsoft.EntityFrameworkCore.Diagnostics;
using System.Data.Common;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Application.Library.Extensions
{
    public class WithNoLockMechanism : DbCommandInterceptor
    {
        private static readonly Regex _tableAliasRegex =
         new(@"(?<tableAlias>((\[.*\]\.)(\[dbo.*\]) AS (\[.?.?.?\]))(?! WITH \(NOLOCK\)))",
             RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly Regex _tableJoinAliasRegex =
            new(@"(?<tableAlias>(JOIN ((\[.*\]\.)(\[dbo.*\]) AS (\[.?.?.?\])))(?! WITH \(NOLOCK\) ))", RegexOptions.Multiline | RegexOptions.IgnoreCase | RegexOptions.Compiled);

        public override InterceptionResult<DbDataReader> ReaderExecuting(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result)
        {
            if (!command.CommandText.ToUpper().Contains("(NOLOCK)"))
            {
                command.CommandText = _tableAliasRegex.Replace(command.CommandText, "${tableAlias} WITH (NOLOCK)");
                command.CommandText = _tableJoinAliasRegex.Replace(command.CommandText, "${tableAlias} WITH (NOLOCK)");
            }

            return result;
        }
        public override async ValueTask<InterceptionResult<DbDataReader>> ReaderExecutingAsync(DbCommand command, CommandEventData eventData, InterceptionResult<DbDataReader> result, CancellationToken cancellationToken = default)
        {
            if (!command.CommandText.ToUpper().Contains("(NOLOCK)"))
            {
                command.CommandText = _tableAliasRegex.Replace(command.CommandText, "${tableAlias} WITH (NOLOCK)");
                command.CommandText = _tableJoinAliasRegex.Replace(command.CommandText, "${tableAlias} WITH (NOLOCK)");
            }

            return await ValueTask.FromResult(result);
        }

    }
}
