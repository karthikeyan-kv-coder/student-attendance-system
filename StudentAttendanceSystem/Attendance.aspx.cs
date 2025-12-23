using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Xml.Linq;

namespace StudentAttendanceSystem
{
    public partial class Attendance : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["User"] == null)
                Response.Redirect("Login.aspx");
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!Page.IsValid)
                return;


            SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["db"].ConnectionString);

            SqlCommand cmd = new SqlCommand(
                "INSERT INTO Attendance VALUES(@n,@s,GETDATE())", con);

            cmd.Parameters.AddWithValue("@n", txtName.Text);
            cmd.Parameters.AddWithValue("@s", ddlStatus.Text);

            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();

           
            lblMsg.Text = "✅ Attendance saved successfully";
            txtName.Text = "";
            ddlStatus.SelectedIndex = 0;

        }
    }
}
