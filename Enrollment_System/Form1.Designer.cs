namespace LAST_NA_JUD
{
    partial class Form1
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
            this.headerPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.pictureBoxLogo = new System.Windows.Forms.PictureBox();
            this.headerTableLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.headerTextLayout = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanelCards = new System.Windows.Forms.TableLayoutPanel();
            this.cardPanel1 = new System.Windows.Forms.Panel();
            this.cardPanel2 = new System.Windows.Forms.Panel();
            this.cardPanel3 = new System.Windows.Forms.Panel();
            this.cardLayout1 = new System.Windows.Forms.TableLayoutPanel();
            this.cardLayout2 = new System.Windows.Forms.TableLayoutPanel();
            this.cardLayout3 = new System.Windows.Forms.TableLayoutPanel();
            this.cardTitleLabel1 = new System.Windows.Forms.Label();
            this.cardTitleLabel2 = new System.Windows.Forms.Label();
            this.cardTitleLabel3 = new System.Windows.Forms.Label();
            this.pictureBoxSubject = new System.Windows.Forms.PictureBox();
            this.pictureBoxSchedule = new System.Windows.Forms.PictureBox();
            this.pictureBoxStudent = new System.Windows.Forms.PictureBox();
            this.openSubjectBtn = new System.Windows.Forms.Button();
            this.openScheduleBtn = new System.Windows.Forms.Button();
            this.openStudentBtn = new System.Windows.Forms.Button();
            this.cardLine1 = new System.Windows.Forms.Panel();
            this.cardLine2 = new System.Windows.Forms.Panel();
            this.cardLine3 = new System.Windows.Forms.Panel();
            this.cardDescriptionLabel1 = new System.Windows.Forms.Label();
            this.cardDescriptionLabel2 = new System.Windows.Forms.Label();
            this.cardDescriptionLabel3 = new System.Windows.Forms.Label();
            this.footerPanel = new System.Windows.Forms.Panel();
            this.footerLabel = new System.Windows.Forms.Label();
            this.ExitButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Padding = new System.Windows.Forms.Padding(12);
            this.headerPanel.Height = 160;
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.TabIndex = 0;
            this.headerPanel.Controls.Add(this.headerTableLayoutPanel);
            // 
            // pictureBoxLogo
            // 
            this.pictureBoxLogo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pictureBoxLogo.Name = "pictureBoxLogo";
            this.pictureBoxLogo.Size = new System.Drawing.Size(96, 96);
            this.pictureBoxLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxLogo.TabIndex = 1;
            this.pictureBoxLogo.TabStop = false;
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = false;
            this.titleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.TabIndex = 2;
            this.titleLabel.Text = "UNIVERSITY ENROLLMENT SYSTEM";
            this.titleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.AutoSize = false;
            this.subtitleLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.TabIndex = 3;
            this.subtitleLabel.Text = "Manage Subjects, Schedules and Student Enrollments";
            this.subtitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // headerTableLayoutPanel
            // 
            this.headerTableLayoutPanel.ColumnCount = 3;
            this.headerTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.headerTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.headerTableLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 120F));
            this.headerTableLayoutPanel.Controls.Add(this.pictureBoxLogo, 0, 0);
            this.headerTableLayoutPanel.Controls.Add(this.headerTextLayout, 1, 0);
            this.headerTableLayoutPanel.Controls.Add(this.ExitButton, 2, 0);
            this.headerTableLayoutPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerTableLayoutPanel.Location = new System.Drawing.Point(12, 12);
            this.headerTableLayoutPanel.Name = "headerTableLayoutPanel";
            this.headerTableLayoutPanel.RowCount = 1;
            this.headerTableLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.headerTableLayoutPanel.TabIndex = 13;
            // 
            // headerTextLayout
            // 
            this.headerTextLayout.ColumnCount = 1;
            this.headerTextLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.headerTextLayout.Controls.Add(this.titleLabel, 0, 0);
            this.headerTextLayout.Controls.Add(this.subtitleLabel, 0, 1);
            this.headerTextLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerTextLayout.Location = new System.Drawing.Point(120, 0);
            this.headerTextLayout.Name = "headerTextLayout";
            this.headerTextLayout.Padding = new System.Windows.Forms.Padding(12, 14, 0, 10);
            this.headerTextLayout.RowCount = 2;
            this.headerTextLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 65F));
            this.headerTextLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 35F));
            this.headerTextLayout.TabIndex = 14;
            // 
            this.cardPanel1.BackColor = System.Drawing.Color.White;
            this.cardPanel1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cardPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPanel1.Margin = new System.Windows.Forms.Padding(16);
            this.cardPanel1.Padding = new System.Windows.Forms.Padding(32);
            this.cardPanel1.Name = "cardPanel1";
            this.cardPanel1.TabIndex = 3;
            this.cardPanel1.Controls.Add(this.cardLayout1);
            // 
            // cardPanel2
            // 
            this.cardPanel2.BackColor = System.Drawing.Color.White;
            this.cardPanel2.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cardPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPanel2.Margin = new System.Windows.Forms.Padding(16);
            this.cardPanel2.Padding = new System.Windows.Forms.Padding(24);
            this.cardPanel2.Name = "cardPanel2";
            this.cardPanel2.TabIndex = 4;
            this.cardPanel2.Controls.Add(this.cardLayout2);
            // 
            // cardPanel3
            // 
            this.cardPanel3.BackColor = System.Drawing.Color.White;
            this.cardPanel3.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cardPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardPanel3.Margin = new System.Windows.Forms.Padding(16);
            this.cardPanel3.Padding = new System.Windows.Forms.Padding(24);
            this.cardPanel3.Name = "cardPanel3";
            this.cardPanel3.TabIndex = 5;
            this.cardPanel3.Controls.Add(this.cardLayout3);
            // 
            // cardTitleLabel1
            // 
            this.cardTitleLabel1.AutoSize = true;
            this.cardTitleLabel1.Dock = System.Windows.Forms.DockStyle.None;
            this.cardTitleLabel1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cardTitleLabel1.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.cardTitleLabel1.Name = "cardTitleLabel1";
            this.cardTitleLabel1.TabIndex = 6;
            this.cardTitleLabel1.Text = "SUBJECT ENTRY";
            this.cardTitleLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cardTitleLabel1.Margin = new System.Windows.Forms.Padding(0, 16, 0, 16);
            // 
            // cardLine1
            // 
            this.cardLine1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(114)))), ((int)(((byte)(255)))));
            this.cardLine1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLine1.Location = new System.Drawing.Point(0, 0);
            this.cardLine1.Name = "cardLine1";
            this.cardLine1.Size = new System.Drawing.Size(320, 2);
            this.cardLine1.TabIndex = 13;
            // 
            // cardDescriptionLabel1
            // 
            this.cardDescriptionLabel1.AutoSize = true;
            this.cardDescriptionLabel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDescriptionLabel1.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cardDescriptionLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(96)))), ((int)(((byte)(111)))));
            this.cardDescriptionLabel1.Name = "cardDescriptionLabel1";
            this.cardDescriptionLabel1.TabIndex = 14;
            this.cardDescriptionLabel1.Text = "Add, update and manage subject information";
            this.cardDescriptionLabel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cardDescriptionLabel1.Margin = new System.Windows.Forms.Padding(8, 0, 8, 12);
            // 
            // pictureBoxSubject
            // 
            this.pictureBoxSubject.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBoxSubject.Name = "pictureBoxSubject";
            this.pictureBoxSubject.Size = new System.Drawing.Size(96, 96);
            this.pictureBoxSubject.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxSubject.TabIndex = 7;
            this.pictureBoxSubject.TabStop = false;
            this.pictureBoxSubject.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            // 
            // openSubjectBtn
            // 
            this.openSubjectBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.openSubjectBtn.FlatAppearance.BorderSize = 0;
            this.openSubjectBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.openSubjectBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.openSubjectBtn.ForeColor = System.Drawing.Color.White;
            this.openSubjectBtn.Margin = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.openSubjectBtn.Name = "openSubjectBtn";
            this.openSubjectBtn.Size = new System.Drawing.Size(0, 52);
            this.openSubjectBtn.TabIndex = 7;
            this.openSubjectBtn.Text = "Open Module";
            this.openSubjectBtn.UseVisualStyleBackColor = true;
            this.openSubjectBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(101)))), ((int)(((byte)(255)))));
            this.openSubjectBtn.Click += new System.EventHandler(this.SubjectEntryButton_Click);
            // 
            // cardTitleLabel2
            // 
            this.cardTitleLabel2.AutoSize = true;
            this.cardTitleLabel2.Dock = System.Windows.Forms.DockStyle.None;
            this.cardTitleLabel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cardTitleLabel2.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.cardTitleLabel2.Name = "cardTitleLabel2";
            this.cardTitleLabel2.TabIndex = 8;
            this.cardTitleLabel2.Text = "SUBJECT SCHEDULE ENTRY";
            this.cardTitleLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cardTitleLabel2.Margin = new System.Windows.Forms.Padding(0, 16, 0, 16);
            // 
            // cardLine2
            // 
            this.cardLine2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(171)))), ((int)(((byte)(79)))));
            this.cardLine2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLine2.Location = new System.Drawing.Point(0, 0);
            this.cardLine2.Name = "cardLine2";
            this.cardLine2.Size = new System.Drawing.Size(320, 2);
            this.cardLine2.TabIndex = 14;
            // 
            // cardDescriptionLabel2
            // 
            this.cardDescriptionLabel2.AutoSize = true;
            this.cardDescriptionLabel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDescriptionLabel2.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cardDescriptionLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(96)))), ((int)(((byte)(111)))));
            this.cardDescriptionLabel2.Name = "cardDescriptionLabel2";
            this.cardDescriptionLabel2.TabIndex = 15;
            this.cardDescriptionLabel2.Text = "Create and manage subject schedules";
            this.cardDescriptionLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cardDescriptionLabel2.Margin = new System.Windows.Forms.Padding(8, 0, 8, 12);
            // 
            // pictureBoxSchedule
            // 
            this.pictureBoxSchedule.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBoxSchedule.Name = "pictureBoxSchedule";
            this.pictureBoxSchedule.Size = new System.Drawing.Size(96, 96);
            this.pictureBoxSchedule.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxSchedule.TabIndex = 10;
            this.pictureBoxSchedule.TabStop = false;
            this.pictureBoxSchedule.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            // 
            // openScheduleBtn
            // 
            this.openScheduleBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.openScheduleBtn.FlatAppearance.BorderSize = 0;
            this.openScheduleBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.openScheduleBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.openScheduleBtn.ForeColor = System.Drawing.Color.White;
            this.openScheduleBtn.Margin = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.openScheduleBtn.Name = "openScheduleBtn";
            this.openScheduleBtn.Size = new System.Drawing.Size(0, 52);
            this.openScheduleBtn.TabIndex = 9;
            this.openScheduleBtn.Text = "Open Module";
            this.openScheduleBtn.UseVisualStyleBackColor = true;
            this.openScheduleBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(101)))), ((int)(((byte)(255)))));
            this.openScheduleBtn.Click += new System.EventHandler(this.SubjectScheduleEntry_Click);
            // 
            // cardTitleLabel3
            // 
            this.cardTitleLabel3.AutoSize = true;
            this.cardTitleLabel3.Dock = System.Windows.Forms.DockStyle.None;
            this.cardTitleLabel3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.cardTitleLabel3.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.cardTitleLabel3.Name = "cardTitleLabel3";
            this.cardTitleLabel3.TabIndex = 10;
            this.cardTitleLabel3.Text = "STUDENT ENROLLMENT ENTRY";
            this.cardTitleLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cardTitleLabel3.Margin = new System.Windows.Forms.Padding(0, 16, 0, 16);
            // 
            // cardLine3
            // 
            this.cardLine3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(81)))), ((int)(((byte)(74)))), ((int)(((byte)(171)))));
            this.cardLine3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLine3.Location = new System.Drawing.Point(0, 0);
            this.cardLine3.Name = "cardLine3";
            this.cardLine3.Size = new System.Drawing.Size(320, 2);
            this.cardLine3.TabIndex = 16;
            // 
            // cardDescriptionLabel3
            // 
            this.cardDescriptionLabel3.AutoSize = true;
            this.cardDescriptionLabel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardDescriptionLabel3.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cardDescriptionLabel3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(96)))), ((int)(((byte)(111)))));
            this.cardDescriptionLabel3.Name = "cardDescriptionLabel3";
            this.cardDescriptionLabel3.TabIndex = 17;
            this.cardDescriptionLabel3.Text = "Enroll students and manage enrollment records";
            this.cardDescriptionLabel3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.cardDescriptionLabel3.Margin = new System.Windows.Forms.Padding(8, 0, 8, 12);
            // 
            // pictureBoxStudent
            // 
            this.pictureBoxStudent.Dock = System.Windows.Forms.DockStyle.Top;
            this.pictureBoxStudent.Name = "pictureBoxStudent";
            this.pictureBoxStudent.Size = new System.Drawing.Size(96, 96);
            this.pictureBoxStudent.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxStudent.TabIndex = 12;
            this.pictureBoxStudent.TabStop = false;
            this.pictureBoxStudent.Margin = new System.Windows.Forms.Padding(0, 0, 0, 16);
            // 
            // openStudentBtn
            // 
            this.openStudentBtn.Dock = System.Windows.Forms.DockStyle.Fill;
            this.openStudentBtn.FlatAppearance.BorderSize = 0;
            this.openStudentBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.openStudentBtn.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.openStudentBtn.ForeColor = System.Drawing.Color.White;
            this.openStudentBtn.Margin = new System.Windows.Forms.Padding(0, 20, 0, 0);
            this.openStudentBtn.Name = "openStudentBtn";
            this.openStudentBtn.Size = new System.Drawing.Size(0, 52);
            this.openStudentBtn.TabIndex = 11;
            this.openStudentBtn.Text = "Open Module";
            this.openStudentBtn.UseVisualStyleBackColor = true;
            this.openStudentBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(101)))), ((int)(((byte)(255)))));
            this.openStudentBtn.Click += new System.EventHandler(this.StudentEnrollmentEntryButton_Click);
            // 
            // ExitButton
            // 
            this.ExitButton.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.ExitButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(219)))), ((int)(((byte)(54)))), ((int)(((byte)(67)))));
            this.ExitButton.FlatAppearance.BorderSize = 0;
            this.ExitButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ExitButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.ExitButton.ForeColor = System.Drawing.Color.White;
            this.ExitButton.Margin = new System.Windows.Forms.Padding(0, 14, 0, 14);
            this.ExitButton.Name = "ExitButton";
            this.ExitButton.Size = new System.Drawing.Size(120, 42);
            this.ExitButton.TabIndex = 9;
            this.ExitButton.Text = "Exit";
            this.ExitButton.UseVisualStyleBackColor = true;
            this.ExitButton.Click += new System.EventHandler(this.ExitButton_Click);
            // 
            // footerPanel
            // 
            this.footerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(241)))), ((int)(((byte)(249)))));
            this.footerPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.footerPanel.Location = new System.Drawing.Point(0, 640);
            this.footerPanel.Name = "footerPanel";
            this.footerPanel.Size = new System.Drawing.Size(1080, 40);
            this.footerPanel.TabIndex = 16;
            this.footerPanel.Controls.Add(this.footerLabel);
            // 
            // footerLabel
            // 
            this.footerLabel.AutoSize = false;
            this.footerLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.footerLabel.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.footerLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(96)))), ((int)(((byte)(111)))));
            this.footerLabel.Location = new System.Drawing.Point(0, 0);
            this.footerLabel.Name = "footerLabel";
            this.footerLabel.Padding = new System.Windows.Forms.Padding(16, 0, 0, 0);
            this.footerLabel.TabIndex = 0;
            this.footerLabel.Text = "© 2024 University Enrollment System. All rights reserved.";
            this.footerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanelCards
            // 
            this.tableLayoutPanelCards.ColumnCount = 3;
            this.tableLayoutPanelCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanelCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanelCards.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanelCards.Controls.Add(this.cardPanel1, 0, 0);
            this.tableLayoutPanelCards.Controls.Add(this.cardPanel2, 1, 0);
            this.tableLayoutPanelCards.Controls.Add(this.cardPanel3, 2, 0);
            this.tableLayoutPanelCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanelCards.Location = new System.Drawing.Point(0, 110);
            this.tableLayoutPanelCards.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanelCards.Name = "tableLayoutPanelCards";
            this.tableLayoutPanelCards.Padding = new System.Windows.Forms.Padding(24);
            this.tableLayoutPanelCards.RowCount = 1;
            this.tableLayoutPanelCards.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanelCards.GrowStyle = System.Windows.Forms.TableLayoutPanelGrowStyle.FixedSize;
            this.tableLayoutPanelCards.TabIndex = 12;
            // 
            // cardLayout1
            // 
            this.cardLayout1.ColumnCount = 1;
            this.cardLayout1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardLayout1.Controls.Add(this.pictureBoxSubject, 0, 0);
            this.cardLayout1.Controls.Add(this.cardTitleLabel1, 0, 1);
            this.cardLayout1.Controls.Add(this.cardLine1, 0, 2);
            this.cardLayout1.Controls.Add(this.cardDescriptionLabel1, 0, 3);
            this.cardLayout1.Controls.Add(this.openSubjectBtn, 0, 5);
            this.cardLayout1.Controls.Add(new System.Windows.Forms.Panel(), 0, 4);
            this.cardLayout1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLayout1.Location = new System.Drawing.Point(0, 0);
            this.cardLayout1.Name = "cardLayout1";
            this.cardLayout1.RowCount = 6;
            this.cardLayout1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.cardLayout1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cardLayout1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 4F));
            this.cardLayout1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cardLayout1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardLayout1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.cardLayout1.Size = new System.Drawing.Size(320, 360);
            this.cardLayout1.TabIndex = 13;
            // 
            // cardLayout2
            // 
            this.cardLayout2.ColumnCount = 1;
            this.cardLayout2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardLayout2.Controls.Add(this.pictureBoxSchedule, 0, 0);
            this.cardLayout2.Controls.Add(this.cardTitleLabel2, 0, 1);
            this.cardLayout2.Controls.Add(this.cardLine2, 0, 2);
            this.cardLayout2.Controls.Add(this.cardDescriptionLabel2, 0, 3);
            this.cardLayout2.Controls.Add(this.openScheduleBtn, 0, 5);
            this.cardLayout2.Controls.Add(new System.Windows.Forms.Panel(), 0, 4);
            this.cardLayout2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLayout2.Location = new System.Drawing.Point(0, 0);
            this.cardLayout2.Name = "cardLayout2";
            this.cardLayout2.RowCount = 6;
            this.cardLayout2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.cardLayout2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cardLayout2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 4F));
            this.cardLayout2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cardLayout2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardLayout2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.cardLayout2.Size = new System.Drawing.Size(320, 360);
            this.cardLayout2.TabIndex = 14;
            // 
            // cardLayout3
            // 
            this.cardLayout3.ColumnCount = 1;
            this.cardLayout3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardLayout3.Controls.Add(this.pictureBoxStudent, 0, 0);
            this.cardLayout3.Controls.Add(this.cardTitleLabel3, 0, 1);
            this.cardLayout3.Controls.Add(this.cardLine3, 0, 2);
            this.cardLayout3.Controls.Add(this.cardDescriptionLabel3, 0, 3);
            this.cardLayout3.Controls.Add(this.openStudentBtn, 0, 5);
            this.cardLayout3.Controls.Add(new System.Windows.Forms.Panel(), 0, 4);
            this.cardLayout3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cardLayout3.Location = new System.Drawing.Point(0, 0);
            this.cardLayout3.Name = "cardLayout3";
            this.cardLayout3.RowCount = 6;
            this.cardLayout3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.cardLayout3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cardLayout3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 4F));
            this.cardLayout3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.AutoSize));
            this.cardLayout3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.cardLayout3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.cardLayout3.Size = new System.Drawing.Size(320, 360);
            this.cardLayout3.TabIndex = 15;
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(1080, 700);
            this.Controls.Add(this.footerPanel);
            this.Controls.Add(this.tableLayoutPanelCards);
            this.Controls.Add(this.headerPanel);
            this.Name = "Form1";
            this.Text = "UNIVERSITY ENROLLMENT SYSTEM";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.PictureBox pictureBoxLogo;
        private System.Windows.Forms.TableLayoutPanel headerTableLayoutPanel;
        private System.Windows.Forms.TableLayoutPanel headerTextLayout;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanelCards;
        private System.Windows.Forms.Panel cardPanel1;
        private System.Windows.Forms.Panel cardPanel2;
        private System.Windows.Forms.Panel cardPanel3;
        private System.Windows.Forms.TableLayoutPanel cardLayout1;
        private System.Windows.Forms.TableLayoutPanel cardLayout2;
        private System.Windows.Forms.TableLayoutPanel cardLayout3;
        private System.Windows.Forms.Label cardTitleLabel1;
        private System.Windows.Forms.Label cardTitleLabel2;
        private System.Windows.Forms.Label cardTitleLabel3;
        private System.Windows.Forms.PictureBox pictureBoxSubject;
        private System.Windows.Forms.PictureBox pictureBoxSchedule;
        private System.Windows.Forms.PictureBox pictureBoxStudent;
        private System.Windows.Forms.Button openSubjectBtn;
        private System.Windows.Forms.Button openScheduleBtn;
        private System.Windows.Forms.Button openStudentBtn;
            private System.Windows.Forms.Button ExitButton;
            private System.Windows.Forms.Panel cardLine1;
            private System.Windows.Forms.Panel cardLine2;
            private System.Windows.Forms.Panel cardLine3;
            private System.Windows.Forms.Label cardDescriptionLabel1;
            private System.Windows.Forms.Label cardDescriptionLabel2;
            private System.Windows.Forms.Label cardDescriptionLabel3;
            private System.Windows.Forms.Panel footerPanel;
            private System.Windows.Forms.Label footerLabel;
    }
}

