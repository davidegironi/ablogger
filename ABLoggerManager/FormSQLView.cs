#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using AB.Data.Model.Helpers;
using AB.Logger.Objects;
using AB.UI.GHF;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Windows.Forms;

namespace AB.Logger.Manager
{
    public partial class FormSQLView : ABUIGHFForm
    {
        private const int MaxDaysSearch = 180;

        private readonly string loggerSQLConnectionString = "";

        private readonly ABLoggerSQL loggersql = null;

        private bool dateTimePicker_search_skipchange = false;

        public FormSQLView()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;

            loggerSQLConnectionString = ConfigurationManager.AppSettings["loggerSQLConnectionString"];

            loggersql = new ABLoggerSQL(loggerSQLConnectionString);
        }

        private void FormSQLView_Load(object sender, EventArgs e)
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
            if (dateTimePicker_search_datefrom.Focused)
                return;

            dateTimePicker_search_datefrom_Leave(sender, e);
        }

        private void dateTimePicker_search_dateto_ValueChanged(object sender, EventArgs e)
        {
            if (dateTimePicker_search_dateto.Focused)
                return;

            dateTimePicker_search_dateto_Leave(sender, e);
        }

        private void dateTimePicker_search_datefrom_Leave(object sender, EventArgs e)
        {
            if (dateTimePicker_search_skipchange)
                return;

            dateTimePicker_search_skipchange = true;
            dateTimePicker_search_datefrom.Value = dateTimePicker_search_datefrom.Value.Date;
            if (dateTimePicker_search_dateto.Value.Date < dateTimePicker_search_datefrom.Value.Date)
                dateTimePicker_search_dateto.Value = dateTimePicker_search_datefrom.Value.Date.AddDays(1).AddMilliseconds(-1);
            dateTimePicker_search_skipchange = false;
            if ((dateTimePicker_search_dateto.Value - dateTimePicker_search_datefrom.Value).TotalDays > MaxDaysSearch)
                dateTimePicker_search_dateto.Value = dateTimePicker_search_datefrom.Value.Date.AddDays(MaxDaysSearch).Date.AddDays(1).AddMilliseconds(-1);
        }

        private void dateTimePicker_search_dateto_Leave(object sender, EventArgs e)
        {
            if (dateTimePicker_search_skipchange)
                return;

            dateTimePicker_search_skipchange = true;
            dateTimePicker_search_dateto.Value = dateTimePicker_search_dateto.Value.Date;
            if (dateTimePicker_search_dateto.Value.Date < dateTimePicker_search_datefrom.Value.Date)
                dateTimePicker_search_datefrom.Value = dateTimePicker_search_dateto.Value.Date;
            dateTimePicker_search_skipchange = false;
            if ((dateTimePicker_search_dateto.Value - dateTimePicker_search_datefrom.Value).TotalDays > MaxDaysSearch)
                dateTimePicker_search_datefrom.Value = dateTimePicker_search_dateto.Value.Date.AddDays(-MaxDaysSearch).Date;
        }

        private void advancedDataGridView_main_FilterStringChanged(object sender, EventArgs e)
        {
            loggerSQLBindingSource.Filter = advancedDataGridView_main.FilterString;
        }

        /// <summary>
        /// Sorter handler
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void advancedDataGridView_main_SortStringChanged(object sender, EventArgs e)
        {
            loggerSQLBindingSource.Sort = advancedDataGridView_main.SortString;
        }

        private void button_load_Click(object sender, EventArgs e)
        {
            IEnumerable<LoggerSQL> loggersqlview = loggersql.GetLogs(r =>
                        r.loggersql_datetime >= dateTimePicker_search_datefrom.Value.Date &&
                        r.loggersql_datetime <= dateTimePicker_search_dateto.Value.Date.AddDays(1).AddMilliseconds(-1)
                        ).ToList();

            if (textBox_search_application.Text != "")
                loggersqlview = loggersqlview.Where(r =>
                    r.loggersql_application.Contains(textBox_search_application.Text));

            if (textBox_search_database.Text != "")
                loggersqlview = loggersqlview.Where(r =>
                    r.loggersql_database.Contains(textBox_search_database.Text));

            try
            {
                //load binding source
                loggerSQLBindingSource.DataSource = ABDataTableUtils.ToDataTable<LoggerSQL>(loggersqlview);
            }
            catch
            {
                MessageBox.Show("Database Load Error");
                return;
            }
        }

        private void button_delete_Click(object sender, EventArgs e)
        {
            string _idstring = null;

            try
            {
                _idstring = (((DataRowView)loggerSQLBindingSource.Current).Row).Field<string>("_idstring");
            }
            catch { }

            if (_idstring != null)
            {
                if (MessageBox.Show("Do you really want to delete this item?", "Deleting", MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes)
                {
                    loggersql.Remove(_idstring);

                    button_load_Click(sender, e);
                }
            }
        }

        private void loggerSQLBindingSource_CurrentChanged(object sender, EventArgs e)
        {
            if (loggerSQLBindingSource.Current != null)
            {
                try
                {
                    DateTime q = (((DataRowView)loggerSQLBindingSource.Current).Row).Field<DateTime>("loggersql_expirationdate");
                    loggersql_expirationdateDateTimePicker.Visible = true;
                }
                catch
                {
                    loggersql_expirationdateDateTimePicker.Visible = false;
                }
            }
        }
    }
}
