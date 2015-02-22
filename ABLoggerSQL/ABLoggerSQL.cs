#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using AB.Logger.Objects;
using MongoDB.Bson;
using MongoDB.Driver;
using MongoDB.Driver.Builders;

namespace AB.Logger
{    
    public class ABLoggerSQL
    {
        /// <summary>
        /// Logger actions
        /// </summary>
        public enum Action { SELECT, INSERT, UPDATE, DELETE, OTHER };

        /// <summary>
        /// Default Mongo collection name
        /// </summary>
        public const string LoggerSQLCollectionName = "log_loggersql";

        /// <summary>
        /// Mongo collection for the logger
        /// </summary>
        private MongoCollection<LoggerSQL> _loggerSQL = null;

        /// <summary>
        /// Get or Set Application name to log
        /// </summary>
        public string Application { get; set; }

        /// <summary>
        /// Get or Set application Module name to log
        /// </summary>
        public string Module { get; set; }

        /// <summary>
        /// Get or Set Username to log
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// Get or Set Database name to log
        /// </summary>
        public string Database { get; set; }

        /// <summary>
        /// Get or Set ExpidrationDate to log
        /// </summary>
        public Nullable<DateTime> ExpirationDate { get; set; }

        /// <summary>
        /// Set default properties values
        /// </summary>
        private void SetDefaultProperties()
        {
            Application = null;
            Module = null;
            Username = null;
            Database = null;
            ExpirationDate = DateTime.UtcNow.AddMonths(6);
        }

        /// <summary>
        /// Initialize the SQL Logger
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        public ABLoggerSQL(string mongoConnectionString)
        {
            try
            {
                MongoServer loggersql_server = (new MongoClient(mongoConnectionString)).GetServer();
                MongoDatabase loggersql_database = loggersql_server.GetDatabase(MongoUrl.Create(mongoConnectionString).DatabaseName);
                _loggerSQL = loggersql_database.GetCollection<LoggerSQL>(LoggerSQLCollectionName);
                //create indexes
                if (!_loggerSQL.IndexExists("loggersql_whereid"))
                    _loggerSQL.CreateIndex("loggersql_whereid");
            }
            catch { }

            SetDefaultProperties();
        }

        /// <summary>
        /// Initialize the SQL Logger, set the default Username
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        public ABLoggerSQL(string mongoConnectionString, string username)
            : this(mongoConnectionString)
        {
            Username = username;
        }
        
        /// <summary>
        /// Initialize the SQL Logger, set the default Username and Application
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        public ABLoggerSQL(string mongoConnectionString, string username, string application)
            : this(mongoConnectionString, username)
        {
            Application = application;
        }

        /// <summary>
        /// Initialize the SQL Logger, set the default Username, Application and Module
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        public ABLoggerSQL(string mongoConnectionString, string username, string application, string module)
            : this(mongoConnectionString, username, application)
        {
            Module = module;
        }

        /// <summary>
        /// Initialize the SQL Logger, set the default Username, Application, Module and Database
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="database"></param>
        public ABLoggerSQL(string mongoConnectionString, string username, string application, string module, string database)
            : this(mongoConnectionString, username, application, module)
        {
            Database = database;
        }

        /// <summary>
        /// Initialize the SQL Logger, set the default Username, Database, Application, Module, Datbase and ExpirationDate
        /// </summary>
        /// <param name="mongoConnectionString"></param>
        /// <param name="username"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="database"></param>
        /// <param name="expirationdate"></param>
        public ABLoggerSQL(string mongoConnectionString, string username, string application, string module, string database, Nullable<DateTime> expirationdate)
            : this(mongoConnectionString, username, application, module, database)
        {
            ExpirationDate = expirationdate;
        }

