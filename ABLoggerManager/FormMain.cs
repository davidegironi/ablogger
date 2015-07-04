#region License
// Copyright (c) 2013 AvioBrain
//                    Davide Gironi
//
// Please refer to LICENSE file for licensing information.
#endregion

using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using AB.UI.GHF;

namespace AB.Logger.Manager
{
    public partial class FormMain : ABUIGHFFormMain
    {
        List<Form> formlist = new List<Form>();

        public FormMain()
        {
            InitializeComponent();

            Initialize(Program.uighfApplication);

            if (System.Reflection.Assembly.GetEntryAssembly().GetType("AB.StopLoading.ABStopLoading") != null)
                return;
        }

        private void FormMain_Load(object sender, EventArgs e)
        {
            InitializeUserLoginToolStripStatusLabel(toolStripStatusLabel_userlogin);
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ExitApplication(this);
        }

        private void aboutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            DisplayAbout();
        }

        private void minimizeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MinimizeAllForms(this);
        }

        private void closeAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            CloseAllForms(this);
        }

        private void eventsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(FormEventsView));
        }

        private void viewLogEventsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(FormEventsView));
        }

        private void viewLogSQLToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowForm(this, typeof(FormSQLView));
        }
    }
}
