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
    public partial class SubjectEntry : Form
    {
        public SubjectEntry()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
        }
        string connectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\ALY\FINAL ENROLLMENT\Prak.accdb";
        private void SaveButton_Click(object sender, EventArgs e)
        {
            try
            {
                // Initialize the connection and adapter for SUBJECTFILE
                OleDbConnection thisConnection = new OleDbConnection(connectionString);
                string sql = "SELECT * FROM SUBJECTFILE";
                OleDbDataAdapter thisAdapter = new OleDbDataAdapter(sql, thisConnection);
                OleDbCommandBuilder thisBuilder = new OleDbCommandBuilder(thisAdapter);

                DataSet thisDataSet = new DataSet();

                // Set MissingSchemaAction to AddWithKey
                thisAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                thisAdapter.Fill(thisDataSet, "SUBJECTFILE"); // Fill DataSet using the query defined for DataAdapter

                // Ensure the primary key is set correctly
                DataTable subjectTable = thisDataSet.Tables["SUBJECTFILE"];
                subjectTable.PrimaryKey = new DataColumn[] { subjectTable.Columns["SFSUBJCODE"] };

                DataRow findRow = subjectTable.Rows.Find(SubjectCodeTextBox.Text);
                if (findRow == null)
                {
                    DataRow thisRow = subjectTable.NewRow();
                    thisRow["SFSUBJCODE"] = SubjectCodeTextBox.Text;
                    thisRow["SFSUBJDESC"] = DescriptionTextBox.Text;
                    thisRow["SFSUBJUNITS"] = Convert.ToInt16(UnitsTextBox.Text);
                    thisRow["SFSUBJCATEGORY"] = CategoryComboBox.Text.Substring(0, 3);
                    thisRow["SFSUBJOFFRNG"] = Convert.ToUInt16(OfferingComboBox.Text.Substring(0, 1));

                    subjectTable.Rows.Add(thisRow);
                    thisAdapter.Update(thisDataSet, "SUBJECTFILE");

                    //*****************   TODO: Save DATA TO SUBJPREQFILE **********************************
                    OleDbConnection requisiteConnection = new OleDbConnection(connectionString);
                    string requisite = "SELECT * FROM SUBJECTPREQFILE";
                    OleDbDataAdapter requisiteAdapter = new OleDbDataAdapter(requisite, requisiteConnection);
                    OleDbCommandBuilder requisiteBuilder = new OleDbCommandBuilder(requisiteAdapter);

                    // Set MissingSchemaAction to AddWithKey to fetch primary key information
                    requisiteAdapter.MissingSchemaAction = MissingSchemaAction.AddWithKey;
                    requisiteAdapter.Fill(thisDataSet, "SUBJECTPREQFILE");

                    // Setup primary key for SUBJECPREQFILE table
                    DataTable requisiteTable = thisDataSet.Tables["SUBJECTPREQFILE"];
                    requisiteTable.PrimaryKey = new DataColumn[]
                    {
                     requisiteTable.Columns["SUBJCODE"],
                     requisiteTable.Columns["SUBJPRECODE"]
                    };

                    // Values to be searched
                    string[] valuesToSearch = new string[2];
                    valuesToSearch[0] = SubjectCodeTextBox.Text;
                    valuesToSearch[1] = RequisiteTextBox.Text;

                    DataRow findRequisiteRow = requisiteTable.Rows.Find(valuesToSearch);
                    if (findRequisiteRow == null)
                    {
                        DataRow thisRequisiteRow = requisiteTable.NewRow();
                        thisRequisiteRow["SUBJCODE"] = SubjectCodeTextBox.Text;
                        thisRequisiteRow["SUBJPRECODE"] = RequisiteTextBox.Text;

                        // Determine if it's a Pre Requisite or Co Requisite
                        if (PreRequisiteRadioButton.Checked)
                        {
                            thisRequisiteRow["SUBJCATEGORY"] = "PR";
                        }
                        else if (CoRequisiteRadioButton.Checked)
                        {
                            thisRequisiteRow["SUBJCATEGORY"] = "CR";
                        }


                        // Add more codes as necessary

                        requisiteTable.Rows.Add(thisRequisiteRow);
                        requisiteAdapter.Update(thisDataSet, "SUBJECTPREQFILE");
                    }

                    MessageBox.Show("Entries Recorded");
                }
                else
                {
                    MessageBox.Show("Duplicate Entries");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}");
            }
        }

        private void RequisiteTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                OleDbConnection thisConnection = new OleDbConnection(connectionString);
                thisConnection.Open();
                OleDbCommand thisCommand = thisConnection.CreateCommand();

                string sql = "SELECT  * FROM SUBJECTFILE";
                thisCommand.CommandText = sql;

                OleDbDataReader thisDataReader = thisCommand.ExecuteReader();

                bool found = false;
                string subjectCode = "";
                string description = "";
                string units = "";
                string CoPre = "";

                while (thisDataReader.Read())
                {
                    if (thisDataReader["SFSUBJCODE"].ToString().Trim().ToUpper() == RequisiteTextBox.Text.Trim().ToUpper())
                    {
                        found = true;
                        subjectCode = thisDataReader["SFSUBJCODE"].ToString();
                        description = thisDataReader["SFSUBJDESC"].ToString();
                        units = thisDataReader["SFSUBJUNITS"].ToString();


                        // If SUBJCATEGORY is in another database, establish connection and fetch it
                        OleDbConnection categoryConnection = new OleDbConnection(connectionString);
                        categoryConnection.Open();
                        OleDbCommand categoryCommand = categoryConnection.CreateCommand();
                        string categorySql = "SELECT SUBJCATEGORY FROM SUBJECTFILE";
                        categoryCommand.CommandText = categorySql;
                        categoryCommand.Parameters.AddWithValue("@subjectCode", subjectCode);

                        object categoryResult = categoryCommand.ExecuteScalar();
                        if (categoryResult != null)
                        {
                            // Set CoPre based on the category
                            CoPre = categoryResult.ToString() == "Pre Requisite" ? "PR" : "CR";
                        }
                        else
                        {
                            // Handle the case when category is not found
                            CoPre = "Category Not Found"; // Set a default value or handle accordingly
                        }

                        categoryConnection.Close();

                        break;
                    }
                }

                if (!found)
                {
                    MessageBox.Show("Subject Code Not Found");
                }
                else
                {
                    // Add a row to the dataGridView1
                    int index = dataGridView1.Rows.Add();
                    dataGridView1.Rows[index].Cells["SubjectCodeColumn"].Value = subjectCode;
                    dataGridView1.Rows[index].Cells["DescriptionColumn"].Value = description;
                    dataGridView1.Rows[index].Cells["UnitsColumn"].Value = units;
                    // Display the CoPre value in the CoPreColumn
                    dataGridView1.Rows[index].Cells["CoPreColumn"].Value = CoPre;
                }

                thisConnection.Close();
            }
        }

        private void BackButton_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();
            form1.Show();
            this.Hide();
        }

        private void SubjectEntry_Load(object sender, EventArgs e)
        {

        }
    }
}
