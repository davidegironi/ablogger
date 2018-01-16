namespace AB.Logger.Manager
{
    partial class FormEventsView
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.Label loggerevents_usernameLabel;
            System.Windows.Forms.Label loggerevents_datetimeLabel;
            System.Windows.Forms.Label loggerevents_levelLabel;
            System.Windows.Forms.Label loggerevents_applicationLabel;
            System.Windows.Forms.Label loggerevents_moduleLabel;
            System.Windows.Forms.Label loggerevents_eventLabel;
            System.Windows.Forms.Label loggerevents_textLabel;
            System.Windows.Forms.Label loggerevents_expirationdateLabel;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormEventsView));
            this.panel_filters = new System.Windows.Forms.Panel();
            this.textBox_search_application = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.button_load = new System.Windows.Forms.Button();
            this.dateTimePicker_search_datefrom = new System.Windows.Forms.DateTimePicker();
            this.dateTimePicker_search_dateto = new System.Windows.Forms.DateTimePicker();
            this.button_delete = new System.Windows.Forms.Button();
            this.panel_right = new System.Windows.Forms.Panel();
            this.panel_data = new System.Windows.Forms.Panel();
            this.loggerevents_expirationdateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.loggerEventsBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label4 = new System.Windows.Forms.Label();
            this.loggerevents_usernameTextBox = new System.Windows.Forms.TextBox();
            this.loggerevents_textTextBox = new System.Windows.Forms.TextBox();
            this.loggerevents_datetimeDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.loggerevents_eventTextBox = new System.Windows.Forms.TextBox();
            this.loggerevents_levelTextBox = new System.Windows.Forms.TextBox();
            this.loggerevents_moduleTextBox = new System.Windows.Forms.TextBox();
            this.loggerevents_applicationTextBox = new System.Windows.Forms.TextBox();
            this.panel_actions = new System.Windows.Forms.Panel();
            this.panel_list = new System.Windows.Forms.Panel();
            this.advancedDataGridView_main = new Zuby.ADGV.AdvancedDataGridView();
            this.loggereventslevelDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loggereventsapplicationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loggereventsmoduleDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loggereventseventDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loggereventsusernameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loggereventsdatetimeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            loggerevents_usernameLabel = new System.Windows.Forms.Label();
            loggerevents_datetimeLabel = new System.Windows.Forms.Label();
            loggerevents_levelLabel = new System.Windows.Forms.Label();
            loggerevents_applicationLabel = new System.Windows.Forms.Label();
            loggerevents_moduleLabel = new System.Windows.Forms.Label();
            loggerevents_eventLabel = new System.Windows.Forms.Label();
            loggerevents_textLabel = new System.Windows.Forms.Label();
            loggerevents_expirationdateLabel = new System.Windows.Forms.Label();
            this.panel_filters.SuspendLayout();
            this.panel_right.SuspendLayout();
            this.panel_data.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.loggerEventsBindingSource)).BeginInit();
            this.panel_actions.SuspendLayout();
            this.panel_list.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_main)).BeginInit();
            this.SuspendLayout();
            // 
            // loggerevents_usernameLabel
            // 
            loggerevents_usernameLabel.AutoSize = true;
            loggerevents_usernameLabel.Location = new System.Drawing.Point(6, 6);
            loggerevents_usernameLabel.Name = "loggerevents_usernameLabel";
            loggerevents_usernameLabel.Size = new System.Drawing.Size(58, 13);
            loggerevents_usernameLabel.TabIndex = 0;
            loggerevents_usernameLabel.Text = "Username:";
            // 
            // loggerevents_datetimeLabel
            // 
            loggerevents_datetimeLabel.AutoSize = true;
            loggerevents_datetimeLabel.Location = new System.Drawing.Point(6, 45);
            loggerevents_datetimeLabel.Name = "loggerevents_datetimeLabel";
            loggerevents_datetimeLabel.Size = new System.Drawing.Size(52, 13);
            loggerevents_datetimeLabel.TabIndex = 2;
            loggerevents_datetimeLabel.Text = "Datetime:";
            // 
            // loggerevents_levelLabel
            // 
            loggerevents_levelLabel.AutoSize = true;
            loggerevents_levelLabel.Location = new System.Drawing.Point(6, 123);
            loggerevents_levelLabel.Name = "loggerevents_levelLabel";
            loggerevents_levelLabel.Size = new System.Drawing.Size(36, 13);
            loggerevents_levelLabel.TabIndex = 4;
            loggerevents_levelLabel.Text = "Level:";
            // 
            // loggerevents_applicationLabel
            // 
            loggerevents_applicationLabel.AutoSize = true;
            loggerevents_applicationLabel.Location = new System.Drawing.Point(6, 162);
            loggerevents_applicationLabel.Name = "loggerevents_applicationLabel";
            loggerevents_applicationLabel.Size = new System.Drawing.Size(62, 13);
            loggerevents_applicationLabel.TabIndex = 6;
            loggerevents_applicationLabel.Text = "Application:";
            // 
            // loggerevents_moduleLabel
            // 
            loggerevents_moduleLabel.AutoSize = true;
            loggerevents_moduleLabel.Location = new System.Drawing.Point(6, 201);
            loggerevents_moduleLabel.Name = "loggerevents_moduleLabel";
            loggerevents_moduleLabel.Size = new System.Drawing.Size(45, 13);
            loggerevents_moduleLabel.TabIndex = 8;
            loggerevents_moduleLabel.Text = "Module:";
            // 
            // loggerevents_eventLabel
            // 
            loggerevents_eventLabel.AutoSize = true;
            loggerevents_eventLabel.Location = new System.Drawing.Point(6, 240);
            loggerevents_eventLabel.Name = "loggerevents_eventLabel";
            loggerevents_eventLabel.Size = new System.Drawing.Size(38, 13);
            loggerevents_eventLabel.TabIndex = 10;
            loggerevents_eventLabel.Text = "Event:";
            // 
            // loggerevents_textLabel
            // 
            loggerevents_textLabel.AutoSize = true;
            loggerevents_textLabel.Location = new System.Drawing.Point(6, 279);
            loggerevents_textLabel.Name = "loggerevents_textLabel";
            loggerevents_textLabel.Size = new System.Drawing.Size(31, 13);
            loggerevents_textLabel.TabIndex = 12;
            loggerevents_textLabel.Text = "Text:";
            // 
            // loggerevents_expirationdateLabel
            // 
            loggerevents_expirationdateLabel.AutoSize = true;
            loggerevents_expirationdateLabel.Location = new System.Drawing.Point(6, 84);
            loggerevents_expirationdateLabel.Name = "loggerevents_expirationdateLabel";
            loggerevents_expirationdateLabel.Size = new System.Drawing.Size(82, 13);
            loggerevents_expirationdateLabel.TabIndex = 14;
            loggerevents_expirationdateLabel.Text = "Expiration Date:";
            // 
            // panel_filters
            // 
            this.panel_filters.Controls.Add(this.textBox_search_application);
            this.panel_filters.Controls.Add(this.label3);
            this.panel_filters.Controls.Add(this.label1);
            this.panel_filters.Controls.Add(this.button_load);
            this.panel_filters.Controls.Add(this.dateTimePicker_search_datefrom);
            this.panel_filters.Controls.Add(this.dateTimePicker_search_dateto);
            this.panel_filters.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_filters.Location = new System.Drawing.Point(0, 0);
            this.panel_filters.Name = "panel_filters";
            this.panel_filters.Size = new System.Drawing.Size(434, 91);
            this.panel_filters.TabIndex = 1;
            // 
            // textBox_search_application
            // 
            this.textBox_search_application.Location = new System.Drawing.Point(71, 34);
            this.textBox_search_application.Name = "textBox_search_application";
            this.textBox_search_application.Size = new System.Drawing.Size(206, 20);
            this.textBox_search_application.TabIndex = 6;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 37);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 5;
            this.label3.Text = "Application";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Period";
            // 
            // button_load
            // 
            this.button_load.Location = new System.Drawing.Point(9, 60);
            this.button_load.Name = "button_load";
            this.button_load.Size = new System.Drawing.Size(75, 23);
            this.button_load.TabIndex = 4;
            this.button_load.Text = "Load";
            this.button_load.UseVisualStyleBackColor = true;
            this.button_load.Click += new System.EventHandler(this.button_load_Click);
            // 
            // dateTimePicker_search_datefrom
            // 
            this.dateTimePicker_search_datefrom.CustomFormat = "yyyy-MM-dd";
            this.dateTimePicker_search_datefrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker_search_datefrom.Location = new System.Drawing.Point(71, 8);
            this.dateTimePicker_search_datefrom.Name = "dateTimePicker_search_datefrom";
            this.dateTimePicker_search_datefrom.Size = new System.Drawing.Size(100, 20);
            this.dateTimePicker_search_datefrom.TabIndex = 1;
            this.dateTimePicker_search_datefrom.ValueChanged += new System.EventHandler(this.dateTimePicker_search_datefrom_ValueChanged);
            this.dateTimePicker_search_datefrom.Leave += new System.EventHandler(this.dateTimePicker_search_datefrom_Leave);
            // 
            // dateTimePicker_search_dateto
            // 
            this.dateTimePicker_search_dateto.CustomFormat = "yyyy-MM-dd";
            this.dateTimePicker_search_dateto.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker_search_dateto.Location = new System.Drawing.Point(177, 8);
            this.dateTimePicker_search_dateto.Name = "dateTimePicker_search_dateto";
            this.dateTimePicker_search_dateto.Size = new System.Drawing.Size(100, 20);
            this.dateTimePicker_search_dateto.TabIndex = 2;
            this.dateTimePicker_search_dateto.ValueChanged += new System.EventHandler(this.dateTimePicker_search_dateto_ValueChanged);
            this.dateTimePicker_search_dateto.Leave += new System.EventHandler(this.dateTimePicker_search_dateto_Leave);
            // 
            // button_delete
            // 
            this.button_delete.Location = new System.Drawing.Point(3, 3);
            this.button_delete.Name = "button_delete";
            this.button_delete.Size = new System.Drawing.Size(75, 23);
            this.button_delete.TabIndex = 7;
            this.button_delete.Text = "Delete";
            this.button_delete.UseVisualStyleBackColor = true;
            this.button_delete.Click += new System.EventHandler(this.button_delete_Click);
            // 
            // panel_right
            // 
            this.panel_right.Controls.Add(this.panel_data);
            this.panel_right.Controls.Add(this.panel_actions);
            this.panel_right.Dock = System.Windows.Forms.DockStyle.Right;
            this.panel_right.Location = new System.Drawing.Point(434, 0);
            this.panel_right.Name = "panel_right";
            this.panel_right.Size = new System.Drawing.Size(300, 512);
            this.panel_right.TabIndex = 1;
            // 
            // panel_data
            // 
            this.panel_data.Controls.Add(loggerevents_expirationdateLabel);
            this.panel_data.Controls.Add(loggerevents_usernameLabel);
            this.panel_data.Controls.Add(this.loggerevents_expirationdateDateTimePicker);
            this.panel_data.Controls.Add(this.label4);
            this.panel_data.Controls.Add(loggerevents_textLabel);
            this.panel_data.Controls.Add(this.loggerevents_usernameTextBox);
            this.panel_data.Controls.Add(this.loggerevents_textTextBox);
            this.panel_data.Controls.Add(this.loggerevents_datetimeDateTimePicker);
            this.panel_data.Controls.Add(loggerevents_eventLabel);
            this.panel_data.Controls.Add(loggerevents_datetimeLabel);
            this.panel_data.Controls.Add(this.loggerevents_eventTextBox);
            this.panel_data.Controls.Add(this.loggerevents_levelTextBox);
            this.panel_data.Controls.Add(loggerevents_moduleLabel);
            this.panel_data.Controls.Add(loggerevents_levelLabel);
            this.panel_data.Controls.Add(this.loggerevents_moduleTextBox);
            this.panel_data.Controls.Add(this.loggerevents_applicationTextBox);
            this.panel_data.Controls.Add(loggerevents_applicationLabel);
            this.panel_data.Location = new System.Drawing.Point(6, 42);
            this.panel_data.Name = "panel_data";
            this.panel_data.Size = new System.Drawing.Size(274, 382);
            this.panel_data.TabIndex = 2;
            // 
            // loggerevents_expirationdateDateTimePicker
            // 
            this.loggerevents_expirationdateDateTimePicker.CustomFormat = "yyyy-MM-dd HH:mm";
            this.loggerevents_expirationdateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.loggerEventsBindingSource, "loggerevents_expirationdate", true));
            this.loggerevents_expirationdateDateTimePicker.Enabled = false;
            this.loggerevents_expirationdateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.loggerevents_expirationdateDateTimePicker.Location = new System.Drawing.Point(9, 100);
            this.loggerevents_expirationdateDateTimePicker.Name = "loggerevents_expirationdateDateTimePicker";
            this.loggerevents_expirationdateDateTimePicker.Size = new System.Drawing.Size(148, 20);
            this.loggerevents_expirationdateDateTimePicker.TabIndex = 15;
            // 
            // loggerEventsBindingSource
            // 
            this.loggerEventsBindingSource.DataSource = typeof(AB.Logger.Objects.LoggerEvents);
            this.loggerEventsBindingSource.CurrentChanged += new System.EventHandler(this.loggerEventsBindingSource_CurrentChanged);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(18, 103);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(33, 13);
            this.label4.TabIndex = 16;
            this.label4.Text = "None";
            // 
            // loggerevents_usernameTextBox
            // 
            this.loggerevents_usernameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerEventsBindingSource, "loggerevents_username", true));
            this.loggerevents_usernameTextBox.Location = new System.Drawing.Point(9, 22);
            this.loggerevents_usernameTextBox.Name = "loggerevents_usernameTextBox";
            this.loggerevents_usernameTextBox.ReadOnly = true;
            this.loggerevents_usernameTextBox.Size = new System.Drawing.Size(262, 20);
            this.loggerevents_usernameTextBox.TabIndex = 1;
            // 
            // loggerevents_textTextBox
            // 
            this.loggerevents_textTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerEventsBindingSource, "loggerevents_text", true));
            this.loggerevents_textTextBox.Location = new System.Drawing.Point(9, 295);
            this.loggerevents_textTextBox.Multiline = true;
            this.loggerevents_textTextBox.Name = "loggerevents_textTextBox";
            this.loggerevents_textTextBox.ReadOnly = true;
            this.loggerevents_textTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.loggerevents_textTextBox.Size = new System.Drawing.Size(262, 80);
            this.loggerevents_textTextBox.TabIndex = 13;
            // 
            // loggerevents_datetimeDateTimePicker
            // 
            this.loggerevents_datetimeDateTimePicker.CustomFormat = "yyyy-MM-dd HH:mm";
            this.loggerevents_datetimeDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.loggerEventsBindingSource, "loggerevents_datetime", true));
            this.loggerevents_datetimeDateTimePicker.Enabled = false;
            this.loggerevents_datetimeDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.loggerevents_datetimeDateTimePicker.Location = new System.Drawing.Point(9, 61);
            this.loggerevents_datetimeDateTimePicker.Name = "loggerevents_datetimeDateTimePicker";
            this.loggerevents_datetimeDateTimePicker.Size = new System.Drawing.Size(150, 20);
            this.loggerevents_datetimeDateTimePicker.TabIndex = 3;
            // 
            // loggerevents_eventTextBox
            // 
            this.loggerevents_eventTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerEventsBindingSource, "loggerevents_event", true));
            this.loggerevents_eventTextBox.Location = new System.Drawing.Point(9, 256);
            this.loggerevents_eventTextBox.Name = "loggerevents_eventTextBox";
            this.loggerevents_eventTextBox.ReadOnly = true;
            this.loggerevents_eventTextBox.Size = new System.Drawing.Size(262, 20);
            this.loggerevents_eventTextBox.TabIndex = 11;
            // 
            // loggerevents_levelTextBox
            // 
            this.loggerevents_levelTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerEventsBindingSource, "loggerevents_level", true));
            this.loggerevents_levelTextBox.Location = new System.Drawing.Point(9, 139);
            this.loggerevents_levelTextBox.Name = "loggerevents_levelTextBox";
            this.loggerevents_levelTextBox.ReadOnly = true;
            this.loggerevents_levelTextBox.Size = new System.Drawing.Size(262, 20);
            this.loggerevents_levelTextBox.TabIndex = 5;
            // 
            // loggerevents_moduleTextBox
            // 
            this.loggerevents_moduleTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerEventsBindingSource, "loggerevents_module", true));
            this.loggerevents_moduleTextBox.Location = new System.Drawing.Point(9, 217);
            this.loggerevents_moduleTextBox.Name = "loggerevents_moduleTextBox";
            this.loggerevents_moduleTextBox.ReadOnly = true;
            this.loggerevents_moduleTextBox.Size = new System.Drawing.Size(262, 20);
            this.loggerevents_moduleTextBox.TabIndex = 9;
            // 
            // loggerevents_applicationTextBox
            // 
            this.loggerevents_applicationTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerEventsBindingSource, "loggerevents_application", true));
            this.loggerevents_applicationTextBox.Location = new System.Drawing.Point(9, 178);
            this.loggerevents_applicationTextBox.Name = "loggerevents_applicationTextBox";
            this.loggerevents_applicationTextBox.ReadOnly = true;
            this.loggerevents_applicationTextBox.Size = new System.Drawing.Size(262, 20);
            this.loggerevents_applicationTextBox.TabIndex = 7;
            // 
            // panel_actions
            // 
            this.panel_actions.Controls.Add(this.button_delete);
            this.panel_actions.Location = new System.Drawing.Point(6, 6);
            this.panel_actions.Name = "panel_actions";
            this.panel_actions.Size = new System.Drawing.Size(274, 30);
            this.panel_actions.TabIndex = 1;
            // 
            // panel_list
            // 
            this.panel_list.Controls.Add(this.advancedDataGridView_main);
            this.panel_list.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel_list.Location = new System.Drawing.Point(0, 91);
            this.panel_list.Name = "panel_list";
            this.panel_list.Size = new System.Drawing.Size(434, 421);
            this.panel_list.TabIndex = 2;
            // 
            // advancedDataGridView_main
            // 
            this.advancedDataGridView_main.AllowUserToAddRows = false;
            this.advancedDataGridView_main.AllowUserToDeleteRows = false;
            this.advancedDataGridView_main.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(224)))), ((int)(((byte)(224)))));
            this.advancedDataGridView_main.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.advancedDataGridView_main.AutoGenerateColumns = false;
            this.advancedDataGridView_main.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.advancedDataGridView_main.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.loggereventslevelDataGridViewTextBoxColumn,
            this.loggereventsapplicationDataGridViewTextBoxColumn,
            this.loggereventsmoduleDataGridViewTextBoxColumn,
            this.loggereventseventDataGridViewTextBoxColumn,
            this.loggereventsusernameDataGridViewTextBoxColumn,
            this.loggereventsdatetimeDataGridViewTextBoxColumn});
            this.advancedDataGridView_main.DataSource = this.loggerEventsBindingSource;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.advancedDataGridView_main.DefaultCellStyle = dataGridViewCellStyle3;
            this.advancedDataGridView_main.Dock = System.Windows.Forms.DockStyle.Fill;
            this.advancedDataGridView_main.FilterAndSortEnabled = true;
            this.advancedDataGridView_main.Location = new System.Drawing.Point(0, 0);
            this.advancedDataGridView_main.MultiSelect = false;
            this.advancedDataGridView_main.Name = "advancedDataGridView_main";
            this.advancedDataGridView_main.ReadOnly = true;
            this.advancedDataGridView_main.RowHeadersVisible = false;
            this.advancedDataGridView_main.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.advancedDataGridView_main.Size = new System.Drawing.Size(434, 421);
            this.advancedDataGridView_main.TabIndex = 8;
            this.advancedDataGridView_main.SortStringChanged += new System.EventHandler(this.advancedDataGridView_main_SortStringChanged);
            this.advancedDataGridView_main.FilterStringChanged += new System.EventHandler(this.advancedDataGridView_main_FilterStringChanged);
            // 
            // loggereventslevelDataGridViewTextBoxColumn
            // 
            this.loggereventslevelDataGridViewTextBoxColumn.DataPropertyName = "loggerevents_level";
            this.loggereventslevelDataGridViewTextBoxColumn.HeaderText = "Level";
            this.loggereventslevelDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.loggereventslevelDataGridViewTextBoxColumn.Name = "loggereventslevelDataGridViewTextBoxColumn";
            this.loggereventslevelDataGridViewTextBoxColumn.ReadOnly = true;
            this.loggereventslevelDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.loggereventslevelDataGridViewTextBoxColumn.Width = 60;
            // 
            // loggereventsapplicationDataGridViewTextBoxColumn
            // 
            this.loggereventsapplicationDataGridViewTextBoxColumn.DataPropertyName = "loggerevents_application";
            this.loggereventsapplicationDataGridViewTextBoxColumn.HeaderText = "Application";
            this.loggereventsapplicationDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.loggereventsapplicationDataGridViewTextBoxColumn.Name = "loggereventsapplicationDataGridViewTextBoxColumn";
            this.loggereventsapplicationDataGridViewTextBoxColumn.ReadOnly = true;
            this.loggereventsapplicationDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.loggereventsapplicationDataGridViewTextBoxColumn.Width = 70;
            // 
            // loggereventsmoduleDataGridViewTextBoxColumn
            // 
            this.loggereventsmoduleDataGridViewTextBoxColumn.DataPropertyName = "loggerevents_module";
            this.loggereventsmoduleDataGridViewTextBoxColumn.HeaderText = "Module";
            this.loggereventsmoduleDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.loggereventsmoduleDataGridViewTextBoxColumn.Name = "loggereventsmoduleDataGridViewTextBoxColumn";
            this.loggereventsmoduleDataGridViewTextBoxColumn.ReadOnly = true;
            this.loggereventsmoduleDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.loggereventsmoduleDataGridViewTextBoxColumn.Width = 70;
            // 
            // loggereventseventDataGridViewTextBoxColumn
            // 
            this.loggereventseventDataGridViewTextBoxColumn.DataPropertyName = "loggerevents_event";
            this.loggereventseventDataGridViewTextBoxColumn.HeaderText = "Event";
            this.loggereventseventDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.loggereventseventDataGridViewTextBoxColumn.Name = "loggereventseventDataGridViewTextBoxColumn";
            this.loggereventseventDataGridViewTextBoxColumn.ReadOnly = true;
            this.loggereventseventDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.loggereventseventDataGridViewTextBoxColumn.Width = 60;
            // 
            // loggereventsusernameDataGridViewTextBoxColumn
            // 
            this.loggereventsusernameDataGridViewTextBoxColumn.DataPropertyName = "loggerevents_username";
            this.loggereventsusernameDataGridViewTextBoxColumn.HeaderText = "Username";
            this.loggereventsusernameDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.loggereventsusernameDataGridViewTextBoxColumn.Name = "loggereventsusernameDataGridViewTextBoxColumn";
            this.loggereventsusernameDataGridViewTextBoxColumn.ReadOnly = true;
            this.loggereventsusernameDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.loggereventsusernameDataGridViewTextBoxColumn.Width = 80;
            // 
            // loggereventsdatetimeDataGridViewTextBoxColumn
            // 
            this.loggereventsdatetimeDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.loggereventsdatetimeDataGridViewTextBoxColumn.DataPropertyName = "loggerevents_datetime";
            dataGridViewCellStyle2.Format = "G";
            dataGridViewCellStyle2.NullValue = null;
            this.loggereventsdatetimeDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            this.loggereventsdatetimeDataGridViewTextBoxColumn.HeaderText = "Datetime";
            this.loggereventsdatetimeDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.loggereventsdatetimeDataGridViewTextBoxColumn.Name = "loggereventsdatetimeDataGridViewTextBoxColumn";
            this.loggereventsdatetimeDataGridViewTextBoxColumn.ReadOnly = true;
            this.loggereventsdatetimeDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // FormEventsView
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.ClientSize = new System.Drawing.Size(734, 512);
            this.Controls.Add(this.panel_list);
            this.Controls.Add(this.panel_filters);
            this.Controls.Add(this.panel_right);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MinimumSize = new System.Drawing.Size(750, 550);
            this.Name = "FormEventsView";
            this.Text = "Events Logger";
            this.Load += new System.EventHandler(this.FormEventsView_Load);
            this.panel_filters.ResumeLayout(false);
            this.panel_filters.PerformLayout();
            this.panel_right.ResumeLayout(false);
            this.panel_data.ResumeLayout(false);
            this.panel_data.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.loggerEventsBindingSource)).EndInit();
            this.panel_actions.ResumeLayout(false);
            this.panel_list.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_main)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_filters;
        private System.Windows.Forms.Panel panel_right;
        private System.Windows.Forms.Panel panel_list;
        private System.Windows.Forms.BindingSource loggerEventsBindingSource;
        private System.Windows.Forms.Button button_load;
        private System.Windows.Forms.DateTimePicker dateTimePicker_search_dateto;
        private System.Windows.Forms.DateTimePicker dateTimePicker_search_datefrom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_search_application;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox loggerevents_textTextBox;
        private System.Windows.Forms.TextBox loggerevents_eventTextBox;
        private System.Windows.Forms.TextBox loggerevents_moduleTextBox;
        private System.Windows.Forms.TextBox loggerevents_applicationTextBox;
        private System.Windows.Forms.TextBox loggerevents_levelTextBox;
        private System.Windows.Forms.DateTimePicker loggerevents_datetimeDateTimePicker;
        private System.Windows.Forms.TextBox loggerevents_usernameTextBox;
        private System.Windows.Forms.Button button_delete;
        private System.Windows.Forms.DateTimePicker loggerevents_expirationdateDateTimePicker;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel_actions;
        private System.Windows.Forms.Panel panel_data;
        private Zuby.ADGV.AdvancedDataGridView advancedDataGridView_main;
        private System.Windows.Forms.DataGridViewTextBoxColumn loggereventslevelDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loggereventsapplicationDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loggereventsmoduleDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loggereventseventDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loggereventsusernameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loggereventsdatetimeDataGridViewTextBoxColumn;
    }
}