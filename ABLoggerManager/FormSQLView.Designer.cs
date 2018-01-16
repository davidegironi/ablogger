namespace AB.Logger.Manager
{
    partial class FormSQLView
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
            System.Windows.Forms.Label loggersql_usernameLabel;
            System.Windows.Forms.Label loggersql_datetimeLabel;
            System.Windows.Forms.Label loggersql_applicationLabel;
            System.Windows.Forms.Label loggersql_moduleLabel;
            System.Windows.Forms.Label loggersql_tableLabel;
            System.Windows.Forms.Label loggersql_databaseLabel;
            System.Windows.Forms.Label loggersql_freezequeryLabel;
            System.Windows.Forms.Label loggersql_queryLabel;
            System.Windows.Forms.Label loggersql_textLabel;
            System.Windows.Forms.Label loggersql_sqlactionLabel;
            System.Windows.Forms.Label loggersql_whereidLabel;
            System.Windows.Forms.Label loggersql_freezeentityLabel;
            System.Windows.Forms.Label loggersql_expirationdateLabel;
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormSQLView));
            this.panel_filters = new System.Windows.Forms.Panel();
            this.textBox_search_database = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox_search_application = new System.Windows.Forms.TextBox();
            this.dateTimePicker_search_datefrom = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.dateTimePicker_search_dateto = new System.Windows.Forms.DateTimePicker();
            this.button_load = new System.Windows.Forms.Button();
            this.button_delete = new System.Windows.Forms.Button();
            this.panel_right = new System.Windows.Forms.Panel();
            this.panel_data = new System.Windows.Forms.Panel();
            this.loggersql_expirationdateDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.loggerSQLBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.label5 = new System.Windows.Forms.Label();
            this.loggersql_usernameTextBox = new System.Windows.Forms.TextBox();
            this.loggersql_freezeentityTextBox = new System.Windows.Forms.TextBox();
            this.loggersql_datetimeDateTimePicker = new System.Windows.Forms.DateTimePicker();
            this.loggersql_whereidTextBox = new System.Windows.Forms.TextBox();
            this.loggersql_applicationTextBox = new System.Windows.Forms.TextBox();
            this.loggersql_sqlactionTextBox = new System.Windows.Forms.TextBox();
            this.loggersql_moduleTextBox = new System.Windows.Forms.TextBox();
            this.loggersql_textTextBox = new System.Windows.Forms.TextBox();
            this.loggersql_tableTextBox = new System.Windows.Forms.TextBox();
            this.loggersql_queryTextBox = new System.Windows.Forms.TextBox();
            this.loggersql_databaseTextBox = new System.Windows.Forms.TextBox();
            this.loggersql_freezequeryTextBox = new System.Windows.Forms.TextBox();
            this.panel_actions = new System.Windows.Forms.Panel();
            this.panel_list = new System.Windows.Forms.Panel();
            this.advancedDataGridView_main = new Zuby.ADGV.AdvancedDataGridView();
            this.loggersqlsqlactionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loggersqlapplicationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loggersqldatabaseDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loggersqltableDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loggersqlusernameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.loggersqldatetimeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            loggersql_usernameLabel = new System.Windows.Forms.Label();
            loggersql_datetimeLabel = new System.Windows.Forms.Label();
            loggersql_applicationLabel = new System.Windows.Forms.Label();
            loggersql_moduleLabel = new System.Windows.Forms.Label();
            loggersql_tableLabel = new System.Windows.Forms.Label();
            loggersql_databaseLabel = new System.Windows.Forms.Label();
            loggersql_freezequeryLabel = new System.Windows.Forms.Label();
            loggersql_queryLabel = new System.Windows.Forms.Label();
            loggersql_textLabel = new System.Windows.Forms.Label();
            loggersql_sqlactionLabel = new System.Windows.Forms.Label();
            loggersql_whereidLabel = new System.Windows.Forms.Label();
            loggersql_freezeentityLabel = new System.Windows.Forms.Label();
            loggersql_expirationdateLabel = new System.Windows.Forms.Label();
            this.panel_filters.SuspendLayout();
            this.panel_right.SuspendLayout();
            this.panel_data.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.loggerSQLBindingSource)).BeginInit();
            this.panel_actions.SuspendLayout();
            this.panel_list.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_main)).BeginInit();
            this.SuspendLayout();
            // 
            // loggersql_usernameLabel
            // 
            loggersql_usernameLabel.AutoSize = true;
            loggersql_usernameLabel.Location = new System.Drawing.Point(6, 6);
            loggersql_usernameLabel.Name = "loggersql_usernameLabel";
            loggersql_usernameLabel.Size = new System.Drawing.Size(58, 13);
            loggersql_usernameLabel.TabIndex = 0;
            loggersql_usernameLabel.Text = "Username:";
            // 
            // loggersql_datetimeLabel
            // 
            loggersql_datetimeLabel.AutoSize = true;
            loggersql_datetimeLabel.Location = new System.Drawing.Point(6, 45);
            loggersql_datetimeLabel.Name = "loggersql_datetimeLabel";
            loggersql_datetimeLabel.Size = new System.Drawing.Size(52, 13);
            loggersql_datetimeLabel.TabIndex = 2;
            loggersql_datetimeLabel.Text = "Datetime:";
            // 
            // loggersql_applicationLabel
            // 
            loggersql_applicationLabel.AutoSize = true;
            loggersql_applicationLabel.Location = new System.Drawing.Point(6, 123);
            loggersql_applicationLabel.Name = "loggersql_applicationLabel";
            loggersql_applicationLabel.Size = new System.Drawing.Size(62, 13);
            loggersql_applicationLabel.TabIndex = 4;
            loggersql_applicationLabel.Text = "Application:";
            // 
            // loggersql_moduleLabel
            // 
            loggersql_moduleLabel.AutoSize = true;
            loggersql_moduleLabel.Location = new System.Drawing.Point(6, 162);
            loggersql_moduleLabel.Name = "loggersql_moduleLabel";
            loggersql_moduleLabel.Size = new System.Drawing.Size(45, 13);
            loggersql_moduleLabel.TabIndex = 6;
            loggersql_moduleLabel.Text = "Module:";
            // 
            // loggersql_tableLabel
            // 
            loggersql_tableLabel.AutoSize = true;
            loggersql_tableLabel.Location = new System.Drawing.Point(6, 279);
            loggersql_tableLabel.Name = "loggersql_tableLabel";
            loggersql_tableLabel.Size = new System.Drawing.Size(37, 13);
            loggersql_tableLabel.TabIndex = 8;
            loggersql_tableLabel.Text = "Table:";
            // 
            // loggersql_databaseLabel
            // 
            loggersql_databaseLabel.AutoSize = true;
            loggersql_databaseLabel.Location = new System.Drawing.Point(6, 240);
            loggersql_databaseLabel.Name = "loggersql_databaseLabel";
            loggersql_databaseLabel.Size = new System.Drawing.Size(56, 13);
            loggersql_databaseLabel.TabIndex = 10;
            loggersql_databaseLabel.Text = "Database:";
            // 
            // loggersql_freezequeryLabel
            // 
            loggersql_freezequeryLabel.AutoSize = true;
            loggersql_freezequeryLabel.Location = new System.Drawing.Point(6, 426);
            loggersql_freezequeryLabel.Name = "loggersql_freezequeryLabel";
            loggersql_freezequeryLabel.Size = new System.Drawing.Size(79, 13);
            loggersql_freezequeryLabel.TabIndex = 14;
            loggersql_freezequeryLabel.Text = "Freezed Query:";
            // 
            // loggersql_queryLabel
            // 
            loggersql_queryLabel.AutoSize = true;
            loggersql_queryLabel.Location = new System.Drawing.Point(6, 495);
            loggersql_queryLabel.Name = "loggersql_queryLabel";
            loggersql_queryLabel.Size = new System.Drawing.Size(38, 13);
            loggersql_queryLabel.TabIndex = 16;
            loggersql_queryLabel.Text = "Query:";
            // 
            // loggersql_textLabel
            // 
            loggersql_textLabel.AutoSize = true;
            loggersql_textLabel.Location = new System.Drawing.Point(6, 564);
            loggersql_textLabel.Name = "loggersql_textLabel";
            loggersql_textLabel.Size = new System.Drawing.Size(31, 13);
            loggersql_textLabel.TabIndex = 18;
            loggersql_textLabel.Text = "Text:";
            // 
            // loggersql_sqlactionLabel
            // 
            loggersql_sqlactionLabel.AutoSize = true;
            loggersql_sqlactionLabel.Location = new System.Drawing.Point(6, 201);
            loggersql_sqlactionLabel.Name = "loggersql_sqlactionLabel";
            loggersql_sqlactionLabel.Size = new System.Drawing.Size(64, 13);
            loggersql_sqlactionLabel.TabIndex = 19;
            loggersql_sqlactionLabel.Text = "SQL Action:";
            // 
            // loggersql_whereidLabel
            // 
            loggersql_whereidLabel.AutoSize = true;
            loggersql_whereidLabel.Location = new System.Drawing.Point(6, 318);
            loggersql_whereidLabel.Name = "loggersql_whereidLabel";
            loggersql_whereidLabel.Size = new System.Drawing.Size(54, 13);
            loggersql_whereidLabel.TabIndex = 20;
            loggersql_whereidLabel.Text = "Where Id:";
            // 
            // loggersql_freezeentityLabel
            // 
            loggersql_freezeentityLabel.AutoSize = true;
            loggersql_freezeentityLabel.Location = new System.Drawing.Point(6, 357);
            loggersql_freezeentityLabel.Name = "loggersql_freezeentityLabel";
            loggersql_freezeentityLabel.Size = new System.Drawing.Size(77, 13);
            loggersql_freezeentityLabel.TabIndex = 22;
            loggersql_freezeentityLabel.Text = "Freezed Entity:";
            // 
            // loggersql_expirationdateLabel
            // 
            loggersql_expirationdateLabel.AutoSize = true;
            loggersql_expirationdateLabel.Location = new System.Drawing.Point(6, 84);
            loggersql_expirationdateLabel.Name = "loggersql_expirationdateLabel";
            loggersql_expirationdateLabel.Size = new System.Drawing.Size(82, 13);
            loggersql_expirationdateLabel.TabIndex = 24;
            loggersql_expirationdateLabel.Text = "Expiration Date:";
            // 
            // panel_filters
            // 
            this.panel_filters.Controls.Add(this.textBox_search_database);
            this.panel_filters.Controls.Add(this.label4);
            this.panel_filters.Controls.Add(this.label1);
            this.panel_filters.Controls.Add(this.textBox_search_application);
            this.panel_filters.Controls.Add(this.dateTimePicker_search_datefrom);
            this.panel_filters.Controls.Add(this.label3);
            this.panel_filters.Controls.Add(this.dateTimePicker_search_dateto);
            this.panel_filters.Controls.Add(this.button_load);
            this.panel_filters.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel_filters.Location = new System.Drawing.Point(0, 0);
            this.panel_filters.Name = "panel_filters";
            this.panel_filters.Size = new System.Drawing.Size(434, 114);
            this.panel_filters.TabIndex = 0;
            // 
            // textBox_search_database
            // 
            this.textBox_search_database.Location = new System.Drawing.Point(71, 60);
            this.textBox_search_database.Name = "textBox_search_database";
            this.textBox_search_database.Size = new System.Drawing.Size(206, 20);
            this.textBox_search_database.TabIndex = 15;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 63);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(53, 13);
            this.label4.TabIndex = 14;
            this.label4.Text = "Database";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(6, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(37, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Period";
            // 
            // textBox_search_application
            // 
            this.textBox_search_application.Location = new System.Drawing.Point(71, 34);
            this.textBox_search_application.Name = "textBox_search_application";
            this.textBox_search_application.Size = new System.Drawing.Size(206, 20);
            this.textBox_search_application.TabIndex = 13;
            // 
            // dateTimePicker_search_datefrom
            // 
            this.dateTimePicker_search_datefrom.CustomFormat = "yyyy-MM-dd";
            this.dateTimePicker_search_datefrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker_search_datefrom.Location = new System.Drawing.Point(71, 8);
            this.dateTimePicker_search_datefrom.Name = "dateTimePicker_search_datefrom";
            this.dateTimePicker_search_datefrom.Size = new System.Drawing.Size(100, 20);
            this.dateTimePicker_search_datefrom.TabIndex = 8;
            this.dateTimePicker_search_datefrom.ValueChanged += new System.EventHandler(this.dateTimePicker_search_datefrom_ValueChanged);
            this.dateTimePicker_search_datefrom.Leave += new System.EventHandler(this.dateTimePicker_search_datefrom_Leave);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(6, 37);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(59, 13);
            this.label3.TabIndex = 12;
            this.label3.Text = "Application";
            // 
            // dateTimePicker_search_dateto
            // 
            this.dateTimePicker_search_dateto.CustomFormat = "yyyy-MM-dd";
            this.dateTimePicker_search_dateto.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker_search_dateto.Location = new System.Drawing.Point(177, 8);
            this.dateTimePicker_search_dateto.Name = "dateTimePicker_search_dateto";
            this.dateTimePicker_search_dateto.Size = new System.Drawing.Size(100, 20);
            this.dateTimePicker_search_dateto.TabIndex = 9;
            this.dateTimePicker_search_dateto.ValueChanged += new System.EventHandler(this.dateTimePicker_search_dateto_ValueChanged);
            this.dateTimePicker_search_dateto.Leave += new System.EventHandler(this.dateTimePicker_search_dateto_Leave);
            // 
            // button_load
            // 
            this.button_load.Location = new System.Drawing.Point(9, 86);
            this.button_load.Name = "button_load";
            this.button_load.Size = new System.Drawing.Size(75, 23);
            this.button_load.TabIndex = 11;
            this.button_load.Text = "Load";
            this.button_load.UseVisualStyleBackColor = true;
            this.button_load.Click += new System.EventHandler(this.button_load_Click);
            // 
            // button_delete
            // 
            this.button_delete.Location = new System.Drawing.Point(3, 3);
            this.button_delete.Name = "button_delete";
            this.button_delete.Size = new System.Drawing.Size(75, 23);
            this.button_delete.TabIndex = 16;
            this.button_delete.Text = "Delete";
            this.button_delete.UseVisualStyleBackColor = true;
            this.button_delete.Click += new System.EventHandler(this.button_delete_Click);
            // 
            // panel_right
            // 
            this.panel_right.AutoScroll = true;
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
            this.panel_data.Controls.Add(loggersql_textLabel);
            this.panel_data.Controls.Add(loggersql_expirationdateLabel);
            this.panel_data.Controls.Add(loggersql_usernameLabel);
            this.panel_data.Controls.Add(this.loggersql_expirationdateDateTimePicker);
            this.panel_data.Controls.Add(this.label5);
            this.panel_data.Controls.Add(loggersql_freezeentityLabel);
            this.panel_data.Controls.Add(this.loggersql_usernameTextBox);
            this.panel_data.Controls.Add(this.loggersql_freezeentityTextBox);
            this.panel_data.Controls.Add(this.loggersql_datetimeDateTimePicker);
            this.panel_data.Controls.Add(loggersql_whereidLabel);
            this.panel_data.Controls.Add(loggersql_datetimeLabel);
            this.panel_data.Controls.Add(this.loggersql_whereidTextBox);
            this.panel_data.Controls.Add(this.loggersql_applicationTextBox);
            this.panel_data.Controls.Add(loggersql_sqlactionLabel);
            this.panel_data.Controls.Add(loggersql_applicationLabel);
            this.panel_data.Controls.Add(this.loggersql_sqlactionTextBox);
            this.panel_data.Controls.Add(this.loggersql_moduleTextBox);
            this.panel_data.Controls.Add(loggersql_moduleLabel);
            this.panel_data.Controls.Add(this.loggersql_textTextBox);
            this.panel_data.Controls.Add(this.loggersql_tableTextBox);
            this.panel_data.Controls.Add(loggersql_queryLabel);
            this.panel_data.Controls.Add(loggersql_tableLabel);
            this.panel_data.Controls.Add(this.loggersql_queryTextBox);
            this.panel_data.Controls.Add(this.loggersql_databaseTextBox);
            this.panel_data.Controls.Add(loggersql_freezequeryLabel);
            this.panel_data.Controls.Add(loggersql_databaseLabel);
            this.panel_data.Controls.Add(this.loggersql_freezequeryTextBox);
            this.panel_data.Location = new System.Drawing.Point(6, 42);
            this.panel_data.Name = "panel_data";
            this.panel_data.Size = new System.Drawing.Size(274, 637);
            this.panel_data.TabIndex = 2;
            // 
            // loggersql_expirationdateDateTimePicker
            // 
            this.loggersql_expirationdateDateTimePicker.CustomFormat = "yyyy-MM-dd HH:mm";
            this.loggersql_expirationdateDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.loggerSQLBindingSource, "loggersql_expirationdate", true));
            this.loggersql_expirationdateDateTimePicker.Enabled = false;
            this.loggersql_expirationdateDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.loggersql_expirationdateDateTimePicker.Location = new System.Drawing.Point(9, 100);
            this.loggersql_expirationdateDateTimePicker.Name = "loggersql_expirationdateDateTimePicker";
            this.loggersql_expirationdateDateTimePicker.Size = new System.Drawing.Size(150, 20);
            this.loggersql_expirationdateDateTimePicker.TabIndex = 25;
            // 
            // loggerSQLBindingSource
            // 
            this.loggerSQLBindingSource.DataSource = typeof(AB.Logger.Objects.LoggerSQL);
            this.loggerSQLBindingSource.CurrentChanged += new System.EventHandler(this.loggerSQLBindingSource_CurrentChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(18, 103);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(33, 13);
            this.label5.TabIndex = 26;
            this.label5.Text = "None";
            // 
            // loggersql_usernameTextBox
            // 
            this.loggersql_usernameTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerSQLBindingSource, "loggersql_username", true));
            this.loggersql_usernameTextBox.Location = new System.Drawing.Point(9, 22);
            this.loggersql_usernameTextBox.Name = "loggersql_usernameTextBox";
            this.loggersql_usernameTextBox.ReadOnly = true;
            this.loggersql_usernameTextBox.Size = new System.Drawing.Size(262, 20);
            this.loggersql_usernameTextBox.TabIndex = 1;
            // 
            // loggersql_freezeentityTextBox
            // 
            this.loggersql_freezeentityTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerSQLBindingSource, "loggersql_freezeentity", true));
            this.loggersql_freezeentityTextBox.Location = new System.Drawing.Point(9, 373);
            this.loggersql_freezeentityTextBox.Multiline = true;
            this.loggersql_freezeentityTextBox.Name = "loggersql_freezeentityTextBox";
            this.loggersql_freezeentityTextBox.ReadOnly = true;
            this.loggersql_freezeentityTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.loggersql_freezeentityTextBox.Size = new System.Drawing.Size(262, 50);
            this.loggersql_freezeentityTextBox.TabIndex = 23;
            // 
            // loggersql_datetimeDateTimePicker
            // 
            this.loggersql_datetimeDateTimePicker.CustomFormat = "yyyy-MM-dd HH:mm";
            this.loggersql_datetimeDateTimePicker.DataBindings.Add(new System.Windows.Forms.Binding("Value", this.loggerSQLBindingSource, "loggersql_datetime", true));
            this.loggersql_datetimeDateTimePicker.Enabled = false;
            this.loggersql_datetimeDateTimePicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.loggersql_datetimeDateTimePicker.Location = new System.Drawing.Point(9, 61);
            this.loggersql_datetimeDateTimePicker.Name = "loggersql_datetimeDateTimePicker";
            this.loggersql_datetimeDateTimePicker.Size = new System.Drawing.Size(150, 20);
            this.loggersql_datetimeDateTimePicker.TabIndex = 3;
            // 
            // loggersql_whereidTextBox
            // 
            this.loggersql_whereidTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerSQLBindingSource, "loggersql_whereid", true));
            this.loggersql_whereidTextBox.Location = new System.Drawing.Point(9, 334);
            this.loggersql_whereidTextBox.Name = "loggersql_whereidTextBox";
            this.loggersql_whereidTextBox.ReadOnly = true;
            this.loggersql_whereidTextBox.Size = new System.Drawing.Size(262, 20);
            this.loggersql_whereidTextBox.TabIndex = 21;
            // 
            // loggersql_applicationTextBox
            // 
            this.loggersql_applicationTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerSQLBindingSource, "loggersql_application", true));
            this.loggersql_applicationTextBox.Location = new System.Drawing.Point(9, 139);
            this.loggersql_applicationTextBox.Name = "loggersql_applicationTextBox";
            this.loggersql_applicationTextBox.ReadOnly = true;
            this.loggersql_applicationTextBox.Size = new System.Drawing.Size(262, 20);
            this.loggersql_applicationTextBox.TabIndex = 5;
            // 
            // loggersql_sqlactionTextBox
            // 
            this.loggersql_sqlactionTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerSQLBindingSource, "loggersql_sqlaction", true));
            this.loggersql_sqlactionTextBox.Location = new System.Drawing.Point(9, 217);
            this.loggersql_sqlactionTextBox.Name = "loggersql_sqlactionTextBox";
            this.loggersql_sqlactionTextBox.ReadOnly = true;
            this.loggersql_sqlactionTextBox.Size = new System.Drawing.Size(262, 20);
            this.loggersql_sqlactionTextBox.TabIndex = 20;
            // 
            // loggersql_moduleTextBox
            // 
            this.loggersql_moduleTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerSQLBindingSource, "loggersql_module", true));
            this.loggersql_moduleTextBox.Location = new System.Drawing.Point(9, 178);
            this.loggersql_moduleTextBox.Name = "loggersql_moduleTextBox";
            this.loggersql_moduleTextBox.ReadOnly = true;
            this.loggersql_moduleTextBox.Size = new System.Drawing.Size(262, 20);
            this.loggersql_moduleTextBox.TabIndex = 7;
            // 
            // loggersql_textTextBox
            // 
            this.loggersql_textTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerSQLBindingSource, "loggersql_text", true));
            this.loggersql_textTextBox.Location = new System.Drawing.Point(9, 580);
            this.loggersql_textTextBox.Multiline = true;
            this.loggersql_textTextBox.Name = "loggersql_textTextBox";
            this.loggersql_textTextBox.ReadOnly = true;
            this.loggersql_textTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.loggersql_textTextBox.Size = new System.Drawing.Size(262, 50);
            this.loggersql_textTextBox.TabIndex = 19;
            // 
            // loggersql_tableTextBox
            // 
            this.loggersql_tableTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerSQLBindingSource, "loggersql_table", true));
            this.loggersql_tableTextBox.Location = new System.Drawing.Point(9, 295);
            this.loggersql_tableTextBox.Name = "loggersql_tableTextBox";
            this.loggersql_tableTextBox.ReadOnly = true;
            this.loggersql_tableTextBox.Size = new System.Drawing.Size(262, 20);
            this.loggersql_tableTextBox.TabIndex = 9;
            // 
            // loggersql_queryTextBox
            // 
            this.loggersql_queryTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerSQLBindingSource, "loggersql_query", true));
            this.loggersql_queryTextBox.Location = new System.Drawing.Point(9, 511);
            this.loggersql_queryTextBox.Multiline = true;
            this.loggersql_queryTextBox.Name = "loggersql_queryTextBox";
            this.loggersql_queryTextBox.ReadOnly = true;
            this.loggersql_queryTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.loggersql_queryTextBox.Size = new System.Drawing.Size(262, 50);
            this.loggersql_queryTextBox.TabIndex = 17;
            // 
            // loggersql_databaseTextBox
            // 
            this.loggersql_databaseTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerSQLBindingSource, "loggersql_database", true));
            this.loggersql_databaseTextBox.Location = new System.Drawing.Point(9, 256);
            this.loggersql_databaseTextBox.Name = "loggersql_databaseTextBox";
            this.loggersql_databaseTextBox.ReadOnly = true;
            this.loggersql_databaseTextBox.Size = new System.Drawing.Size(262, 20);
            this.loggersql_databaseTextBox.TabIndex = 11;
            // 
            // loggersql_freezequeryTextBox
            // 
            this.loggersql_freezequeryTextBox.DataBindings.Add(new System.Windows.Forms.Binding("Text", this.loggerSQLBindingSource, "loggersql_freezequery", true));
            this.loggersql_freezequeryTextBox.Location = new System.Drawing.Point(9, 442);
            this.loggersql_freezequeryTextBox.Multiline = true;
            this.loggersql_freezequeryTextBox.Name = "loggersql_freezequeryTextBox";
            this.loggersql_freezequeryTextBox.ReadOnly = true;
            this.loggersql_freezequeryTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.loggersql_freezequeryTextBox.Size = new System.Drawing.Size(262, 50);
            this.loggersql_freezequeryTextBox.TabIndex = 15;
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
            this.panel_list.Location = new System.Drawing.Point(0, 114);
            this.panel_list.Name = "panel_list";
            this.panel_list.Size = new System.Drawing.Size(434, 398);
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
            this.loggersqlsqlactionDataGridViewTextBoxColumn,
            this.loggersqlapplicationDataGridViewTextBoxColumn,
            this.loggersqldatabaseDataGridViewTextBoxColumn,
            this.loggersqltableDataGridViewTextBoxColumn,
            this.loggersqlusernameDataGridViewTextBoxColumn,
            this.loggersqldatetimeDataGridViewTextBoxColumn});
            this.advancedDataGridView_main.DataSource = this.loggerSQLBindingSource;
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
            this.advancedDataGridView_main.Size = new System.Drawing.Size(434, 398);
            this.advancedDataGridView_main.TabIndex = 9;
            this.advancedDataGridView_main.SortStringChanged += new System.EventHandler(this.advancedDataGridView_main_SortStringChanged);
            this.advancedDataGridView_main.FilterStringChanged += new System.EventHandler(this.advancedDataGridView_main_FilterStringChanged);
            // 
            // loggersqlsqlactionDataGridViewTextBoxColumn
            // 
            this.loggersqlsqlactionDataGridViewTextBoxColumn.DataPropertyName = "loggersql_sqlaction";
            this.loggersqlsqlactionDataGridViewTextBoxColumn.HeaderText = "SQL";
            this.loggersqlsqlactionDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.loggersqlsqlactionDataGridViewTextBoxColumn.Name = "loggersqlsqlactionDataGridViewTextBoxColumn";
            this.loggersqlsqlactionDataGridViewTextBoxColumn.ReadOnly = true;
            this.loggersqlsqlactionDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.loggersqlsqlactionDataGridViewTextBoxColumn.Width = 60;
            // 
            // loggersqlapplicationDataGridViewTextBoxColumn
            // 
            this.loggersqlapplicationDataGridViewTextBoxColumn.DataPropertyName = "loggersql_application";
            this.loggersqlapplicationDataGridViewTextBoxColumn.HeaderText = "Application";
            this.loggersqlapplicationDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.loggersqlapplicationDataGridViewTextBoxColumn.Name = "loggersqlapplicationDataGridViewTextBoxColumn";
            this.loggersqlapplicationDataGridViewTextBoxColumn.ReadOnly = true;
            this.loggersqlapplicationDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.loggersqlapplicationDataGridViewTextBoxColumn.Width = 70;
            // 
            // loggersqldatabaseDataGridViewTextBoxColumn
            // 
            this.loggersqldatabaseDataGridViewTextBoxColumn.DataPropertyName = "loggersql_database";
            this.loggersqldatabaseDataGridViewTextBoxColumn.HeaderText = "Database";
            this.loggersqldatabaseDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.loggersqldatabaseDataGridViewTextBoxColumn.Name = "loggersqldatabaseDataGridViewTextBoxColumn";
            this.loggersqldatabaseDataGridViewTextBoxColumn.ReadOnly = true;
            this.loggersqldatabaseDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.loggersqldatabaseDataGridViewTextBoxColumn.Width = 70;
            // 
            // loggersqltableDataGridViewTextBoxColumn
            // 
            this.loggersqltableDataGridViewTextBoxColumn.DataPropertyName = "loggersql_table";
            this.loggersqltableDataGridViewTextBoxColumn.HeaderText = "Table";
            this.loggersqltableDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.loggersqltableDataGridViewTextBoxColumn.Name = "loggersqltableDataGridViewTextBoxColumn";
            this.loggersqltableDataGridViewTextBoxColumn.ReadOnly = true;
            this.loggersqltableDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.loggersqltableDataGridViewTextBoxColumn.Width = 70;
            // 
            // loggersqlusernameDataGridViewTextBoxColumn
            // 
            this.loggersqlusernameDataGridViewTextBoxColumn.DataPropertyName = "loggersql_username";
            this.loggersqlusernameDataGridViewTextBoxColumn.HeaderText = "Username";
            this.loggersqlusernameDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.loggersqlusernameDataGridViewTextBoxColumn.Name = "loggersqlusernameDataGridViewTextBoxColumn";
            this.loggersqlusernameDataGridViewTextBoxColumn.ReadOnly = true;
            this.loggersqlusernameDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            this.loggersqlusernameDataGridViewTextBoxColumn.Width = 80;
            // 
            // loggersqldatetimeDataGridViewTextBoxColumn
            // 
            this.loggersqldatetimeDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.loggersqldatetimeDataGridViewTextBoxColumn.DataPropertyName = "loggersql_datetime";
            dataGridViewCellStyle2.Format = "G";
            dataGridViewCellStyle2.NullValue = null;
            this.loggersqldatetimeDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            this.loggersqldatetimeDataGridViewTextBoxColumn.HeaderText = "Datetime";
            this.loggersqldatetimeDataGridViewTextBoxColumn.MinimumWidth = 22;
            this.loggersqldatetimeDataGridViewTextBoxColumn.Name = "loggersqldatetimeDataGridViewTextBoxColumn";
            this.loggersqldatetimeDataGridViewTextBoxColumn.ReadOnly = true;
            this.loggersqldatetimeDataGridViewTextBoxColumn.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Programmatic;
            // 
            // FormSQLView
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
            this.Name = "FormSQLView";
            this.Text = "SQL Logger";
            this.Load += new System.EventHandler(this.FormSQLView_Load);
            this.panel_filters.ResumeLayout(false);
            this.panel_filters.PerformLayout();
            this.panel_right.ResumeLayout(false);
            this.panel_data.ResumeLayout(false);
            this.panel_data.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.loggerSQLBindingSource)).EndInit();
            this.panel_actions.ResumeLayout(false);
            this.panel_list.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.advancedDataGridView_main)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_filters;
        private System.Windows.Forms.Panel panel_right;
        private System.Windows.Forms.Panel panel_list;
        private System.Windows.Forms.TextBox textBox_search_application;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button button_load;
        private System.Windows.Forms.DateTimePicker dateTimePicker_search_dateto;
        private System.Windows.Forms.DateTimePicker dateTimePicker_search_datefrom;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox textBox_search_database;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.BindingSource loggerSQLBindingSource;
        private System.Windows.Forms.DateTimePicker loggersql_datetimeDateTimePicker;
        private System.Windows.Forms.TextBox loggersql_usernameTextBox;
        private System.Windows.Forms.TextBox loggersql_textTextBox;
        private System.Windows.Forms.TextBox loggersql_queryTextBox;
        private System.Windows.Forms.TextBox loggersql_freezequeryTextBox;
        private System.Windows.Forms.TextBox loggersql_databaseTextBox;
        private System.Windows.Forms.TextBox loggersql_tableTextBox;
        private System.Windows.Forms.TextBox loggersql_moduleTextBox;
        private System.Windows.Forms.TextBox loggersql_applicationTextBox;
        private System.Windows.Forms.TextBox loggersql_whereidTextBox;
        private System.Windows.Forms.TextBox loggersql_sqlactionTextBox;
        private System.Windows.Forms.TextBox loggersql_freezeentityTextBox;
        private System.Windows.Forms.Button button_delete;
        private System.Windows.Forms.DateTimePicker loggersql_expirationdateDateTimePicker;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel_actions;
        private System.Windows.Forms.Panel panel_data;
        private Zuby.ADGV.AdvancedDataGridView advancedDataGridView_main;
        private System.Windows.Forms.DataGridViewTextBoxColumn loggersqlsqlactionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loggersqlapplicationDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loggersqldatabaseDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loggersqltableDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loggersqlusernameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn loggersqldatetimeDataGridViewTextBoxColumn;
    }
}