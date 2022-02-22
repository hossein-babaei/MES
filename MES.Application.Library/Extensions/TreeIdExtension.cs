using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace MES.Application.Library.Extensions
{
    public static class TreeIdExtension
    {
        public static int GetNodeChildCount<T>(IEnumerable<T> treeData, long nodeId)
        {
            IEnumerable<dynamic> dynamicTreeData = (IEnumerable<dynamic>)treeData;

            return dynamicTreeData.Count(a => a.TreeId.Contains($@"/{nodeId}/") && !a.Id.Equals(nodeId));
        }

        public static int GetNodeNextLevelChildCount<T>(IEnumerable<T> treeData, long nodeId, int nodeLevelNo)
        {
            IEnumerable<dynamic> dynamicTreeData = (IEnumerable<dynamic>)treeData;

            return dynamicTreeData.Count(a => a.TreeId.Contains($@"/{nodeId}/") && a.LevelNo.Equals(nodeLevelNo + 1) && !a.Id.Equals(nodeId));
        }

        public static int GetLevel<T>(this IEnumerable<T> treeData, long id)
        {
            IEnumerable<dynamic> dynamicTreeData = (IEnumerable<dynamic>)treeData;

            var itemTreeId = GetItemTreeId(id, dynamicTreeData);
            return itemTreeId.Split("/", StringSplitOptions.RemoveEmptyEntries).Length;
        }

        public static IEnumerable<T> GetItemsByLevel<T>(this IEnumerable<T> treeData, int level)
        {
            IEnumerable<dynamic> dynamicTreeData = (IEnumerable<dynamic>)treeData;

            return dynamicTreeData.Where(a => a.LevelNo <= level).OrderBy(a => a.TreeId).AsEnumerable().Cast<T>();
        }

        public static IEnumerable<T> GetChild<T>(this IEnumerable<T> treeData, long id)
        {
            IEnumerable<dynamic> dynamicTreeData = (IEnumerable<dynamic>)treeData;

            return dynamicTreeData.Where(a => a.ParentId.Equals(id)).AsEnumerable().Cast<T>();
        }

        public static IEnumerable<T> GetChilds<T>(this IEnumerable<T> treeData, long id)
        {
            IEnumerable<dynamic> dynamicTreeData = (IEnumerable<dynamic>)treeData;
            var parentTreeId = GetItemTreeId(id, dynamicTreeData);
            return dynamicTreeData.Where(a => a.TreeId.StartsWith(parentTreeId)).OrderBy(a => a.TreeId).AsEnumerable().Cast<T>();
        }

        public static T GetParent<T>(this IEnumerable<T> treeData, long id)
        {
            IEnumerable<dynamic> dynamicTreeData = (IEnumerable<dynamic>)treeData;
            var itemParentId = dynamicTreeData.Where(a => a.Id.Equals(id)).Select(a => a.ParentId).Single();
            return dynamicTreeData.Where(a => a.Id.Equals(itemParentId)).OrderBy(a => a.TreeId).AsEnumerable().Cast<T>().Single();
        }

        public static IEnumerable<T> GetParents<T>(this IEnumerable<T> treeData, long id)
        {
            IEnumerable<dynamic> dynamicTreeData = (IEnumerable<dynamic>)treeData;
            var itemTreeId = GetItemTreeId(id, dynamicTreeData);

            return dynamicTreeData.Where(a => itemTreeId.Split("/", StringSplitOptions.RemoveEmptyEntries).Where(x => !x.Equals(id)).ToList().Contains(a.Id)).OrderBy(a => a.TreeId).AsEnumerable().Cast<T>();
        }

        public static IEnumerable<T> GetTreeByLevel<T>(this IEnumerable<T> treeData, int level)
        {
            IEnumerable<dynamic> dynamicTreeData = (IEnumerable<dynamic>)treeData;

            foreach (var row in dynamicTreeData.AsParallel())
            {
                if (row.LevelNo <= level)
                {
                    row.IsVisible = true;

                    if (row.LevelNo < level)
                        row.IsExpanded = true;
                }
                else
                {
                    row.IsVisible = false;
                    row.IsExpanded = false;
                }
            }

            return dynamicTreeData.OrderBy(a => a.TreeId).AsEnumerable().Cast<T>();
        }

        public static IEnumerable<T> GetTreeByParentId<T>(this IEnumerable<T> treeData, long id)
        {
            //var dataTable = MakeDataTable(treeData);
            IEnumerable<dynamic> dynamicTreeData = (IEnumerable<dynamic>)treeData;

            var parentRow = dynamicTreeData.Where(a => Convert.ToInt64(a.Id) == id).First();
            parentRow.IsExpanded = !Convert.ToBoolean(parentRow.IsExpanded);

            foreach (var row in dynamicTreeData.Where(a => a.TreeId.StartsWith(parentRow.TreeId) && !a.Id.Equals(parentRow.Id)).AsParallel())
            {
                row.IsExpanded = false;

                if (row.LevelNo == parentRow.LevelNo + 1)
                    row.IsVisible = parentRow.IsExpanded;
                else
                    row.IsVisible = false;
            }

            return dynamicTreeData.OrderBy(a => a.TreeId).AsEnumerable().Cast<T>();
        }

        public static IEnumerable<T> GetSearchTree<T>(this IEnumerable<T> treeData, List<long> searchIdList)
        {
            IEnumerable<dynamic> dynamicTreeData = (IEnumerable<dynamic>)treeData;

            foreach (var item in dynamicTreeData.AsParallel())
            {
                item.IsExpanded = false;

                if (searchIdList.Contains(item.Id))
                    item.IsVisible = true;
                else
                    item.IsVisible = false;
            }

            var searchedItemTreeIdList = dynamicTreeData.Where(a => searchIdList.Contains(a.Id)).Select(a => a.TreeId).ToList();

            foreach (var item in searchedItemTreeIdList)
                foreach (var parent in dynamicTreeData.Where(a => item.Contains($@"/{a.Id}/")))
                {
                    var itemArray = item.ToString().Split("/", StringSplitOptions.RemoveEmptyEntries);

                    if (itemArray[itemArray.Length - 1] != parent.Id.ToString())
                    {
                        parent.IsExpanded = true;
                        parent.IsVisible = true;
                    }
                }

            return dynamicTreeData.OrderBy(a => a.TreeId).AsEnumerable().Cast<T>();
        }

        //private static IEnumerable<T> SetToDefault<T>(this IEnumerable<T> treeData)
        //{
        //    var dataTable = (DataTable)treeData;

        //    for (int i = 0; i < dataTable.Rows.Count; i++)
        //    {
        //        dataTable.Rows[i][TreeIdExtensionConst.IsExpanded] = false;
        //        dataTable.Rows[i][TreeIdExtensionConst.IsVisible] = false;
        //    }
        //    return treeData;
        //}

        private static string GetItemTreeId(long id, IEnumerable<dynamic> dataTable) => dataTable.Where(a => a.Id.Equals(id)).Select(a => a.TreeId).Single();

        //static class TreeIdExtensionConst
        //{
        //    public const string Id = "Id";
        //    public const string TreeId = "TreeId";
        //    public const string Level = "LevelNo";
        //    public const string ParentId = "ParentId";
        //    public const string IsExpanded = "IsExpanded";
        //    public const string IsVisible = "IsVisible";
        //}
    }
}
