using System;
using System.Configuration;
using System.Data.SqlTypes;
using System.Runtime;
using System.Web.UI;

namespace GSP_ManageApp
{
    public partial class SiteMaster : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["UserName"] == null || Session["UserRole"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                string userName = Session["UserName"].ToString();
                string userRole = Session["UserRole"].ToString();

                // Set welcome message
                lblWelcome.Text = $"{userRole} - {userName}";

                // Set current time
                lblDateTime.Text = DateTime.Now.ToString("dddd, dd MMMM yyyy | hh:mm:ss tt");

                // Set role image
                SetRoleImage(userRole);

                // Settings button only for Admin
                if (userRole != "Admin")
                {
                    liSettings.Visible = false;
                }
            }
        }

        private void SetRoleImage(string userRole)
        {
            try
            {
                if (userRole == "Admin")
                {
                    imgRole.ImageUrl = "~/Images/newadmin.png";
                }
                else if (userRole == "Warden")
                {
                    imgRole.ImageUrl = "~/Images/wardennew.png";
                }
                else
                {
                    imgRole.ImageUrl = "~/Images/graduating-student.png";
                }
            }
            catch
            {
                imgRole.ImageUrl = "~/Images/add-user.png";
            }
        }

        protected void btnLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("Login.aspx");
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            Response.Redirect(Request.RawUrl);
        }
    }
}