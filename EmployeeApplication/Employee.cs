using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApplication
{
    internal class Employee
    {
        private long employee_id;
        private string first_name;
        private string last_name;
        private string employee_position;

        public Employee()
        {
            this.employee_id = 0;
            this.first_name = "No first name";
            this.last_name = "No last name";
            this.employee_position = "No position";
        }

        public Employee(long employee_id, string first_name, string last_name, string employee_position)
        {
            this.employee_id = employee_id;
            this.first_name = first_name;
            this.last_name = last_name;
            this.employee_position = employee_position;
        }

        public long ID
        {
            get { return this.employee_id; }
            set { this.employee_id = value; }
        }
        public string FirstName
        {
            get { return this.first_name; }
            set { this.first_name = value; }
        }
        public string LastName
        {
            get { return this.last_name; }
            set { this.last_name = value; }
        }
        public string Position
        {
            get { return this.employee_position; }
            set { this.employee_position = value; }
        }

    }
}
