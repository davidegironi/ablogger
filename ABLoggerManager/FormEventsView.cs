#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using AB.Data.Model.Helpers;
using AB.Logger.Objects;
using AB.UI.GHF;

namespace AB.Logger.Manager
{
    public partial class FormEventsView : ABUIGHFForm
    {
        private const int MaxDaysSearch = 90;

        readonly string loggerSQLConnectionString = "";

        private ABLoggerEvents loggerevents = null;

        public FormEventsView()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;

            loggerSQLConnectionString = ConfigurationManager.AppSettings["loggerSQLConnectionString"];

            loggerevents = new ABLoggerEvents(loggerSQLConnectionString);
        }
        
        private void FormEventsView_Load(object sender, EventArgs e)
        {
            //set main sort
            IsBindingSourceLoading = true;
            advancedDataGridView_main.SortASC(advancedDataGridView_main.Columns[5]);
            IsBindingSourceLoading = false;

            //set default date
            dateTimePicker_search_datefrom.Value = DateTime.Now.AddDays(-30);
            dateTimePicker_search_dateto.Value = DateTime.Now;
        }
                
        private void dateTimePicker_search_datefrom_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker_search_dateto.Value < dateTimePicker_search_datefrom.Value)
                dateTimePicker_search_datefrom.Value = dateTimePicker_search_dateto.Value.AddDays(-1);
            else
            {
                if ((dateTimePicker_search_dateto.Value - dateTimePicker_search_datefrom.Value).Days > MaxDaysSearch)
                    dateTimePicker_search_datefrom.Value = dateTimePicker_search_dateto.Value.AddDays(MaxDaysSearch - 1);
            }
        }

        private void dateTimePicker_search_dateto_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker_search_dateto.Value < dateTimePicker_search_datefrom.Value)
                dateTimePicker_search_dateto.Value = dateTimePicker_search_datefrom.Value.AddDays(1);
            else
            {
                if ((dateTimePicker_search_dateto.Value - dateTimePicker_search_datefrom.Value).Days > MaxDaysSearch)
                    dateTimePicker_search_datefrom.Value = dateTimePicker_search_dateto.Value.AddDays(MaxDaysSearch - 1);
            }
        }

        /// <summary>
        /// Filter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_FilterStringChanged(object sender, EventArgs e)
        {
            loggerEventsBindingSource.Filter = advancedDataGridView_main.FilterString;
        }

        /// <summary>
        /// Sorter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_SortStringChanged(object sender, EventArgs e)
        {
            loggerEventsBindingSource.Sort = advancedDataGridView_main.SortString;
        }

        /// <summary>
        /// Load data
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_load_Click(object sender, EventArgs e)
        {
            IEnumerable<LoggerEvents> loggereventsview = loggerevents.GetLogs(r =>
                        r.loggerevents_datetime >= dateTimePicker_search_datefrom.Value.Date &&
                        r.loggerevents_datetime <= dateTimePicker_search_dateto.Value.Date.AddDays(1).AddMilliseconds(-1)
            ).ToList();
            
            if (textBox_search_application.Text != "")
                loggereventsview = loggereventsview.Where(r =>
                    r.loggerevents_application.Contains(textBox_search_application.Text));

            try
            {
                loggerEventsBindingSource.DataSource = ABDataTableUtils.ToDataTable<LoggerEvents>(loggereventsview);
            }
            catch
            {
                MessageBox.Show("Database Load Error");
                return;
            }
        }

        /// <summary>
        /// Delete item
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button_delete_Click(object sender, EventArgs e)
        {
            string _idstring = null;

            try
            {
                _idstring = (((DataRowView)loggerEventsBindingSource.Current).Row).Field<string>("_idstring");
            }
            catch { }

            if (_idstring != null)
            {
                if (MessageBox.Show("Do you really want to delete this item?", "Deleting", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    loggerevents.Remove(_idstring);

                    button_load_Click(sender, e);
                }
            }
        }

        private void loggerEventsBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (loggerEventsBindingSource.Current != null)
            {
                try
                {
                    DateTime q = (((DataRowView)loggerEventsBindingSource.Current).Row).Field<DateTime>("loggerevents_expirationdate");
                    loggerevents_expirationdateDateTimePicker.Visible = true;
                }
                catch
                {
                    loggerevents_expirationdateDateTimePicker.Visible = false;
                }
            }
        }

    }
}
