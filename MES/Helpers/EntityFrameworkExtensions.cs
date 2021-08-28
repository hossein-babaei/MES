using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace Helpers
{
    public static class EntityFrameworkExtensions
    {
        private static string GetRelationKey(DbContext db, string source, string target)
        {
            var key = db.Model.FindEntityType(source).GetReferencingForeignKeys();
            return key.FirstOrDefault(k => k.DependentToPrincipal != null && k.DeclaringEntityType.Name == target).Properties.FirstOrDefault().Name;

        }
    }
}
