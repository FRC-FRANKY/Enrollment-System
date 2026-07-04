using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAST_NA_JUD
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            try
            {
                System.IO.File.AppendAllText(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "LAST_NA_JUD_constructor_log.txt"), "Form1 constructor invoked at: " + DateTime.Now.ToString() + Environment.NewLine);
            }
            catch { }
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }

        private void LoadCardImages()
        {
            try
            {
                string basePath = AppDomain.CurrentDomain.BaseDirectory;
                string resourcePath = System.IO.Path.Combine(basePath, "Resources");
                string[] candidatePaths = new[]
                {
                    resourcePath,
                    System.IO.Path.Combine(basePath, "..", "Resources"),
                    System.IO.Path.Combine(basePath, "..", "..", "Resources")
                };

                resourcePath = candidatePaths.FirstOrDefault(System.IO.Directory.Exists) ?? resourcePath;

                LoadImageIfExists(pictureBoxLogo, System.IO.Path.Combine(resourcePath, "School-Logo.png"));
                LoadImageIfExists(pictureBoxSubject, System.IO.Path.Combine(resourcePath, "Subject_Entry.png"));
                LoadImageIfExists(pictureBoxSchedule, System.IO.Path.Combine(resourcePath, "Subject_Schedule.png"));
                LoadImageIfExists(pictureBoxStudent, System.IO.Path.Combine(resourcePath, "Students_Enrollment.png"));
            }
            catch (Exception ex)
            {
                TryLogError("LAST_NA_JUD_image_load_error.txt", ex.ToString());
            }
        }

        private void LoadImageIfExists(PictureBox pictureBox, string imagePath)
        {
            if (System.IO.File.Exists(imagePath))
            {
                pictureBox.Image = System.Drawing.Image.FromFile(imagePath);
            }
            else
            {
                TryLogError("LAST_NA_JUD_image_load_error.txt", $"Missing image file: {imagePath}");
            }
        }

        private void TryLogError(string fileName, string message)
        {
            try
            {
                System.IO.File.AppendAllText(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), fileName), message + Environment.NewLine);
            }
            catch { }
        }

        private void SubjectEntryButton_Click(object sender, EventArgs e)
        {
            SubjectEntry entry = new SubjectEntry();
            entry.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LogFormLoad();
            LoadCardImages();
        }

        private void LogFormLoad()
        {
            try
            {
                System.IO.File.AppendAllText(System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "LAST_NA_JUD_form_log.txt"), "Form1_Load invoked at: " + DateTime.Now.ToString() + Environment.NewLine);
            }
            catch { }
        }

        private void SubjectScheduleEntry_Click(object sender, EventArgs e)
        {
            Subject_Schedule_Entry subject_Schedule_Entry = new Subject_Schedule_Entry();   
            subject_Schedule_Entry.Show();
            this.Hide();
        }

        private void StudentEnrollmentEntryButton_Click(object sender, EventArgs e)
        {
            Student_Schedule_Entry student_Schedule_Entry_ = new Student_Schedule_Entry();
            student_Schedule_Entry_.Show();
            this.Hide();
        }

        private void ExitButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
