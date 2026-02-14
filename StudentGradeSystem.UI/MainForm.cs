using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace StudentGradeSystem.UI
{
    public partial class MainForm : Form
    {
        private Dictionary<string, int> studentGrades = new Dictionary<string, int>();

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Please enter a student name.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!int.TryParse(txtGrade.Text, out int grade) || grade < 0 || grade > 100)
            {
                MessageBox.Show("Please enter a valid grade (0-100).", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (studentGrades.ContainsKey(name))
            {
                studentGrades[name] = grade;
                MessageBox.Show($"Updated grade for {name}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                studentGrades.Add(name, grade);
                MessageBox.Show($"Added student {name}.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            UpdateDisplay();
            ClearInputs();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            if (studentGrades.TryGetValue(name, out int grade))
            {
                MessageBox.Show($"Student: {name}\nGrade: {grade}", "Student Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Student '{name}' not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            if (studentGrades.Count == 0)
            {
                MessageBox.Show("No students available.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            double average = studentGrades.Values.Average();
            int max = studentGrades.Values.Max();
            int min = studentGrades.Values.Min();

            lblStats.Text = $"Average: {average:F2} | High: {max} | Low: {min}";
        }

        private void UpdateDisplay()
        {
            lstStudents.Items.Clear();
            foreach (var student in studentGrades)
            {
                lstStudents.Items.Add($"{student.Key}: {student.Value}");
            }
        }

        private void ClearInputs()
        {
            txtName.Clear();
            txtGrade.Clear();
            txtName.Focus();
        }
    }
}
