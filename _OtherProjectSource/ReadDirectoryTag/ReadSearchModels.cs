using MES.Application.Library.Enums;
using ReadDirectoryTag.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ReadDirectoryTag
{
    public static class ReadSearchModels
    {
        public static List<SearchModelsOutput> Outputs = new();
        private static List<SearchModelsOutput> CacheData = new();
        public static List<SearchModelsOutput> GetAll(string directoryPath)
        {
            Outputs = new List<SearchModelsOutput>();
            CacheData = new List<SearchModelsOutput>();
            ProcessDirectory(directoryPath);
            return Outputs;
        }

        private static void ProcessDirectory(string targetDirectory)
        {
            // Process the list of files found in the directory.
            string[] fileEntries = Directory.GetFiles(targetDirectory);
            foreach (string fileName in fileEntries.AsParallel())
                ProcessFile(fileName);

            // Recurse into subdirectories of this directory.
            string[] subdirectoryEntries = Directory.GetDirectories(targetDirectory);
            foreach (string subdirectory in subdirectoryEntries.AsParallel())
                ProcessDirectory(subdirectory);
        }

        private static void ProcessFile(string path)
        {
            List<string> types = new()
            {
                "long",
                "long?",
                "int",
                "int?",
                "DateTime",
                "DateTime?",
                "string",
                "bool",
                "bool?",
                "byte[]",
                "long[]",
                "Guid",
                "byte",
                "byte?",
                "DateTimeOffset",
                "DateTimeOffset?",
                "HierarchyId"
            };
            var filePathSplited = path.Split(@"\", StringSplitOptions.RemoveEmptyEntries);


            if (path.EndsWith(".cs"))
            {
                #region Building file path without developer system path dependency
                string relativePath = "";
                var relativePathArray = path.Split("\\", StringSplitOptions.RemoveEmptyEntries);
                int indexOfMES = Array.IndexOf(relativePathArray, "MES.Application") - 1;

                if (indexOfMES > -1)
                    for (int i = indexOfMES; i < relativePathArray.Length; i++)
                        relativePath += $"/{relativePathArray[i]}";
                else
                    relativePath = path.Replace("\\", "/");
                #endregion

                var lines = File.ReadAllLines(path).AsParallel();

                var item = new SearchModelsOutput();

                int startingBrace = 0,
                    endingBrace = 0;

                string modelName = "",
                    inheritanceModelName = "",
                    nameSpace = "",
                    enumName = "",
                    searchUrl = "",
                    autoCompleteUrl = "",
                    relatedModelName = "";

                bool classFinded = false,
                    isForeignKey = false,
                    isEnum = false,
                    lookupStatus = false,
                    lookupDisplayValue = false,
                    selectedByDefault = false;

                for (int i = 0; i < lines.Count(); i++)
                {
                    var thisLine = lines.ElementAt(i).Trim();

                    if (thisLine.Contains("namespace"))
                        nameSpace = thisLine.Replace("namespace ", "").Trim();

                    if (string.IsNullOrWhiteSpace(nameSpace))
                        continue;

                    if (thisLine.Contains("[SearchModelPath"))
                    {
                        thisLine = thisLine.Replace("[SearchModelPath(", "").Replace(")]", "").Replace("\"", "");
                        var pathArr = thisLine.Split(',', System.StringSplitOptions.RemoveEmptyEntries);
                        searchUrl = pathArr[0].Trim();
                        autoCompleteUrl = pathArr[1].Trim();
                        continue;
                    }

                    if (thisLine.Contains("[RelatedModel"))
                    {
                        if (thisLine.Contains("nameof"))
                            relatedModelName = thisLine.Replace("[RelatedModel(nameof(", "").Replace("))]", "");
                        else
                            relatedModelName = thisLine.Replace("[RelatedModel(", "").Replace(")]", "");
                        continue;
                    }

                    if (!classFinded)
                    {
                        if (!thisLine.Contains("public class"))
                            continue;
                        else
                        {
                            modelName = thisLine.Replace("public class ", "");
                            inheritanceModelName = string.Empty;

                            if (modelName.Contains(':'))
                            {
                                var nameArray = modelName.Split(':');
                                modelName = nameArray[0].Trim();
                                inheritanceModelName = nameArray[1].Trim();
                            }

                            item = new SearchModelsOutput
                            {
                                Name = modelName,
                                Path = relativePath,
                                Namespace = nameSpace,
                                SearchPath = searchUrl,
                                AutoCompletePath = autoCompleteUrl,
                                RelatedDomainModelName = relatedModelName,
                                Properties = new List<SearchModelProperties>()
                            };

                            if (inheritanceModelName != string.Empty)
                            {
                                var result = CacheData.FirstOrDefault(o => o.Name == inheritanceModelName);
                                if (result != null)
                                    item.Properties.AddRange(result.Properties);
                            }

                            classFinded = true;
                            continue;
                        }
                    }


                    if (thisLine.Trim().StartsWith("//") || thisLine.Trim().StartsWith("/*"))
                        continue;

                    if (thisLine.Contains("[ForeignKey"))
                    {
                        isForeignKey = true;
                        continue;
                    }

                    if (thisLine.Contains("[EnumDataType"))
                    {
                        isEnum = true;
                        enumName = thisLine.Replace("[EnumDataType(typeof(", "").Replace("))]", "");
                        continue;
                    }

                    if (thisLine.Contains("[LookupStatus]"))
                    {
                        lookupStatus = true;
                        continue;
                    }

                    if (thisLine.Contains("[LookupDisplayValue]"))
                    {
                        lookupDisplayValue = true;
                        continue;
                    }

                    if (thisLine.Contains("[SelectedByDefaultForSearch]"))
                    {
                        selectedByDefault = true;
                        continue;
                    }

                    if (thisLine.Contains("{"))
                        startingBrace++;

                    if (thisLine.Contains("}"))
                        endingBrace++;

                    if (thisLine.Contains("{ get; set; }") || thisLine.Contains("{ set; }") || thisLine.Contains("{ get; }"))
                    {
                        if (isForeignKey)
                        {
                            isForeignKey = false;
                            continue;
                        }

                        var itemArr = thisLine.Replace("{", "").Replace("}", "").Replace("get;", "").Replace("set;", "").Replace("public", "").Trim().Split(" ");

                        SystemModelPropertyRelationType relType;
                        string type = itemArr[0];
                        if (types.Contains(type))
                            relType = SystemModelPropertyRelationType.None;
                        else if (type.Contains("ICollection") || type.Contains("List"))
                        {
                            if (isEnum)
                            {
                                relType = SystemModelPropertyRelationType.EnumList;
                                type = enumName;
                                isEnum = false;
                            }
                            else
                                relType = SystemModelPropertyRelationType.Many;
                        }
                        else
                        {
                            if (isEnum)
                            {
                                relType = SystemModelPropertyRelationType.Enum;
                                type = type.Replace("?", "");
                                isEnum = false;
                            }
                            else
                                relType = SystemModelPropertyRelationType.One;
                        }
                        item.Properties.Add(new SearchModelProperties
                        {
                            Name = itemArr[1],
                            Type = type,
                            RelationType = relType,
                            LookupStatus = lookupStatus,
                            LookupDisplayValue = lookupDisplayValue
                        });

                        if (selectedByDefault)
                        {
                            item.DefaultSelectedProperty = itemArr[1];
                            selectedByDefault = false;
                        }

                        if (lookupStatus)
                            lookupStatus = false;

                        if (lookupDisplayValue)
                            lookupDisplayValue = false;
                    }

                    if (startingBrace > 0 && startingBrace == endingBrace)
                    {
                        startingBrace = 0;
                        endingBrace = 0;
                        classFinded = false;
                        Outputs.Add(item);
                        CacheData.Add(item);
                    }

                }
            }

        }
    }
}
