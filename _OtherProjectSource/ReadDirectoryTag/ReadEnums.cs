using ReadDirectoryTag.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace ReadDirectoryTag
{
    public static class ReadEnums
    {
        public static List<EnumsOutput> Outputs = new List<EnumsOutput>();
        public static List<EnumsOutput> GetAll(string directoryPath)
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
            if (path.EndsWith(".cs"))
            {
                var lines = File.ReadAllLines(path).AsParallel();

                string enumName = "";
                var item = new EnumsOutput();
                bool enumFinded = false;
                int valueCounter = 0;

                for (int i = 0; i < lines.Count(); i++)
                {
                    if (!enumFinded)
                    {
                        var ll = lines.ElementAt(i).Trim();
                        if (!ll.Contains("public enum "))
                            continue;
                        else
                        {
                            enumName = ll.Replace("public enum ", "");
                            item = new EnumsOutput
                            {
                                Name = enumName,
                                Values = new List<EnumValue>()
                            };
                            enumFinded = true;
                            continue;
                        }
                    }


                    var thisLine = lines.ElementAt(i).Trim();

                    if (thisLine.StartsWith("{") || thisLine.StartsWith("///") || thisLine.StartsWith("//") || thisLine.Equals(string.Empty))
                        continue;

                    if (thisLine.Trim().StartsWith("}"))
                    {
                        valueCounter = 0;
                        enumFinded = false;
                        Outputs.Add(item);
                        continue;
                    }

                    var itemValue = new EnumValue();

                    if (thisLine.Contains("//"))
                    {
                        thisLine = thisLine.Split("//")[0];
                    }

                    if (thisLine.Contains("="))
                    {
                        var itemValArr = thisLine.Replace(" ", "").Split("=");

                        itemValue.EnumValName = itemValArr[0];
                        itemValue.EnumValValue = Convert.ToInt32(itemValArr[1].Replace(",", ""));

                        valueCounter = itemValue.EnumValValue;
                    }
                    else
                    {
                        itemValue.EnumValName = thisLine.Replace(" ", "").Replace(",", "");
                        itemValue.EnumValValue = valueCounter;
                        valueCounter++;
                    }

                    item.Values.Add(itemValue);

                }
            }
        }
    }
}
