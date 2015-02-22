#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;

namespace AB.Logger
{
    public class ABLoggerSQLMiniSetter
    {
        /// <summary>
        /// Logger entity
        /// </summary>
        private ABLoggerSQL _loggerSQL;

        /// <summary>
        /// Initialize a mini Logger Setter
        /// </summary>
        /// <param name="loggerSQL"></param>
        public ABLoggerSQLMiniSetter(ABLoggerSQL loggerSQL)
        {
            this._loggerSQL = loggerSQL;
        }

        /// <summary>
        /// Get or Set application Module name to log
        /// </summary>
        public string Module
        {
            get
            {
                return _loggerSQL.Module;
            }
            set
            {
                _loggerSQL.Module = value;
            }
        }

        /// <summary>
        /// Get or Set ExpirationDate to log
        /// </summary>
        public Nullable<DateTime> ExpirationDate
        {
            get
            {
                return _loggerSQL.ExpirationDate;
            }
            set
            {
                _loggerSQL.ExpirationDate = value;
            }
        }

        /// <summary>
        /// Get Application name logged
        /// </summary>
        public string Application
        {
            get
            {
                return _loggerSQL.Application;
            }
        }

        /// <summary>
        /// Get Username logged
        /// </summary>
        public string Username
        {
            get
            {
                return _loggerSQL.Username;
            }
        }

        /// <summary>
        /// Get the Database name logged
        /// </summary>
        public string Database
        {
            get
            {
                return _loggerSQL.Database;
            }
        }
    }

}
