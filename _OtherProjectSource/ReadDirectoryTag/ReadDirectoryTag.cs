using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using Microsoft.Data.SqlClient;

namespace ReadDirectoryTag
{
    public static class ReadAndInsertTag

    {
        public static List<Tuple<string, byte, byte>> TagList = new List<Tuple<string, byte, byte>>();
        private static string DirectoryPath { get; set; }
        private static string FileSuffix { get; set; }
        private static string TagName { get; set; }
        private static string OpenTag { get; set; }
        private static string CloseTag { get; set; }
        private static byte PhraseType { get; set; }
        private static byte SystemType { get; set; }

        public class InputData
        {
            public string DirectoryPath { get; set; }
            public string FileSuffix { get; set; }
            public string TagName { get; set; }
            public string OpenTag { get; set; }
            public string CloseTag { get; set; }
            public byte PhraseType { get; set; }
            public byte SystemType { get; set; }
        }
        public static List<OutputModel> ReadWrite(List<InputData> InputListData,
             string connectionString, string tableName, string phraseFieldName, string languageFieldName, string typeFieldName, string systemTypeFieldName, List<long> languageList)
        {
            var outputData = new List<OutputModel>();

            foreach (InputData id in InputListData)
                Read(id.DirectoryPath, id.FileSuffix, id.TagName, id.OpenTag, id.CloseTag, id.PhraseType, id.SystemType);

            var sqlCommand = new SqlCommand("", new SqlConnection(connectionString));
            string columnName = $"[{phraseFieldName}],[{typeFieldName}]";

            if (languageList.Any())
                columnName += $",[{languageFieldName}]";
            sqlCommand.CommandText = $"Select {columnName} From {tableName}";

            var sqlAdaptor = new SqlDataAdapter(sqlCommand);
            TranslationDataSet ds = new TranslationDataSet();

            ds.SystemTranslate.Columns.Add(new System.Data.DataColumn(phraseFieldName, typeof(string)));
            ds.SystemTranslate.Columns.Add(new System.Data.DataColumn(typeFieldName, typeof(byte)));
            ds.SystemTranslate.Columns.Add(new System.Data.DataColumn(systemTypeFieldName, typeof(byte)));
            ds.SystemTranslate.Columns.Add(new System.Data.DataColumn(languageFieldName, typeof(long)));

            sqlAdaptor.Fill(ds.SystemTranslate);
            var dt = ds.SystemTranslate;

            foreach (Tuple<string, byte, byte> phrase in TagList)
            {
                if (string.IsNullOrWhiteSpace(phrase.Item1))
                    continue;

                if (!dt.Any(o => o[phraseFieldName].ToString() == phrase.Item1 && (byte)o[typeFieldName] == phrase.Item2 && languageList.Contains((long)o[languageFieldName])))
                {
                    for (int i = 0; i < languageList.Count(); i++)
                    {
                        outputData.Add(new OutputModel
                        {
                            Key = phrase.Item1,
                            LanguageId = languageList[i],
                            Type = phrase.Item2,
                            SystemType = phrase.Item3
                        });
                    }
                }
            }
          
            
            ds.Dispose();
            return outputData ;
        }

        public static List<Tuple<string, byte, byte>> Read(string directoryPath, string fileSuffix, string tagName, string openTag, string closeTag, byte phraseType, byte systemType)
        {

            if (Directory.Exists(directoryPath))
            {
                DirectoryPath = directoryPath;
                FileSuffix = fileSuffix;
                TagName = tagName;
                OpenTag = openTag;
                CloseTag = closeTag;
                PhraseType = phraseType;
                SystemType = systemType;
                // This path is a directory
                ProcessDirectory(directoryPath);
            }

            return TagList;
        }
        // Process all files in the directory passed in, recurse on any directories
        // that are found, and process the files they contain.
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

        // Insert logic for processing found files here.
        private static void ProcessFile(string path)
        {
            if (path.EndsWith($".{FileSuffix}"))
            {
                foreach (var line in File.ReadAllLines(path).AsParallel())
                {
                    var ll = line.Trim();
                    if (ll.Length <= TagName.Length)
                        continue;

                    string[] tagNames = TagName.Split('%');

                    bool existsPhrase = true;
                    foreach (var s in tagNames)
                        if (!ll.Contains(s))
                        {
                            existsPhrase = false;
                            break;
                        }

                    if (existsPhrase)
                    {
                        bool eol = false;
                        int beginTagIndex = 0;
                        int beginTagVlaueIndex = 0;
                        int endTagVlaueIndex = 0;
                        while (eol == false)
                        {
                            beginTagIndex = ll.IndexOf(tagNames.Last(), beginTagIndex > 0 ? beginTagIndex + tagNames.Last().Length : 0);
                            beginTagVlaueIndex = ll.IndexOf(OpenTag, beginTagIndex);
                            if (beginTagVlaueIndex != -1)
                            {
                                endTagVlaueIndex = ll.IndexOf(CloseTag, beginTagVlaueIndex + 1);
                                if (endTagVlaueIndex != -1)
                                {
                                    string t = ll.Substring(beginTagVlaueIndex + OpenTag.Length, endTagVlaueIndex - beginTagVlaueIndex - CloseTag.Length);
                                    if (!TagList.Any(o => o.Item1 == t))
                                        TagList.Add(new Tuple<string, byte, byte>(t, PhraseType, SystemType));
                                }
                                else
                                {
                                    break;
                                }
                            }
                            if (ll.IndexOf(TagName, endTagVlaueIndex) == -1 || beginTagVlaueIndex == -1)
                            {
                                eol = true;
                            }
                        }
                    }
                }
            }

        }
    }


    public class OutputModel
    {
        public string Key { get; set; }
        public long LanguageId { get; set; }
        public byte Type { get; set; }
        public byte SystemType { get; set; }

    }
}


