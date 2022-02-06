using MongoDB.Bson;
using System.Collections.Generic;

namespace MES.Infra.Data.MongoClient
{
    public static class MongoViews
    {
        public static List<(string Name, BsonDocument Command)> LogMonitor_View()
        {

            var logMonitorView = new BsonDocument()
                 .Add("create", "LogMonitor_view")
                 .Add("viewOn", "MesLog")
                 .Add("pipeline", new BsonArray() {
                                     new BsonDocument()
                                     .Add("$match", new BsonDocument().Add("Properties.EventType", new BsonDocument().Add("$exists", true))),
                                     new BsonDocument()
                                     .Add("$project", new BsonDocument()
                                                          .Add("Path", "$Properties.Path")
                                                          .Add("_id", true)
                                                          .Add("Level", true)
                                                          .Add("UtcTimeStamp", true)
                                                          .Add("RenderedMessage", true)
                                                          .Add("EventType", "$Properties.EventType")
                                                          .Add("UserId", "$Properties.UserId")
                                                          .Add("ActionId", "$Properties.UserId")),
                                     new BsonDocument()
                                     .Add("$lookup", new BsonDocument()
                                                         .Add("from", "SystemUser")
                                                         .Add("localField", "UserId")
                                                         .Add("foreignField", "UserId")
                                                         .Add("as", "Users")),
                                     new BsonDocument()
                                     {
                                         {
                                             "$lookup", new BsonDocument
                                             {
                                                 { "from", "SystemSecurityRoutes_view" },
                                                 { "let", new BsonDocument { { "path", "$Path" } } },
                                                 { "pipeline",
                                                     new BsonArray
                                                     {
                                                         new BsonDocument
                                                         {
                                                             {
                                                                 "$match",
                                                                 new BsonDocument
                                                                 {
                                                                     {
                                                                         "$expr",
                                                                         new BsonDocument
                                                                         {
                                                                             { "$eq", new BsonArray{ { "$Path" }, { "$$path" } } }
                                                                         }
                                                                     }
                                                                 }
                                                             }
                                                         }
                                                     }
                                                 },
                                                 { "as", "Result" }
                                             }
                                         }
                                     },
                                     new BsonDocument()
                                     .Add("$project", new BsonDocument()
                                                          .Add("_id", true)
                                                          .Add("Level", true)
                                                          .Add("UtcTimeStamp", true)
                                                          .Add("RenderedMessage", true)
                                                          .Add("EventType", true)
                                                          .Add("UserId", true)
                                                          .Add("ActionId", true)
                                                          .Add("Path", true)
                                                          .Add("FunctionId", new BsonDocument().Add("$first", "$Result.FunctionId"))
                                                          .Add("FunctionName", new BsonDocument().Add("$first", "$Result.FunctionName"))
                                                          .Add("SubModuleId", new BsonDocument().Add("$first", "$Result.SubModuleId"))
                                                          .Add("SubModuleName", new BsonDocument().Add("$first", "$Result.SubModuleName"))
                                                          .Add("ModuleId", new BsonDocument().Add("$first", "$Result.ModuleId"))
                                                          .Add("ModuleName", new BsonDocument().Add("$first", "$Result.ModuleName"))
                                                          .Add("UserFullname", new BsonDocument()
                                                                                   .Add("$cond", new BsonDocument()
                                                                                                     .Add("if", new BsonDocument()
                                                                                                                    .Add("$eq", new BsonArray()
                                                                                                                                    {
                                                                                                                                        new BsonDocument().Add("$first", "$Users.Firstname"),
                                                                                                                                        "undefined"
                                                                                                                                    })
                                                                                                                    )
                                                                                                     .Add("then", "Anonymous")
                                                                                                     .Add("else", new BsonDocument()
                                                                                                                      .Add("$concat", new BsonArray()
                                                                                                                                          {
                                                                                                                                                new BsonDocument().Add("$first", "$Users.Firstname"),
                                                                                                                                                " ",
                                                                                                                                                new BsonDocument().Add("$first", "$Users.Lastname")
                                                                                                                                          }
                                                                                                                      ))
                                                                                                     ))
                                                                                   )

                 });

            var systemSecurityRoutesView = new BsonDocument
            {
                { "create", "SystemSecurityRoutes_view" },
                { "viewOn", "SystemSecurityRoutes" },
                { "pipeline",
                    new BsonArray
                    {
                        new BsonDocument
                        {
                            {
                                "$lookup", new BsonDocument
                                {
                                    { "from", "SystemFunction" },
                                    { "localField", "FunctionId" },
                                    { "foreignField", "FunctionId" },
                                    { "as", "Functions" }
                                }
                            }
                        },
                        new BsonDocument
                        {
                            {
                                "$project", new BsonDocument
                                {
                                    { "ActionName", true },
                                    { "ControllerName", true },
                                    { "FunctionId", true },
                                    { "FunctionName", new BsonDocument { { "$first", "$Functions.Name" } } },
                                    { "SubModuleId", new BsonDocument { { "$first", "$Functions.SubModuleId" } } },
                                    { "Path",
                                        new BsonDocument
                                        {
                                            { "$concat",
                                                new BsonArray
                                                {
                                                    { "/" },
                                                    { "$ControllerName" },
                                                    { "/" },
                                                    { "$ActionName" }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        },
                        new BsonDocument
                        {
                            {
                                "$lookup", new BsonDocument
                                {
                                    { "from", "SystemSubModule" },
                                    { "localField", "SubModuleId" },
                                    { "foreignField", "SubModuleId" },
                                    { "as", "SubModules" }
                                }
                            }
                        },
                        new BsonDocument
                        {
                            {
                                "$project", new BsonDocument
                                {
                                    { "ActionName", true },
                                    { "ControllerName", true },
                                    { "FunctionId", true },
                                    { "FunctionName", true },
                                    { "SubModuleId", true },
                                    { "SubModuleName", new BsonDocument { { "$first", "$SubModules.Name" } } },
                                    { "ModuleId", new BsonDocument { { "$first", "$SubModules.ModuleId" } } },
                                    { "Path",
                                        new BsonDocument
                                        {
                                            { "$cond",
                                                new BsonDocument
                                                {
                                                    {
                                                        "if",
                                                        new BsonDocument
                                                        {
                                                            {
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    { "$Path" },
                                                                    { "/Home/Index" }
                                                                }
                                                            }
                                                        }
                                                    },
                                                    { "then", "/" },
                                                    { "else", "$Path" }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        },
                        new BsonDocument
                        {
                            {
                                "$lookup", new BsonDocument
                                {
                                    { "from", "SystemModule" },
                                    { "localField", "ModuleId" },
                                    { "foreignField", "ModuleId" },
                                    { "as", "Modules" }
                                }
                            }
                        },
                        new BsonDocument
                        {
                            {
                                "$project", new BsonDocument
                                {
                                    { "ActionName", true },
                                    { "ControllerName", true },
                                    { "Path", true },
                                    { "FunctionId",
                                        new BsonDocument
                                        {
                                            { "$cond",
                                                new BsonDocument
                                                {
                                                    {
                                                        "if",
                                                        new BsonDocument
                                                        {
                                                            {
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    { "$FunctionId" },
                                                                    { "null" }
                                                                }
                                                            }
                                                        }
                                                    },
                                                    { "then", "0" },
                                                    { "else", "$FunctionId" }
                                                }
                                            }
                                        }
                                    },
                                    { "FunctionName",
                                        new BsonDocument
                                        {
                                            { "$cond",
                                                new BsonDocument
                                                {
                                                    {
                                                        "if",
                                                        new BsonDocument
                                                        {
                                                            {
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    { "$FunctionId" },
                                                                    { "null" }
                                                                }
                                                            }
                                                        }
                                                    },
                                                    { "then", "---" },
                                                    { "else", "$FunctionName" }
                                                }
                                            }
                                        }
                                    },
                                    { "SubModuleId",
                                        new BsonDocument
                                        {
                                            { "$cond",
                                                new BsonDocument
                                                {
                                                    {
                                                        "if",
                                                        new BsonDocument
                                                        {
                                                            {
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    { "$SubModuleId" },
                                                                    { "undefined" }
                                                                }
                                                            }
                                                        }
                                                    },
                                                    { "then", "0" },
                                                    { "else", "$SubModuleId" }
                                                }
                                            }
                                        }
                                    },
                                    { "SubModuleName",
                                        new BsonDocument
                                        {
                                            { "$cond",
                                                new BsonDocument
                                                {
                                                    {
                                                        "if",
                                                        new BsonDocument
                                                        {
                                                            {
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    { "$SubModuleId" },
                                                                    { "undefined" }
                                                                }
                                                            }
                                                        }
                                                    },
                                                    { "then", "---" },
                                                    { "else", "SubModuleName" }
                                                }
                                            }
                                        }
                                    },
                                    { "ModuleId",
                                        new BsonDocument
                                        {
                                            { "$cond",
                                                new BsonDocument
                                                {
                                                    {
                                                        "if",
                                                        new BsonDocument
                                                        {
                                                            {
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    { "$ModuleId" },
                                                                    { "undefined" }
                                                                }
                                                            }
                                                        }
                                                    },
                                                    { "then", "0" },
                                                    { "else", "$ModuleId" }
                                                }
                                            }
                                        }
                                    },
                                    { "ModuleName",
                                        new BsonDocument
                                        {
                                            { "$cond",
                                                new BsonDocument
                                                {
                                                    {
                                                        "if",
                                                        new BsonDocument
                                                        {
                                                            {
                                                                "$eq",
                                                                new BsonArray
                                                                {
                                                                    { new BsonDocument { { "$first", "$Modules.Name" } } },
                                                                    { "undefined" }
                                                                }
                                                            }
                                                        }
                                                    },
                                                    { "then", "---" },
                                                    { "else", new BsonDocument { { "$first", "$Modules.Name" } } }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            };

            return new List<(string Name, BsonDocument Command)>
            {
               new ("LogMonitor_view", logMonitorView),
               new ("SystemSecurityRoutes_view", systemSecurityRoutesView)
            };
        }
    }
}
