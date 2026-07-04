using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LAST_NA_JUD
{
    public partial class Subject_Schedule_Entry : Form
    {
        public Subject_Schedule_Entry()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }
        string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=\"C:\\Users\\April29\\Desktop\\ALY\\FINAL ENROLLMENT\\Prak.accdb\"";

        private void SaveButton_Click(object sender, EventArgs e)
        {
                //***************** FOR THE SUBJECTFILE ******************************************

                OleDbConnection thisConnection = new OleDbConnection(connectionString);
                string sql = "SELECT * FROM SUBJECTSCHEDFILE";
                OleDbDataAdapter thisAdapter = new OleDbDataAdapter(sql, thisConnection);
                OleDbCommandBuilder thisBuilder = new OleDbCommandBuilder(thisAdapter);

                DataSet thisDataSet = new DataSet();

                // Primary key setup by initializing the PrimaryKey property of the DataTable implicitly, simply setup keys object for defining primary key.
                thisAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                thisAdapter.Fill(thisDataSet, "SubjectSchedFile"); // Fill DataSet using the query defined for DataAdapter

                DataRow findRow = thisDataSet.Tables["SubjectSchedFile"].Rows.Find(SubjectEDPCodeTextBox.Text);
                if (findRow == null)
                {
                    DataRow thisRow = thisDataSet.Tables["SubjectSchedFile"].NewRow();
                    thisRow["SSFEDPCODE"] = SubjectEDPCodeTextBox.Text;
                    thisRow["SSFSUBJCODE"] = SubjectCodeTextBox.Text;
                    thisRow["SSFSTARTTIME"] = TimeStartTextBox.Text;
                    thisRow["SSFENDTIME"] = TimeEndTextBox.Text;
                    thisRow["SSFDAYS"] = DaysTextBox.Text;
                    thisRow["SSFROOM"] = RoomTextBox.Text;
                    thisRow["SSFFXM"] = AmPmComboBox.Text;
                    thisRow["SSFSECTION"] = SectionTextBox.Text;
                    thisRow["SFFSCHOOLYEAR"] = SchoolYearTextBox.Text;

                    thisDataSet.Tables["SubjectSchedFile"].Rows.Add(thisRow);
                    thisAdapter.Update(thisDataSet, "SubjectSchedFile");
                    MessageBox.Show("Entry Recorded");
                }
                else
                {
                    MessageBox.Show("Duplicate Entry");
                }
            }

        private void BackButton_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }
    }
    }






