using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EmployeeApplication
{
    public partial class frmEmployeeDatabase : Form
    {
        public frmEmployeeDatabase()
        {
            InitializeComponent();
        }

        private long employeeID;
        private string firstName;
        private string lastName;
        private string position;
        private BindingSource bindingSourceEmployee = new BindingSource();

        private void button1_Click(object sender, EventArgs e)
        {
            if (completeInfo() == true)
            {
                employeeID = Convert.ToInt64(textBox1.Text);
                firstName = textBox2.Text;
                lastName = textBox3.Text;
                position = textBox4.Text;

                bindingSourceEmployee.Add(new Employee(employeeID, firstName, lastName, position));
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.DataSource = bindingSourceEmployee;

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();

            }
        }


        public bool completeInfo()
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Employee ID is required.");
                textBox1.Focus();
                return false;
            }
            else if (textBox2.Text == "")
            {
                MessageBox.Show("First name is required.");
                textBox1.Focus();
                return false;
            }
            else if (textBox3.Text == "")
            {
                MessageBox.Show("Last name is required.");
                textBox1.Focus();
                return false;
            }
            else if (textBox4.Text == "")
            {
                MessageBox.Show("Position is required.");
                textBox1.Focus();
                return false;
            }
            else
            {
                return true;
            }
        }

    }
}
