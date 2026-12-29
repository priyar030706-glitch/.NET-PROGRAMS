using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

public partial class _Default : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {

    }
    protected void Button1_Click(object sender, EventArgs e)
    {
        string EmployeeId = TextBox1.Text;
        string Employeename = TextBox2.Text;
        string Designation = TextBox3.Text;
        string salary = TextBox4.Text;
        string Gender = "";
        if (RadioButton1.Checked)
        {
            Gender = "male";
        }
        else if (RadioButton2.Checked)
        {
            Gender = "female";
        }
        Label6.Text = "Employee ID: " + EmployeeId +
            "<br/>Employeename: " + Employeename +
            "<br/>Designation: " + Designation +
            "<br/>salary: " + salary +
            "<br/>Gender: " + Gender;
    }
}
