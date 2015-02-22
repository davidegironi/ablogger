#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Configuration;
using System.IO;
using AB.Logger;
using AB.Logger.Objects;
using NCrontab;

namespace AB.Logger.Service
{
    public class ServiceWorker
    {
        private DateTime nextOccurrence = DateTime.Now;
        
        private readonly log4net.ILog log = null;

        private readonly string loggerEventsConnectionString = "";
        private readonly string loggerSQLConnectionString = "";
        private readonly string cronTab = "";

        private ABLoggerEvents loggerevents = null;
        private ABLoggerSQL loggersql = null;

        public ServiceWorker()
        {
            //set current working directory and load logger files
            Directory.SetCurrentDirectory(System.IO.Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location));
            log4net.Config.XmlConfigurator.Configure(new FileInfo("Config.log4net"));
            log = log4net.LogManager.GetLogger("MainLogger");

            cronTab = ConfigurationManager.AppSettings["CronTab"];

            loggerEventsConnectionString = ConfigurationManager.AppSettings["loggerEventsConnectionString"];
            loggerSQLConnectionString = ConfigurationManager.AppSettings["loggerSQLConnectionString"];
            loggerevents = new ABLoggerEvents(loggerEventsConnectionString);
            loggersql = new ABLoggerSQL(loggerSQLConnectionString);
        }

        public void Do()
        {
            if (nextOccurrence < DateTime.Now || nextOccurrence == null)
            {
                CrontabSchedule c = CrontabSchedule.Parse(cronTab);
                nextOccurrence = c.GetNextOccurrence(DateTime.Now, DateTime.Now.AddYears(1));

                log.Info("starting");

                log.Info("Purge old events log...");
                PurgeLoggerEvents();

                log.Info("Purge old sql log...");
                PurgeLoggerSQL();
            }
        }

        /// <summary>
        /// Purge old logged Events
        /// </summary>
        private void PurgeLoggerEvents()
        {
            loggerevents.Purge();
        }

        /// <summary>
        /// Purge old logged SQL
        /// </summary>
        private void PurgeLoggerSQL()
        {
            loggersql.Purge();
        }

    }
}
