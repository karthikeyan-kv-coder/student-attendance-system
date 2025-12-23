using System;
using System.Data.SqlClient;
using System.Configuration;

namespace StudentAttendanceSystem
{
    public partial class Login : System.Web.UI.Page
    {
        /* protected void btnLogin_Click(object sender, EventArgs e)
         {
             SqlConnection con = new SqlConnection(
                 ConfigurationManager.ConnectionStrings["db"].ConnectionString);

             SqlCommand cmd = new SqlCommand(
                 "SELECT * FROM AdminLogin WHERE Username=@u AND Password=@p", con);

             cmd.Parameters.AddWithValue("@u", txtUser.Text.Trim());
             cmd.Parameters.AddWithValue("@p", txtPass.Text.Trim());

             con.Open();
             SqlDataReader dr = cmd.ExecuteReader();

             if (dr.Read())
             {
                 Session["User"] = txtUser.Text;
                 Response.Redirect("Attendance.aspx");
             }
             else
             {
                 lblMsg.Text = "Invalid username and password";
             }


             con.Close();
         }*/

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            lblMsg.Text = "";

            SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["db"].ConnectionString);

            SqlCommand cmd = new SqlCommand(
                "SELECT Password FROM AdminLogin WHERE Username=@u", con);

            cmd.Parameters.AddWithValue("@u", txtUser.Text);

            con.Open();
            SqlDataReader dr = cmd.ExecuteReader();

            if (!dr.Read())
            {
                lblMsg.Text = "❌ Invalid Username";
                con.Close();
                return;
            }

            string dbPassword = dr["Password"].ToString();
            con.Close();

            if (dbPassword != txtPass.Text)
            {
                lblMsg.Text = "❌ Incorrect Password";
                return;
            }

            Session["User"] = txtUser.Text;
            Response.Redirect("Attendance.aspx");
        }

    }
}
