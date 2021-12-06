using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MES.Application.Library.Extensions
{
    public static class TreeIdExtension
    {
        public static int GetLevel<T>(this IEnumerable<T> treeData, long id)
        {
            var dataTable = MakeDataTable(treeData);

            var itemTreeId = GetItemTreeId(id, dataTable);
            return itemTreeId.ToString().Split("/", StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public static IEnumerable<T> GetItemsByLevel<T>(this IEnumerable<T> treeData, int level) =>
            MakeDataTable(treeData).Where(a => (int)a[TreeIdExtensionConst.Level] <= level).OrderBy(a => a[TreeIdExtensionConst.TreeId]).AsEnumerable().Cast<T>();

        public static IEnumerable<T> GetChild<T>(this IEnumerable<T> treeData, long id) =>
            MakeDataTable(treeData).Where(a => a[TreeIdExtensionConst.ParentId].Equals(id)).AsEnumerable().Cast<T>();

        public static IEnumerable<T> GetChilds<T>(this IEnumerable<T> treeData, long id)
        {
            var dataTable = MakeDataTable(treeData);

            return dataTable.Where(a => a[TreeIdExtensionConst.TreeId].ToString().StartsWith(GetItemTreeId(id, dataTable))).OrderBy(a => a[TreeIdExtensionConst.TreeId]).AsEnumerable().Cast<T>();
        }

        public static T GetParent<T>(this IEnumerable<T> treeData, long id)
        {
            var dataTable = MakeDataTable(treeData);
            var itemParentId = dataTable.Where(a => a[TreeIdExtensionConst.Id].Equals(id)).Select(a => a[TreeIdExtensionConst.ParentId]).Single();
            return dataTable.Where(a => a[TreeIdExtensionConst.Id].Equals(itemParentId)).OrderBy(a => a[TreeIdExtensionConst.TreeId]).AsEnumerable().Cast<T>().Single();
        }

        public static IEnumerable<T> GetParents<T>(this IEnumerable<T> treeData, long id)
        {
            var dataTable = MakeDataTable(treeData);
            var itemTreeId = GetItemTreeId(id, dataTable);

            return dataTable.Where(a => itemTreeId.ToString().Split("/", StringSplitOptions.RemoveEmptyEntries).Where(x => !x.Equals(id)).Contains(a[TreeIdExtensionConst.Id])).OrderBy(a => a[TreeIdExtensionConst.TreeId]).AsEnumerable().Cast<T>();
        }

        public static IEnumerable<T> GetTreeByLevel<T>(this IEnumerable<T> treeData, int level)
        {
            var dataTable = MakeDataTable(treeData).SetToDefault();

            foreach (var row in dataTable.Where(a => (int)a[TreeIdExtensionConst.Level] <= level).AsParallel())
            {
                row[TreeIdExtensionConst.IsVisible] = true;

                if ((int)row[TreeIdExtensionConst.Level] < level)
                    row[TreeIdExtensionConst.IsExpanded] = true;
            }

            return dataTable.OrderBy(a => a[TreeIdExtensionConst.TreeId]).AsEnumerable().Cast<T>();
        }

        public static IEnumerable<T> GetTreeByParentId<T>(this IEnumerable<T> treeData, long id)
        {
            var dataTable = MakeDataTable(treeData);

            var parentRow = dataTable.Where(a => (long)a[TreeIdExtensionConst.Id] == id).First();
            parentRow[TreeIdExtensionConst.IsExpanded] = !(bool)parentRow[TreeIdExtensionConst.IsExpanded];

            foreach (var row in dataTable.Where(a => a[TreeIdExtensionConst.TreeId].ToString().StartsWith(parentRow[TreeIdExtensionConst.TreeId].ToString()) &&
            !a[TreeIdExtensionConst.Id].Equals(parentRow[TreeIdExtensionConst.Id])).AsParallel())
            {
                row[TreeIdExtensionConst.IsExpanded] = false;

                if ((int)row[TreeIdExtensionConst.Level] == (int)parentRow[TreeIdExtensionConst.Level] + 1)
                    row[TreeIdExtensionConst.IsVisible] = parentRow[TreeIdExtensionConst.IsExpanded];
                else
                    row[TreeIdExtensionConst.IsVisible] = false;
            }

            return dataTable.OrderBy(a => a[TreeIdExtensionConst.TreeId]).AsEnumerable().Cast<T>();
        }

        public static IEnumerable<T> GetSearchTree<T>(this IEnumerable<T> treeData, List<long> searchIdList)
        {
            var dataTable = MakeDataTable(treeData).SetToDefault();

            foreach (var row in dataTable.Where(a => searchIdList.Contains((long)a[TreeIdExtensionConst.Id])).AsParallel())
                foreach (var parentRow in dataTable.Where(a => row[TreeIdExtensionConst.TreeId].ToString().Split("/", StringSplitOptions.RemoveEmptyEntries).Contains(a[TreeIdExtensionConst.Id])))
                {
                    if (parentRow[TreeIdExtensionConst.Id] != row[TreeIdExtensionConst.Id])
                        parentRow[TreeIdExtensionConst.IsExpanded] = true;

                    parentRow[TreeIdExtensionConst.IsVisible] = true;
                }

            return dataTable.OrderBy(a=>a[TreeIdExtensionConst.TreeId]).AsEnumerable().Cast<T>();
        }

        private static IEnumerable<DataRow> MakeDataTable<T>(IEnumerable<T> treeData)
        {
            DataTable dataTable = new(typeof(T).Name);
            dataTable = treeData.ToList().ToDataTable();
            return dataTable.AsEnumerable();
        }
        private static IEnumerable<T> SetToDefault<T>(this IEnumerable<T> treeData)
        {
            var dataTable = (DataTable)treeData;

            for (int i = 0; i < dataTable.Rows.Count; i++)
            {
                dataTable.Rows[i][TreeIdExtensionConst.IsExpanded] = false;
                dataTable.Rows[i][TreeIdExtensionConst.IsVisible] = false;
            }
            return treeData;
        }

        private static string GetItemTreeId(long id, IEnumerable<DataRow> dataTable) => dataTable.Where(a => a[TreeIdExtensionConst.Id].Equals(id)).Select(a => a[TreeIdExtensionConst.TreeId].ToString()).Single();
    }

    static class TreeIdExtensionConst
    {
        public const string Id = "Id";
        public const string TreeId = "TreeId";
        public const string Level = "Level";
        public const string ParentId = "ParentId";
        public const string IsExpanded = "IsExpanded";
        public const string IsVisible = "IsVisible";
    }
}
