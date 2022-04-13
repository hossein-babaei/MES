using MES.Application.Library.Enums;
using ReadDirectoryTag.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ReadDirectoryTag
{
    public static class ReadControllers
    {
        public static List<ControllerOutput> Outputs = new List<ControllerOutput>();
        public static List<ControllerOutput> GetAll(string directoryPath)
        {
            ProcessDirectory(directoryPath);
            return Outputs;
        }

        private static void ProcessDirectory(string targetDirectory)
        {
            // Process the list of files found in the directory.
            string[] fileEntries = Directory.GetFiles(targetDirectory);
            foreach (string fileName in fileEntries.Where(o => !o.Contains("SecurityController")).AsParallel())
                ProcessFile(fileName);

            // Recurse into subdirectories of this directory.
            string[] subdirectoryEntries = Directory.GetDirectories(targetDirectory);
            foreach (string subdirectory in subdirectoryEntries.AsParallel())
                ProcessDirectory(subdirectory);
        }

        private static void ProcessFile(string path)
        {
            if (path.EndsWith("Controller.cs"))
            {
                var arr = path.Split("\\");
                var lastSection = arr[^1];
                string controllerName = lastSection.Replace("Controller.cs", "");

                var lines = File.ReadAllLines(path).AsParallel();
                string moduleName = "";
                string subModuleName = "";
                string subModuleShortName = "";
                for (int i = 0; i < lines.Count(); i++)
                {
                    string type = "";

                    var ll = lines.ElementAt(i).Trim();
                    if (ll.StartsWith("//"))
                        continue;

                    if (ll.Contains("[Module"))
                        moduleName = ll.Replace("[Module(\"", "").Replace("\")]", "");

                    if (ll.Contains("[SubModule"))
                    {
                        var subArr = ll.Replace("[SubModule(\"", "").Replace(")]", "").Replace("\"", "").Split(',');
                        subModuleName = subArr[0].Trim();
                        subModuleShortName = subArr[1].Trim();
                    }

                    if (!ll.Contains("[ActionType"))
                        continue;
                    else
                        type = ll.Replace("[ActionType(SystemRouteTypes.", "").Replace(")]", "");

                    i++;

                    string displayName = "";
                    string functionName = "";
                    string modelName = "";
                    string actionModuleName = "";
                    string actionSubModuleName = "";
                    string actionSubModuleShortName = "";
                    string actionNameLine = lines.ElementAt(i).Trim();

                    while (!actionNameLine.Contains("public"))
                    {
                        if (actionNameLine.Contains("[Display(Name ="))
                            displayName = actionNameLine.Replace("[Display(Name = \"", "").Replace("\")]", "");

                        if (actionNameLine.Contains("[ActionFunction("))
                        {
                            if (actionNameLine.Contains(","))
                            {
                                var funcArr = actionNameLine.Replace("[ActionFunction(\"", "").Replace("\")]", "").Replace("\"", "").Split(',');
                                functionName = funcArr[0];
                                modelName = funcArr[1].Trim();
                            }
                            else
                                functionName = actionNameLine.Replace("[ActionFunction(\"", "").Replace("\")]", "");
                        }

                        if (actionNameLine.Contains("[Module"))
                            actionModuleName = actionNameLine.Replace("[Module(\"", "").Replace("\")]", "");

                        if (actionNameLine.Contains("[SubModule"))
                        {
                            var subArr = actionNameLine.Replace("[SubModule(\"", "").Replace("\")]", "").Replace("\"", "").Split(',');
                            actionSubModuleName = subArr[0].Trim();
                            actionSubModuleShortName = subArr[1].Trim();
                        }

                        i++;
                        actionNameLine = lines.ElementAt(i).Trim();
                    }

                    var item = new ControllerOutput 
                    { 
                        ControllerName = controllerName,
                        ModuleName = string.IsNullOrWhiteSpace(actionModuleName) ? moduleName : actionModuleName,
                        SubModuleName = string.IsNullOrWhiteSpace(actionSubModuleName) ? subModuleName : actionSubModuleName,
                        SubModuleShortName = string.IsNullOrWhiteSpace(actionSubModuleShortName) ? subModuleShortName : actionSubModuleShortName,
                        FunctionName = functionName,
                        ModelName = modelName
                    };

                    var actionLineSplitted = actionNameLine.Split('(')[0].Split(" ");
                    item.ActionName = actionLineSplitted[actionLineSplitted.Length - 1];

                    if (string.IsNullOrWhiteSpace(displayName))
                        item.DisplayName = item.ActionName;
                    else
                        item.DisplayName = displayName;

                    if (type == "GetUpdate")
                        item.Type = SystemRouteTypes.GetUpdate;
                    else if (type == "PostUpdate")
                        item.Type = SystemRouteTypes.PostUpdate;
                    else if (type == "Create")
                        item.Type = SystemRouteTypes.Create;
                    else if (type == "Delete")
                        item.Type = SystemRouteTypes.Delete;
                    else if (type == "Read")
                        item.Type = SystemRouteTypes.Read;
                    else if (type == "Execute")
                        item.Type = SystemRouteTypes.Execute;
                    else
                        item.Type = SystemRouteTypes.Other;

                    Outputs.Add(item);
                }
            }

        }
    }
}
