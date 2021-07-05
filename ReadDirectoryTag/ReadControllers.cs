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
            foreach (string fileName in fileEntries.AsParallel())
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
                var controllerName = lastSection.Replace("Controller.cs", "");

                var lines = File.ReadAllLines(path).AsParallel();
                for (int i = 0; i < lines.Count(); i++)
                {
                    var ll = lines.ElementAt(i).Trim();

                    string actionMethod = "";
                    if (!(ll.Contains("[HttpGet") || ll.Contains("[HttpPost")))
                        continue;
                    else
                    {
                        if (ll.Contains("[HttpGet]"))
                            actionMethod = "Get";
                        else
                            actionMethod = "Post";
                    }
                    i++;

                    var displayName = "";
                    var actionNameLine = lines.ElementAt(i).Trim();

                    while (!actionNameLine.Contains("public"))
                    {
                        if (actionNameLine.Contains("[Display(Name ="))
                            displayName = actionNameLine.Replace("[Display(Name = \"", "").Replace("\")]", "");

                        i++;
                        actionNameLine = lines.ElementAt(i).Trim();
                    }

                    var item = new ControllerOutput { ControllerName = controllerName };

                    var actionLineSplitted = actionNameLine.Split('(')[0].Split(" ");
                    item.ActionName = actionLineSplitted[actionLineSplitted.Length - 1];

                    if (string.IsNullOrWhiteSpace(displayName))
                        item.DisplayName = item.ActionName;
                    else
                        item.DisplayName = displayName;

                    if ((item.ActionName.Contains("Edit") || displayName.Contains("Edit")) && actionMethod.Equals("Get"))
                        item.Type = (byte)SystemRouteTypes.GetUpdate;
                    else if ((item.ActionName.Contains("Edit") || displayName.Contains("Edit")) && actionMethod.Equals("Post"))
                        item.Type = (byte)SystemRouteTypes.PostUpdate;
                    else if ((item.ActionName.Contains("Create") || displayName.Contains("Create")) && actionMethod.Equals("Get"))
                        continue;
                    else if ((item.ActionName.Contains("Create") || displayName.Contains("Create")) && actionMethod.Equals("Post"))
                        item.Type = (byte)SystemRouteTypes.Create;
                    else if (item.ActionName.Contains("Delete") || item.ActionName.Contains("Remove") || displayName.Contains("Delete"))
                        item.Type = (byte)SystemRouteTypes.Delete;
                    else if (actionMethod.Equals("Get"))
                        item.Type = (byte)SystemRouteTypes.Read;
                    else
                        item.Type = (byte)SystemRouteTypes.Other;

                    Outputs.Add(item);
                }
            }

        }
    }
}
