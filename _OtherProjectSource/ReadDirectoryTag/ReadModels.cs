using MES.Application.Library.Enums;
using ReadDirectoryTag.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ReadDirectoryTag
{
    public static class ReadModels
    {
        public static List<ModelsOutput> Outputs = new List<ModelsOutput>();
        private static List<ModelsOutput> CacheData = new List<ModelsOutput>();
        public static List<ModelsOutput> GetAll(string directoryPath)
        {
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
            var filePathSplited = path.Split(@"\", System.StringSplitOptions.RemoveEmptyEntries);

            string endsWith = "";
            if (path.Contains("\\MES.Domain"))
                endsWith = ".cs";
            else if (path.Contains("\\X.PagedList"))
                endsWith = "Models.cs";
            else
                endsWith = "ViewModels.cs";

            if ((path.EndsWith(endsWith) || (path.Contains("\\MES.Domain\\Commands") || path.Contains("\\MES.Domain\\DirectCommands")) &&
                filePathSplited.Last().Replace(".cs", "").StartsWith(filePathSplited[filePathSplited.Length - 2])) ||
                path.Contains("\\MES.Infra.Data.MongoClient\\ViewModels") || path.Contains("\\MES.Infra.Data.MongoClient\\SearchModels") || (path.Contains("\\MES.Application.Library\\Models")) || (path.Contains("\\MES.Application\\ViewModels")))
            {
                #region Building file path without developer system path dependency
                string relativePath = "";
                var relativePathArray = path.Split("\\", StringSplitOptions.RemoveEmptyEntries);
                int indexOfMES = Array.IndexOf(relativePathArray, "MES");

                if (indexOfMES > -1)
                    for (int i = Array.IndexOf(relativePathArray, "MES"); i < relativePathArray.Length; i++)
                        relativePath += $"/{relativePathArray[i]}";
                else
                    relativePath = path.Replace("\\", "/");
                #endregion

                var lines = File.ReadAllLines(path).AsParallel();

                var item = new ModelsOutput();

                int startingBrace = 0,
                    endingBrace = 0;

                string modelName = "",
                    inheritanceModelName = "",
                    nameSpace = "",
                    enumName = "";

                bool classFinded = false,
                    isForeignKey = false,
                    isEnum = false,
                    searchVisibility = true;

                for (int i = 0; i < lines.Count(); i++)
                {
                    var thisLine = lines.ElementAt(i).Trim();

                    if (thisLine.Contains("namespace"))
                        nameSpace = thisLine.Replace("namespace ", "").Trim();

                    if (string.IsNullOrWhiteSpace(nameSpace))
                        continue;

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

                            item = new ModelsOutput
                            {
                                Name = modelName,
                                Path = relativePath,
                                Namespace = nameSpace,
                                Properties = new List<ModelProperties>()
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

                    if (thisLine.Contains("[IgnoreProperty]"))
                    {
                        searchVisibility = false;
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
                                relType = SystemModelPropertyRelationType.None;
                                type = $"{enumName}|enumList";
                                isEnum = false;
                            }
                            else
                                relType = SystemModelPropertyRelationType.Many;
                        }
                        else
                        {
                            if (isEnum)
                            {
                                relType = SystemModelPropertyRelationType.None;
                                type = $"{type.Replace("?", "")}|enum";
                                isEnum = false;
                            }
                            else
                                relType = SystemModelPropertyRelationType.One;
                        }
                        item.Properties.Add(new ModelProperties
                        {
                            Name = itemArr[1],
                            Type = type,
                            RelationType = relType
                        });

                        if (!searchVisibility)
                            searchVisibility = true;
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
