#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using NCrontab;
using System;
using System.Configuration;
using System.IO;

namespace AB.Logger.Service
{
#if NETFRAMEWORK
    public class ServiceWorker
#else
    public class ServiceWorker : AB.Service.ABServiceBase
#endif
    {
        private readonly log4net.ILog log = null;

        private readonly string loggerEventsConnectionString = "";
        private readonly string loggerSQLConnectionString = "";

        private readonly bool loggerEventsPurgeEnabled = false;
        private readonly string loggerEventsPurgeCronTab = "";
        private DateTime loggerEventsPurgeNextOccurrence = DateTime.Now;

        private readonly bool loggerSQLPurgeEnabled = false;
        private readonly string loggerSQLPurgeCronTab = "";
        private DateTime loggerSQLPurgeNextOccurrence = DateTime.Now;

        private readonly bool loggerEventsPurgeFullEnabled = false;
        private readonly string loggerEventsPurgeFullCronTab = "";
        private DateTime loggerEventsPurgeFullNextOccurrence = DateTime.Now;
        private readonly int loggerEventsPurgeFullDays = -1;

        private readonly bool loggerSQLPurgeFullEnabled = false;
        private readonly string loggerSQLPurgeFullCronTab = "";
        private DateTime loggerSQLPurgeFullNextOccurrence = DateTime.Now;
        private readonly int loggerSQLPurgeFullDays = -1;

        private ABLoggerEvents loggerevents = null;
        private ABLoggerSQL loggersql = null;

        public ServiceWorker()
        {
            //set current working directory and load logger files
            Directory.SetCurrentDirectory(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location));
            log4net.Config.XmlConfigurator.Configure(new FileInfo("Config.log4net"));
            log = log4net.LogManager.GetLogger("MainLogger");

#if !NETFRAMEWORK
            ServiceManager = new AB.Service.ABServiceManager(60, Do);
#endif

            loggerEventsConnectionString = ConfigurationManager.AppSettings["loggerEventsConnectionString"];
            loggerSQLConnectionString = ConfigurationManager.AppSettings["loggerSQLConnectionString"];
            loggerevents = new ABLoggerEvents(loggerEventsConnectionString);
            loggersql = new ABLoggerSQL(loggerSQLConnectionString);

            loggerEventsPurgeEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["loggerEventsPurgeEnabled"]);
            loggerEventsPurgeCronTab = ConfigurationManager.AppSettings["loggerEventsPurgeCronTab"];

            loggerSQLPurgeEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["loggerSQLPurgeEnabled"]);
            loggerSQLPurgeCronTab = ConfigurationManager.AppSettings["loggerSQLPurgeCronTab"];

            loggerEventsPurgeFullEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["loggerEventsPurgeFullEnabled"]);
            loggerEventsPurgeFullCronTab = ConfigurationManager.AppSettings["loggerEventsPurgeFullCronTab"];
            loggerEventsPurgeFullDays = Convert.ToInt16(ConfigurationManager.AppSettings["loggerEventsPurgeFullDays"]);

            loggerSQLPurgeFullEnabled = Convert.ToBoolean(ConfigurationManager.AppSettings["loggerSQLPurgeFullEnabled"]);
            loggerSQLPurgeFullCronTab = ConfigurationManager.AppSettings["loggerSQLPurgeFullCronTab"];
            loggerSQLPurgeFullDays = Convert.ToInt16(ConfigurationManager.AppSettings["loggerSQLPurgeFullDays"]);
        }

        public void Do()
        {
            log.Info("starting...");

            if (loggerEventsPurgeNextOccurrence < DateTime.Now || loggerEventsPurgeNextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(loggerEventsPurgeCronTab);
                loggerEventsPurgeNextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));
                LoggerEventsPurge();
            }

            if (loggerSQLPurgeNextOccurrence < DateTime.Now || loggerSQLPurgeNextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(loggerSQLPurgeCronTab);
                loggerSQLPurgeNextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));
                LoggerSQLPurge();
            }

            if (loggerEventsPurgeFullNextOccurrence < DateTime.Now || loggerEventsPurgeFullNextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(loggerEventsPurgeFullCronTab);
                loggerEventsPurgeFullNextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));
                LoggerEventsPurgeFull();
            }

            if (loggerSQLPurgeFullNextOccurrence < DateTime.Now || loggerSQLPurgeFullNextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(loggerSQLPurgeFullCronTab);
                loggerSQLPurgeFullNextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));
                LoggerSQLPurgeFull();
            }
        }

        /// <summary>
        /// Purge old logged Events
        /// </summary>
        private void LoggerEventsPurge()
        {
            log.Info("LoggerEvents Purge, starting...");
            try
            {
                loggerevents.Purge();
            }
            catch
            {
                log.Error("Exception happened running LoggerEvents Purge.");
            }
        }

        /// <summary>
        /// Purge old logged SQL
        /// </summary>
        private void LoggerSQLPurge()
        {
            log.Info("LoggerSQL Purge, starting...");
            try
            {
                loggersql.Purge();
            }
            catch
            {
                log.Error("Exception happened running LoggerSQL Purge.");
            }
        }

        /// <summary>
        /// PurgeFull old logged Events
        /// </summary>
        private void LoggerEventsPurgeFull()
        {
            log.Info("LoggerEvents PurgeFull, starting...");
            try
            {
                loggerevents.PurgeFull(loggerEventsPurgeFullDays);
            }
            catch
            {
                log.Error("Exception happened running LoggerEvents PurgeFull.");
            }
        }

        /// <summary>
        /// PurgeFull old logged SQL
        /// </summary>
        private void LoggerSQLPurgeFull()
        {
            log.Info("LoggerSQL PurgeFull, starting...");
            try
            {
                loggersql.PurgeFull(loggerSQLPurgeFullDays);
            }
            catch
            {
                log.Error("Exception happened running LoggerSQL PurgeFull.");
            }
        }
    }
}