        /// <summary>
        /// Log a database table change
        /// </summary>
        /// <param name="sqlaction"></param>
        /// <param name="username"></param>
        /// <param name="database"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Action sqlaction, string username, string database, string application, string module, string table, string whereid, string freezequery, string query, string freezeentity, string text, Nullable<DateTime> expirationdate)
        {
            string ret = null;

            if (_loggerSQL == null)
                return ret;

            if (username != null && username.Trim().CompareTo("") == 0 ||
                database != null && database.Trim().CompareTo("") == 0 ||
                application != null && application.Trim().CompareTo("") == 0 ||
                module != null && module.Trim().CompareTo("") == 0)
                return ret;

            if (whereid != null && whereid.Trim().CompareTo("") != 0 &&
                (database != null && database.Trim().CompareTo("") == 0 ||
                 table != null && table.Trim().CompareTo("") == 0))
                return ret;

            try
            {
                BsonDocument log = new BsonDocument();
                log.Add("loggersql_application", application);
                log.Add("loggersql_module", module);
                log.Add("loggersql_sqlaction", sqlaction.ToString());
                log.Add("loggersql_database",  database);
                log.Add("loggersql_table", table);
                log.Add("loggersql_whereid", whereid);
                log.Add("loggersql_freezequery", freezequery);
                log.Add("loggersql_query", query);
                log.Add("loggersql_freezeentity", freezeentity);
                log.Add("loggersql_text", text);
                log.Add("loggersql_username", username);
                log.Add("loggersql_datetime", DateTime.UtcNow);
                log.Add("loggersql_expirationdate", expirationdate);
                _loggerSQL.Save(log);

                ret = log["_id"].ToString();
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Log a database table change, use default Username
        /// </summary>
        /// <param name="sqlevent"></param>
        /// <param name="database"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Action sqlevent, string database, string application, string module, string table, string whereid, string freezequery, string query, string freezeentity, string text, Nullable<DateTime> expirationdate)
        {
            return Log(sqlevent, Username, database, application, module, table, whereid, freezequery, query, freezeentity, text, expirationdate);
        }

        /// <summary>
        /// Log a database table change, use default Username and Database
        /// </summary>
        /// <param name="sqlevent"></param>
        /// <param name="application"></param>
        /// <param name="module"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Action sqlevent, string application, string module, string table, string whereid, string freezequery, string query, string freezeentity, string text, Nullable<DateTime> expirationdate)
        {
            return Log(sqlevent, Username, Database, application, module, table, whereid, freezequery, query, freezeentity, text, expirationdate);
        }

        /// <summary>
        /// Log a database table change, use default Username, Database and Application
        /// </summary>
        /// <param name="sqlevent"></param>
        /// <param name="module"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Action sqlevent, string module, string table, string whereid, string freezequery, string query, string freezeentity, string text, Nullable<DateTime> expirationdate)
        {
            return Log(sqlevent, Username, Database, Application, module, table, whereid, freezequery, query, freezeentity, text, expirationdate);
        }

        /// <summary>
        /// Log a database table change, use default Username, Database, Application and Module
        /// </summary>
        /// <param name="sqlevent"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public string Log(Action sqlevent, string table, string whereid, string freezequery, string query, string freezeentity, string text, Nullable<DateTime> expirationdate)
        {
            return Log(sqlevent, Username, Database, Application, Module, table, whereid, freezequery, query, freezeentity, text, expirationdate);
        }

        /// <summary>
        /// Log a database table change, use default Username, Database, Application, Module and ExpirationData
        /// </summary>
        /// <param name="sqlevent"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <param name="freezequery"></param>
        /// <param name="query"></param>
        /// <param name="freezeentity"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public string Log(Action sqlevent, string table, string whereid, string freezequery, string query, string freezeentity, string text)
        {
            return Log(sqlevent, Username, Database, Application, Module, table, whereid, freezequery, query, freezeentity, text, ExpirationDate);
        }

        /// <summary>
        /// Remove the selected log
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public bool Remove(string id)
        {
            bool ret = false;

            if (_loggerSQL == null)
                return false;

            if (id.Trim().CompareTo("") == 0)
                return false;

            try
            {
                _loggerSQL.Remove(Query.EQ("_id", new ObjectId(id)));

                ret = true;
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Update expiration date
        /// </summary>
        /// <param name="id"></param>
        /// <param name="expirationdate"></param>
        /// <returns></returns>
        public bool UpdateExpirationDate(string id, Nullable<DateTime> expirationdate)
        {
            bool ret = false;

            if (_loggerSQL == null)
                return false;

            if (id.Trim().CompareTo("") == 0)
                return false;

            try
            {
                _loggerSQL.FindAndModify(new FindAndModifyArgs()
                {
                    Query = Query.EQ("_id", new ObjectId(id)),
                    SortBy = SortBy.Null,
                    Update = Update.Set("loggersql_expirationdate", expirationdate)
                });
                
                ret = true;
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Update text
        /// </summary>
        /// <param name="id"></param>
        /// <param name="text"></param>
        /// <returns></returns>
        public bool UpdateText(string id, string text)
        {
            bool ret = false;

            if (_loggerSQL == null)
                return false;

            if (id.Trim().CompareTo("") == 0)
                return false;

            try
            {
                _loggerSQL.FindAndModify(new FindAndModifyArgs()
                {
                    Query = Query.EQ("_id", new ObjectId(id)),
                    SortBy = SortBy.Null,
                    Update = Update.Set("loggersql_text", text)
                });

                ret = true;
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Get logged SQL that matches selected criteria
        /// </summary>
        /// <param name="criteria"></param>
        /// <returns></returns>
        public IEnumerable<LoggerSQL> GetLogs(Expression<Func<LoggerSQL, bool>> criteria)
        {
            IEnumerable<LoggerSQL> ret = Enumerable.Empty<LoggerSQL>();
            
            if (_loggerSQL == null)
                return ret;

            try
            {
                MongoCursor<LoggerSQL> loggersqlt = _loggerSQL.Find(Query<LoggerSQL>.Where(criteria)).SetSortOrder(SortBy.Ascending("loggersql_datetime"));
                ret = loggersqlt.ToList<LoggerSQL>();
                ret.ToList().ForEach(r => r._idstring = r._id.ToString());
            }
            catch { }

            return ret;
        }

        /// <summary>
        /// Get logged SQL that matches selected criteria
        /// </summary>
        /// <param name="database"></param>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <returns></returns>
        public IEnumerable<LoggerSQL> GetLogs(string database, string table, string whereid)
        {
            IEnumerable<LoggerSQL> ret = Enumerable.Empty<LoggerSQL>();

            if (_loggerSQL == null)
                return ret;

            if (database.Trim().CompareTo("") == 0 ||
                table.Trim().CompareTo("") == 0 ||
                whereid.Trim().CompareTo("") == 0)
                return ret;

            ret = GetLogs(r =>
                r.loggersql_database == database.Trim() &&
                r.loggersql_table == table.Trim() &&
                r.loggersql_whereid == whereid.Trim());

            return ret;
        }

        /// <summary>
        /// Get logged SQL that matches selected criteria, using default Database
        /// </summary>
        /// <param name="table"></param>
        /// <param name="whereid"></param>
        /// <returns></returns>
        public IEnumerable<LoggerSQL> GetLogs(string table, string whereid)
        { 
            return GetLogs(Database, table, whereid);
        }

        /// <summary>
        /// Purge logged records with expiration date passed
        /// </summary>
        public bool Purge()
        {
            bool ret = false;

            try
            {
                _loggerSQL.Remove(Query.And(
                    Query.LT("loggersql_expirationdate", DateTime.UtcNow)
                    ));

                ret = true;
            }
            catch { }

            return ret;
        }

    }

}
