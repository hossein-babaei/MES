using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Application.Library.Extensions
{
    public static class TreeBuilderExtension
    {
        public static List<T> Build<T>(this IQueryable<T> query, int expandedLevel)
        {
            const string Id = "Id";
            const string ParentId = "ParentId";
            const string LevelNo = "LevelNo";
            const string HasChild = "HasChild";
            const string ExpandedLevel = "ExpandedLevel";

            var data = query.ToList();
            int levelNo = 0;
            DataTable dataTable = new DataTable(typeof(T).Name);
            dataTable = data.ToDataTable();

            foreach (var row in dataTable.AsEnumerable().Where(o => o[ParentId] == null))
                row[LevelNo] = levelNo;

            levelNo++;

            while (levelNo < 20)
            {
                foreach (var parentRow in dataTable.AsEnumerable().Where(o => (int)o[LevelNo] == levelNo).AsParallel())
                    foreach (var row in dataTable.AsEnumerable().Where(o => o[ParentId].Equals(parentRow[Id])).AsParallel())
                    {
                        row[LevelNo] = levelNo;
                        if (dataTable.AsEnumerable().Any(o => o[ParentId].Equals(row[Id])))
                            row[HasChild] = true;
                        else
                            row[HasChild] = false;

                        if (levelNo <= expandedLevel)
                            row[ExpandedLevel] = true;
                    }
                levelNo++;
            }

            return query.ToList();
        }
    }



}
