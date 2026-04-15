using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GSP_ManageApp
{
    public partial class Settings : System.Web.UI.Page
    {
        private string connectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            connectionString = ConfigurationManager.ConnectionStrings["GSPDatabaseConnection1"].ConnectionString;

            if (!IsPostBack)
            {
                string hideScript = @"
                    document.getElementById('wardenSection').style.display = 'none';
                    document.getElementById('adminSection').style.display = 'none';
                    document.getElementById('studentSection').style.display = 'none';
                    document.getElementById('systemSection').style.display = 'none';
                ";
                ClientScript.RegisterStartupScript(this.GetType(), "hideSections", hideScript, true);

                wardenFormPanel.Style["display"] = "none";
                adminFormPanel.Style["display"] = "none";
                studentFormPanel.Style["display"] = "none";

                LoadWardens();
                LoadAdmins();
                LoadStudents();
                LoadNextWardenID();
                LoadNextAdminID();
                LoadNextStudentID();
            }
        }

        #region Warden Methods

        private void LoadNextWardenID()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(WardenID), 0) + 1 FROM Warden", conn);
                    int nextId = Convert.ToInt32(cmd.ExecuteScalar());
                    txtWardenID.Text = nextId.ToString();
                    conn.Close();
                }
            }
            catch
            {
                txtWardenID.Text = "Auto";
            }
        }

        private void LoadWardens()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT WardenID, Warden_Name, Mobile_Number, Email, Username FROM Warden ORDER BY WardenID";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvWardens.DataSource = dt;
                    gvWardens.DataBind();
                    lblWardenCount.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading wardens: " + ex.Message);
            }
        }

        private void AddWarden()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Warden WHERE Username = @Username OR Email = @Email OR Mobile_Number = @Mobile", conn);
                    checkCmd.Parameters.AddWithValue("@Username", txtWardenUsername.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Email", txtWardenEmail.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Mobile", txtWardenMobile.Text.Trim());
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        ShowMessage("Username, Email, or Mobile already exists!");
                        conn.Close();
                        return;
                    }
                    conn.Close();
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Warden (Warden_Name, Mobile_Number, Email, Username, Password, Role) 
                                   VALUES (@Name, @Mobile, @Email, @Username, @Password, 'Warden')";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", txtWardenName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Mobile", txtWardenMobile.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtWardenEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Username", txtWardenUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", txtWardenPassword.Text.Trim());
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ShowMessage("Warden added successfully!", true);
                ResetWardenForm();
                LoadWardens();
                LoadNextWardenID();
                wardenFormPanel.Style["display"] = "none";
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        private void UpdateWarden()
        {
            int selectedId = 0;
            if (ViewState["SelectedWardenId"] != null)
            {
                selectedId = (int)ViewState["SelectedWardenId"];
            }

            if (selectedId == 0)
            {
                ShowMessage("Please select a warden first using Select button from grid!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Warden WHERE (Username = @Username OR Email = @Email OR Mobile_Number = @Mobile) AND WardenID != @ID", conn);
                    checkCmd.Parameters.AddWithValue("@Username", txtWardenUsername.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Email", txtWardenEmail.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Mobile", txtWardenMobile.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@ID", selectedId);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        ShowMessage("Username, Email, or Mobile already exists for another user!");
                        conn.Close();
                        return;
                    }
                    conn.Close();
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Warden 
                                   SET Warden_Name = @Name, 
                                       Mobile_Number = @Mobile, 
                                       Email = @Email, 
                                       Username = @Username
                                   WHERE WardenID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", selectedId);
                    cmd.Parameters.AddWithValue("@Name", txtWardenName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Mobile", txtWardenMobile.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtWardenEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Username", txtWardenUsername.Text.Trim());
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ShowMessage("Warden updated successfully!", true);
                ResetWardenForm();
                LoadWardens();
                LoadNextWardenID();
                wardenFormPanel.Style["display"] = "none";
                ViewState["SelectedWardenId"] = null;
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        private void DeleteWarden()
        {
            int selectedId = 0;
            if (ViewState["SelectedWardenId"] != null)
            {
                selectedId = (int)ViewState["SelectedWardenId"];
            }

            if (selectedId == 0)
            {
                ShowMessage("Please select a warden first using Select button from grid!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Warden WHERE WardenID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", selectedId);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ShowMessage("Warden deleted successfully!", true);
                ResetWardenForm();
                LoadWardens();
                LoadNextWardenID();
                wardenFormPanel.Style["display"] = "none";
                ViewState["SelectedWardenId"] = null;
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        private void LoadWardenToForm(int wardenId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT WardenID, Warden_Name, Mobile_Number, Email, Username FROM Warden WHERE WardenID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", wardenId);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        ViewState["SelectedWardenId"] = wardenId;
                        txtWardenID.Text = reader["WardenID"].ToString();
                        txtWardenName.Text = reader["Warden_Name"].ToString();
                        txtWardenMobile.Text = reader["Mobile_Number"].ToString();
                        txtWardenEmail.Text = reader["Email"].ToString();
                        txtWardenUsername.Text = reader["Username"].ToString();
                        txtWardenPassword.Text = "";
                        lblWardenFormTitle.Text = "Update Warden";
                        wardenFormPanel.Style["display"] = "block";
                        ShowMessage("Warden data loaded! You can now Update or Delete.", true);
                    }
                    reader.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        private void ResetWardenForm()
        {
            txtWardenID.Text = "";
            txtWardenName.Text = "";
            txtWardenMobile.Text = "";
            txtWardenEmail.Text = "";
            txtWardenUsername.Text = "";
            txtWardenPassword.Text = "";
            lblWardenFormTitle.Text = "Add New Warden";
            LoadNextWardenID();
        }

        #endregion

        #region Admin Methods

        private void LoadNextAdminID()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(AdminID), 0) + 1 FROM Admin", conn);
                    int nextId = Convert.ToInt32(cmd.ExecuteScalar());
                    txtAdminID.Text = nextId.ToString();
                    conn.Close();
                }
            }
            catch
            {
                txtAdminID.Text = "Auto";
            }
        }

        private void LoadAdmins()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT AdminID, Admin_Name, Mobile_Number, Email, Username FROM Admin ORDER BY AdminID";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvAdmins.DataSource = dt;
                    gvAdmins.DataBind();
                    lblAdminCount.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading admins: " + ex.Message);
            }
        }

        private void AddAdmin()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Admin WHERE Username = @Username OR Email = @Email OR Mobile_Number = @Mobile", conn);
                    checkCmd.Parameters.AddWithValue("@Username", txtAdminUsername.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Email", txtAdminEmail.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Mobile", txtAdminMobile.Text.Trim());
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        ShowMessage("Username, Email, or Mobile already exists!");
                        conn.Close();
                        return;
                    }
                    conn.Close();
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Admin (Admin_Name, Mobile_Number, Email, Username, Password, Role) 
                                   VALUES (@Name, @Mobile, @Email, @Username, @Password, 'Admin')";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", txtAdminName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Mobile", txtAdminMobile.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtAdminEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Username", txtAdminUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", txtAdminPassword.Text.Trim());
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ShowMessage("Admin added successfully!", true);
                ResetAdminForm();
                LoadAdmins();
                LoadNextAdminID();
                adminFormPanel.Style["display"] = "none";
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        private void UpdateAdmin()
        {
            int selectedId = 0;
            if (ViewState["SelectedAdminId"] != null)
            {
                selectedId = (int)ViewState["SelectedAdminId"];
            }

            if (selectedId == 0)
            {
                ShowMessage("Please select an admin first using Select button from grid!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM Admin WHERE (Username = @Username OR Email = @Email OR Mobile_Number = @Mobile) AND AdminID != @ID", conn);
                    checkCmd.Parameters.AddWithValue("@Username", txtAdminUsername.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Email", txtAdminEmail.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Mobile", txtAdminMobile.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@ID", selectedId);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        ShowMessage("Username, Email, or Mobile already exists for another user!");
                        conn.Close();
                        return;
                    }
                    conn.Close();
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Admin 
                                   SET Admin_Name = @Name, 
                                       Mobile_Number = @Mobile, 
                                       Email = @Email, 
                                       Username = @Username
                                   WHERE AdminID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", selectedId);
                    cmd.Parameters.AddWithValue("@Name", txtAdminName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Mobile", txtAdminMobile.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtAdminEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Username", txtAdminUsername.Text.Trim());
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ShowMessage("Admin updated successfully!", true);
                ResetAdminForm();
                LoadAdmins();
                LoadNextAdminID();
                adminFormPanel.Style["display"] = "none";
                ViewState["SelectedAdminId"] = null;
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        private void DeleteAdmin()
        {
            int selectedId = 0;
            if (ViewState["SelectedAdminId"] != null)
            {
                selectedId = (int)ViewState["SelectedAdminId"];
            }

            if (selectedId == 0)
            {
                ShowMessage("Please select an admin first using Select button from grid!");
                return;
            }

            string currentUser = Session["UserName"]?.ToString();
            if (currentUser == txtAdminName.Text)
            {
                ShowMessage("You cannot delete your own account!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Admin WHERE AdminID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", selectedId);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ShowMessage("Admin deleted successfully!", true);
                ResetAdminForm();
                LoadAdmins();
                LoadNextAdminID();
                adminFormPanel.Style["display"] = "none";
                ViewState["SelectedAdminId"] = null;
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        private void LoadAdminToForm(int adminId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT AdminID, Admin_Name, Mobile_Number, Email, Username FROM Admin WHERE AdminID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", adminId);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        ViewState["SelectedAdminId"] = adminId;
                        txtAdminID.Text = reader["AdminID"].ToString();
                        txtAdminName.Text = reader["Admin_Name"].ToString();
                        txtAdminMobile.Text = reader["Mobile_Number"].ToString();
                        txtAdminEmail.Text = reader["Email"].ToString();
                        txtAdminUsername.Text = reader["Username"].ToString();
                        txtAdminPassword.Text = "";
                        lblAdminFormTitle.Text = "Update Admin";
                        adminFormPanel.Style["display"] = "block";
                        ShowMessage("Admin data loaded! You can now Update or Delete.", true);
                    }
                    reader.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        private void ResetAdminForm()
        {
            txtAdminID.Text = "";
            txtAdminName.Text = "";
            txtAdminMobile.Text = "";
            txtAdminEmail.Text = "";
            txtAdminUsername.Text = "";
            txtAdminPassword.Text = "";
            lblAdminFormTitle.Text = "Add New Admin";
            LoadNextAdminID();
        }

        #endregion

        #region Student Methods

        private void LoadNextStudentID()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(StudentID), 0) + 1 FROM STUDENT", conn);
                    int nextId = Convert.ToInt32(cmd.ExecuteScalar());
                    txtStudentID.Text = nextId.ToString();
                    conn.Close();
                }
            }
            catch
            {
                txtStudentID.Text = "Auto";
            }
        }

        private void LoadStudents()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "SELECT StudentID, Student_Name, MobileNumber, Email, Username FROM STUDENT WHERE IsActive = 1 ORDER BY StudentID";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    gvStudents.DataSource = dt;
                    gvStudents.DataBind();
                    lblStudentCount.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading students: " + ex.Message);
            }
        }

        private void AddStudent()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // ONLY CHECK ACTIVE STUDENTS (IsActive = 1) - Soft deleted students ignored
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM STUDENT WHERE (Username = @Username OR Email = @Email OR MobileNumber = @Mobile) AND IsActive = 1", conn);
                    checkCmd.Parameters.AddWithValue("@Username", txtStudentUsername.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Email", txtStudentEmail.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Mobile", txtStudentMobile.Text.Trim());
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        ShowMessage("Username, Email, or Mobile already exists for an ACTIVE student!", false);
                        conn.Close();
                        return;
                    }
                    conn.Close();
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO STUDENT (Student_Name, MobileNumber, Email, Username, Password, UserRole, IsActive) 
                                   VALUES (@Name, @Mobile, @Email, @Username, @Password, 'Student', 1)";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Name", txtStudentName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Mobile", txtStudentMobile.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtStudentEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Username", txtStudentUsername.Text.Trim());
                    cmd.Parameters.AddWithValue("@Password", txtStudentPassword.Text.Trim());
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ShowMessage("Student added successfully!", true);
                ResetStudentForm();
                LoadStudents();
                LoadNextStudentID();
                studentFormPanel.Style["display"] = "none";
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        private void UpdateStudent()
        {
            int selectedId = 0;
            if (ViewState["SelectedStudentId"] != null)
            {
                selectedId = (int)ViewState["SelectedStudentId"];
            }

            if (selectedId == 0)
            {
                ShowMessage("Please select a student first using Select button from grid!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Check duplicate excluding current student and only active students
                    SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM STUDENT WHERE (Username = @Username OR Email = @Email OR MobileNumber = @Mobile) AND StudentID != @ID AND IsActive = 1", conn);
                    checkCmd.Parameters.AddWithValue("@Username", txtStudentUsername.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Email", txtStudentEmail.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@Mobile", txtStudentMobile.Text.Trim());
                    checkCmd.Parameters.AddWithValue("@ID", selectedId);
                    int count = (int)checkCmd.ExecuteScalar();

                    if (count > 0)
                    {
                        ShowMessage("Username, Email, or Mobile already exists for another ACTIVE student!", false);
                        conn.Close();
                        return;
                    }
                    conn.Close();
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE STUDENT 
                                   SET Student_Name = @Name, 
                                       MobileNumber = @Mobile, 
                                       Email = @Email, 
                                       Username = @Username
                                   WHERE StudentID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", selectedId);
                    cmd.Parameters.AddWithValue("@Name", txtStudentName.Text.Trim());
                    cmd.Parameters.AddWithValue("@Mobile", txtStudentMobile.Text.Trim());
                    cmd.Parameters.AddWithValue("@Email", txtStudentEmail.Text.Trim());
                    cmd.Parameters.AddWithValue("@Username", txtStudentUsername.Text.Trim());
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ShowMessage("Student updated successfully!", true);
                ResetStudentForm();
                LoadStudents();
                LoadNextStudentID();
                studentFormPanel.Style["display"] = "none";
                ViewState["SelectedStudentId"] = null;
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        private void DeleteStudent()
        {
            int selectedId = 0;
            if (ViewState["SelectedStudentId"] != null)
            {
                selectedId = (int)ViewState["SelectedStudentId"];
            }

            if (selectedId == 0)
            {
                ShowMessage("Please select a student first using Select button from grid!");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Soft delete - set IsActive = 0
                    string query = "UPDATE STUDENT SET IsActive = 0 WHERE StudentID = @ID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", selectedId);
                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ShowMessage("Student deleted successfully!", true);
                ResetStudentForm();
                LoadStudents();
                LoadNextStudentID();
                studentFormPanel.Style["display"] = "none";
                ViewState["SelectedStudentId"] = null;
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        private void LoadStudentToForm(int studentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT StudentID, Student_Name, MobileNumber, Email, Username FROM STUDENT WHERE StudentID = @ID AND IsActive = 1";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", studentId);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        ViewState["SelectedStudentId"] = studentId;
                        txtStudentID.Text = reader["StudentID"].ToString();
                        txtStudentName.Text = reader["Student_Name"].ToString();
                        txtStudentMobile.Text = reader["MobileNumber"].ToString();
                        txtStudentEmail.Text = reader["Email"].ToString();
                        txtStudentUsername.Text = reader["Username"].ToString();
                        txtStudentPassword.Text = "";
                        lblStudentFormTitle.Text = "Update Student";
                        studentFormPanel.Style["display"] = "block";
                        ShowMessage("Student data loaded! You can now Update or Delete.", true);
                    }
                    reader.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message);
            }
        }

        private void ResetStudentForm()
        {
            txtStudentID.Text = "";
            txtStudentName.Text = "";
            txtStudentMobile.Text = "";
            txtStudentEmail.Text = "";
            txtStudentUsername.Text = "";
            txtStudentPassword.Text = "";
            lblStudentFormTitle.Text = "Add New Student";
            LoadNextStudentID();
        }

        #endregion

        #region Helper Methods

        private void ShowMessage(string message, bool isSuccess = false)
        {
            string script = $"showMessage('{message.Replace("'", "\\'")}', {isSuccess.ToString().ToLower()});";
            ScriptManager.RegisterStartupScript(this, GetType(), "msg", script, true);
        }

        private void RestoreSection()
        {
            string script = "restoreCurrentSection();";
            ScriptManager.RegisterStartupScript(this, GetType(), "restore", script, true);
        }

        #endregion

        #region Warden Event Handlers

        protected void btnShowWardenForm_Click(object sender, EventArgs e)
        {
            ResetWardenForm();
            wardenFormPanel.Style["display"] = "block";
            string script = "document.getElementById('wardenSection').style.display = 'block'; currentActiveSection = 'warden';";
            ClientScript.RegisterStartupScript(GetType(), "showWarden", script, true);
        }

        protected void btnSaveWarden_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtWardenName.Text)) { ShowMessage("Please enter name!"); return; }
            if (string.IsNullOrWhiteSpace(txtWardenMobile.Text) || txtWardenMobile.Text.Length != 10) { ShowMessage("Please enter valid 10-digit mobile!"); return; }
            if (string.IsNullOrWhiteSpace(txtWardenEmail.Text) || !txtWardenEmail.Text.Contains("@")) { ShowMessage("Please enter valid email!"); return; }
            if (string.IsNullOrWhiteSpace(txtWardenUsername.Text)) { ShowMessage("Please enter username!"); return; }
            if (string.IsNullOrWhiteSpace(txtWardenPassword.Text)) { ShowMessage("Please enter password!"); return; }
            AddWarden();
            RestoreSection();
        }

        protected void btnUpdateWarden_Click(object sender, EventArgs e)
        {
            UpdateWarden();
            RestoreSection();
        }

        protected void btnDeleteWarden_Click(object sender, EventArgs e)
        {
            DeleteWarden();
            RestoreSection();
        }

        protected void btnCancelWarden_Click(object sender, EventArgs e)
        {
            ResetWardenForm();
            wardenFormPanel.Style["display"] = "none";
            ViewState["SelectedWardenId"] = null;
            RestoreSection();
        }

        protected void gvWardens_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int wardenId = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "SelectWarden")
            {
                LoadWardenToForm(wardenId);
                RestoreSection();
            }
            else if (e.CommandName == "ViewWarden")
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("SELECT * FROM Warden WHERE WardenID = @ID", conn);
                        cmd.Parameters.AddWithValue("@ID", wardenId);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            string details = @"<div class='detail-row'>
                                                    <div class='detail-label'>📌 Warden ID:</div>
                                                    <div class='detail-value'>" + reader["WardenID"] + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>👤 Full Name:</div>
                                                    <div class='detail-value'>" + reader["Warden_Name"].ToString().Replace("'", "\\'") + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>📱 Mobile Number:</div>
                                                    <div class='detail-value'>" + reader["Mobile_Number"] + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>📧 Email:</div>
                                                    <div class='detail-value'>" + reader["Email"].ToString().Replace("'", "\\'") + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>🔑 Username:</div>
                                                    <div class='detail-value'>" + reader["Username"].ToString().Replace("'", "\\'") + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>👔 Role:</div>
                                                    <div class='detail-value'>" + reader["Role"] + @"</div>
                                                </div>";

                            string script = @"
                                currentActiveSection = 'warden';
                                showViewModal(`" + details.Replace("`", "\\`") + @"`);
                            ";
                            ClientScript.RegisterStartupScript(this.GetType(), "view", script, true);
                        }
                        reader.Close();
                        conn.Close();
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Error: " + ex.Message);
                }
            }
        }

        #endregion

        #region Admin Event Handlers

        protected void btnShowAdminForm_Click(object sender, EventArgs e)
        {
            ResetAdminForm();
            adminFormPanel.Style["display"] = "block";
            string script = "document.getElementById('adminSection').style.display = 'block'; currentActiveSection = 'admin';";
            ClientScript.RegisterStartupScript(GetType(), "showAdmin", script, true);
        }

        protected void btnSaveAdmin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAdminName.Text)) { ShowMessage("Please enter name!"); return; }
            if (string.IsNullOrWhiteSpace(txtAdminMobile.Text) || txtAdminMobile.Text.Length != 10) { ShowMessage("Please enter valid 10-digit mobile!"); return; }
            if (string.IsNullOrWhiteSpace(txtAdminEmail.Text) || !txtAdminEmail.Text.Contains("@")) { ShowMessage("Please enter valid email!"); return; }
            if (string.IsNullOrWhiteSpace(txtAdminUsername.Text)) { ShowMessage("Please enter username!"); return; }
            if (string.IsNullOrWhiteSpace(txtAdminPassword.Text)) { ShowMessage("Please enter password!"); return; }
            AddAdmin();
            RestoreSection();
        }

        protected void btnUpdateAdmin_Click(object sender, EventArgs e)
        {
            UpdateAdmin();
            RestoreSection();
        }

        protected void btnDeleteAdmin_Click(object sender, EventArgs e)
        {
            DeleteAdmin();
            RestoreSection();
        }

        protected void btnCancelAdmin_Click(object sender, EventArgs e)
        {
            ResetAdminForm();
            adminFormPanel.Style["display"] = "none";
            ViewState["SelectedAdminId"] = null;
            RestoreSection();
        }

        protected void gvAdmins_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int adminId = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "SelectAdmin")
            {
                LoadAdminToForm(adminId);
                RestoreSection();
            }
            else if (e.CommandName == "ViewAdmin")
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("SELECT * FROM Admin WHERE AdminID = @ID", conn);
                        cmd.Parameters.AddWithValue("@ID", adminId);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            string details = @"<div class='detail-row'>
                                                    <div class='detail-label'>📌 Admin ID:</div>
                                                    <div class='detail-value'>" + reader["AdminID"] + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>👤 Full Name:</div>
                                                    <div class='detail-value'>" + reader["Admin_Name"].ToString().Replace("'", "\\'") + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>📱 Mobile Number:</div>
                                                    <div class='detail-value'>" + reader["Mobile_Number"] + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>📧 Email:</div>
                                                    <div class='detail-value'>" + reader["Email"].ToString().Replace("'", "\\'") + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>🔑 Username:</div>
                                                    <div class='detail-value'>" + reader["Username"].ToString().Replace("'", "\\'") + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>👔 Role:</div>
                                                    <div class='detail-value'>" + reader["Role"] + @"</div>
                                                </div>";

                            string script = @"
                                currentActiveSection = 'admin';
                                showViewModal(`" + details.Replace("`", "\\`") + @"`);
                            ";
                            ClientScript.RegisterStartupScript(this.GetType(), "view", script, true);
                        }
                        reader.Close();
                        conn.Close();
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Error: " + ex.Message);
                }
            }
        }

        #endregion

        #region Student Event Handlers

        protected void btnShowStudentForm_Click(object sender, EventArgs e)
        {
            ResetStudentForm();
            studentFormPanel.Style["display"] = "block";
            string script = "document.getElementById('studentSection').style.display = 'block'; currentActiveSection = 'student';";
            ClientScript.RegisterStartupScript(GetType(), "showStudent", script, true);
        }

        protected void btnSaveStudent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentName.Text)) { ShowMessage("Please enter name!"); return; }
            if (string.IsNullOrWhiteSpace(txtStudentMobile.Text) || txtStudentMobile.Text.Length != 10) { ShowMessage("Please enter valid 10-digit mobile!"); return; }
            if (string.IsNullOrWhiteSpace(txtStudentEmail.Text) || !txtStudentEmail.Text.Contains("@")) { ShowMessage("Please enter valid email!"); return; }
            if (string.IsNullOrWhiteSpace(txtStudentUsername.Text)) { ShowMessage("Please enter username!"); return; }
            if (string.IsNullOrWhiteSpace(txtStudentPassword.Text)) { ShowMessage("Please enter password!"); return; }
            AddStudent();
            RestoreSection();
        }

        protected void btnUpdateStudent_Click(object sender, EventArgs e)
        {
            UpdateStudent();
            RestoreSection();
        }

        protected void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            DeleteStudent();
            RestoreSection();
        }

        protected void btnCancelStudent_Click(object sender, EventArgs e)
        {
            ResetStudentForm();
            studentFormPanel.Style["display"] = "none";
            ViewState["SelectedStudentId"] = null;
            RestoreSection();
        }

        protected void gvStudents_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int studentId = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "SelectStudent")
            {
                LoadStudentToForm(studentId);
                RestoreSection();
            }
            else if (e.CommandName == "ViewStudent")
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand("SELECT * FROM STUDENT WHERE StudentID = @ID", conn);
                        cmd.Parameters.AddWithValue("@ID", studentId);
                        SqlDataReader reader = cmd.ExecuteReader();
                        if (reader.Read())
                        {
                            string details = @"<div class='detail-row'>
                                                    <div class='detail-label'>📌 Student ID:</div>
                                                    <div class='detail-value'>" + reader["StudentID"] + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>👤 Full Name:</div>
                                                    <div class='detail-value'>" + reader["Student_Name"].ToString().Replace("'", "\\'") + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>📱 Mobile Number:</div>
                                                    <div class='detail-value'>" + reader["MobileNumber"] + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>📧 Email:</div>
                                                    <div class='detail-value'>" + reader["Email"].ToString().Replace("'", "\\'") + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>🔑 Username:</div>
                                                    <div class='detail-value'>" + reader["Username"].ToString().Replace("'", "\\'") + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>👔 Role:</div>
                                                    <div class='detail-value'>" + reader["UserRole"] + @"</div>
                                                </div>
                                                <div class='detail-row'>
                                                    <div class='detail-label'>📅 Created At:</div>
                                                    <div class='detail-value'>" + (reader["CreatedAt"] == DBNull.Value ? "N/A" : Convert.ToDateTime(reader["CreatedAt"]).ToString("dd/MM/yyyy")) + @"</div>
                                                </div>";

                            string script = @"
                                currentActiveSection = 'student';
                                showViewModal(`" + details.Replace("`", "\\`") + @"`);
                            ";
                            ClientScript.RegisterStartupScript(this.GetType(), "view", script, true);
                        }
                        reader.Close();
                        conn.Close();
                    }
                }
                catch (Exception ex)
                {
                    ShowMessage("Error: " + ex.Message);
                }
            }
        }

        #endregion
    }
}