using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Text.RegularExpressions;
using System.Web.UI;

namespace GSP_ManageApp
{
    public partial class Login : System.Web.UI.Page
    {
        private string connectionString;

        public string CurrentRole
        {
            get { return ViewState["CurrentRole"]?.ToString() ?? "WARDEN"; }
            set { ViewState["CurrentRole"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            connectionString = ConfigurationManager.ConnectionStrings["GSPDatabaseConnection1"].ConnectionString;

            if (!IsPostBack)
            {
                CurrentRole = "WARDEN";

                btnWarden.CssClass = "role-btn role-btn-warden";
                btnAdmin.CssClass = "role-btn role-btn-admin";
                btnStudent.CssClass = "role-btn role-btn-student";

                loginPanel.Attributes["class"] = "panel active";
                forgetPanel.Attributes["class"] = "panel";
                registerPanel.Attributes["class"] = "panel";

                registerLink.Style["display"] = "none";

                SetPlaceholders();
            }
        }

        private void SetPlaceholders()
        {
            txtUsername.Attributes["placeholder"] = "Enter your Username";
            txtPassword.Attributes["placeholder"] = "Enter your Password";
            txtFPEmail.Attributes["placeholder"] = "Enter email or mobile";
            txtFPNewPass.Attributes["placeholder"] = "Enter new password";
            txtFPConfirmPass.Attributes["placeholder"] = "Confirm new password";
            txtRegName.Attributes["placeholder"] = "Enter your full name";
            txtRegMobile.Attributes["placeholder"] = "Enter 10-digit mobile";
            txtRegEmail.Attributes["placeholder"] = "Enter email address";
            txtRegUsername.Attributes["placeholder"] = "Choose username";
            txtRegPassword.Attributes["placeholder"] = "Choose password (min 6 chars)";
        }

        // ==================== ROLE SELECTION ====================
        protected void btnWarden_Click(object sender, EventArgs e)
        {
            CurrentRole = "WARDEN";
            btnWarden.CssClass = "role-btn role-btn-warden";
            btnAdmin.CssClass = "role-btn role-btn-admin";
            btnStudent.CssClass = "role-btn role-btn-student";

            registerLink.Style["display"] = "none";

            loginPanel.Attributes["class"] = "panel active";
            forgetPanel.Attributes["class"] = "panel";
            registerPanel.Attributes["class"] = "panel";

            ClearLoginFields();
        }

        protected void btnAdmin_Click(object sender, EventArgs e)
        {
            CurrentRole = "ADMIN";
            btnAdmin.CssClass = "role-btn role-btn-warden";
            btnWarden.CssClass = "role-btn role-btn-admin";
            btnStudent.CssClass = "role-btn role-btn-student";

            registerLink.Style["display"] = "none";

            loginPanel.Attributes["class"] = "panel active";
            forgetPanel.Attributes["class"] = "panel";
            registerPanel.Attributes["class"] = "panel";

            ClearLoginFields();
        }

        protected void btnStudent_Click(object sender, EventArgs e)
        {
            CurrentRole = "STUDENT";
            btnStudent.CssClass = "role-btn role-btn-warden";
            btnWarden.CssClass = "role-btn role-btn-admin";
            btnAdmin.CssClass = "role-btn role-btn-admin";

            registerLink.Style["display"] = "block";

            loginPanel.Attributes["class"] = "panel active";
            forgetPanel.Attributes["class"] = "panel";
            registerPanel.Attributes["class"] = "panel";

            ClearLoginFields();
        }

        // ==================== REGISTRATION WITH VALIDATION ====================
        protected void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation for empty fields
                if (string.IsNullOrWhiteSpace(txtRegName.Text))
                {
                    ShowMessage("Please enter full name!", false);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtRegMobile.Text) || txtRegMobile.Text.Length != 10)
                {
                    ShowMessage("Please enter valid 10-digit mobile number!", false);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtRegEmail.Text) || !IsValidEmail(txtRegEmail.Text))
                {
                    ShowMessage("Please enter valid email address!", false);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtRegUsername.Text))
                {
                    ShowMessage("Please enter username!", false);
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtRegPassword.Text) || txtRegPassword.Text.Length < 6)
                {
                    ShowMessage("Password must be at least 6 characters!", false);
                    return;
                }

                // ========== VALIDATION: Check if student exists in TotalStudents table ==========
                string studentName = txtRegName.Text.Trim();
                bool isStudentExists = false;
                string studentStatus = "";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if student name exists in TotalStudents table
                    string checkQuery = @"SELECT Status FROM TotalStudents WHERE Student_Name = @StudentName AND IsActive = 1";
                    SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                    checkCmd.Parameters.AddWithValue("@StudentName", studentName);

                    using (SqlDataReader reader = checkCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            isStudentExists = true;
                            studentStatus = reader["Status"].ToString();
                        }
                    }

                    // If student not found in TotalStudents
                    if (!isStudentExists)
                    {
                        ShowMessage("❌ Your name is not registered in this hostel. Please contact the administrator.", false);
                        conn.Close();
                        return;
                    }

                    // If student exists but status is not Active
                    if (studentStatus != "Active")
                    {
                        ShowMessage("❌ Your registration is not approved yet. Status: " + studentStatus + ". Please contact administrator.", false);
                        conn.Close();
                        return;
                    }

                    // ========== If validation passes, proceed with registration ==========
                    // Check if student already registered in STUDENT table
                    string checkExistingQuery = @"SELECT COUNT(*) FROM STUDENT WHERE Username = @Username OR Email = @Email OR MobileNumber = @Mobile";
                    SqlCommand checkExistingCmd = new SqlCommand(checkExistingQuery, conn);
                    checkExistingCmd.Parameters.AddWithValue("@Username", txtRegUsername.Text.Trim());
                    checkExistingCmd.Parameters.AddWithValue("@Email", txtRegEmail.Text.Trim());
                    checkExistingCmd.Parameters.AddWithValue("@Mobile", txtRegMobile.Text.Trim());

                    int existingCount = (int)checkExistingCmd.ExecuteScalar();

                    if (existingCount > 0)
                    {
                        ShowMessage("Username, Email or Mobile number already registered! Please login.", false);
                        conn.Close();
                        return;
                    }

                    // Insert into STUDENT table
                    string insertQuery = @"INSERT INTO STUDENT (Student_Name, MobileNumber, Email, Username, Password, UserRole, IsActive, CreatedAt) 
                                            VALUES (@Name, @Mobile, @Email, @Username, @Password, 'Student', 1, GETDATE())";

                    SqlCommand insertCmd = new SqlCommand(insertQuery, conn);
                    insertCmd.Parameters.AddWithValue("@Name", studentName);
                    insertCmd.Parameters.AddWithValue("@Mobile", txtRegMobile.Text.Trim());
                    insertCmd.Parameters.AddWithValue("@Email", txtRegEmail.Text.Trim());
                    insertCmd.Parameters.AddWithValue("@Username", txtRegUsername.Text.Trim());
                    insertCmd.Parameters.AddWithValue("@Password", txtRegPassword.Text.Trim());
                    insertCmd.ExecuteNonQuery();

                    conn.Close();
                }

                ShowMessage("✅ Registration successful! You can now login with your username and password.", true);
                ClearRegisterFields();

                // Go back to login panel
                loginPanel.Attributes["class"] = "panel active";
                forgetPanel.Attributes["class"] = "panel";
                registerPanel.Attributes["class"] = "panel";
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                    ShowMessage("Username, Email or Mobile already exists!", false);
                else
                    ShowMessage("Database error: " + ex.Message, false);
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        protected void btnCancelRegister_Click(object sender, EventArgs e)
        {
            ClearRegisterFields();
            loginPanel.Attributes["class"] = "panel active";
            forgetPanel.Attributes["class"] = "panel";
            registerPanel.Attributes["class"] = "panel";
        }

        // ==================== LOGIN ====================
        protected void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(connectionString))
                {
                    ShowMessage("Database connection string is not configured!", false);
                    return;
                }

                string username = txtUsername.Text.Trim();
                string password = txtPassword.Text.Trim();

                if (string.IsNullOrWhiteSpace(username))
                {
                    ShowMessage("Please enter username!", false);
                    txtUsername.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(password))
                {
                    ShowMessage("Please enter password!", false);
                    txtPassword.Focus();
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    if (CurrentRole == "ADMIN")
                    {
                        string adminQuery = @"SELECT * FROM Admin 
                                        WHERE Username = @Username 
                                        AND Password = @Password";

                        using (SqlCommand cmd = new SqlCommand(adminQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Username", username);
                            cmd.Parameters.AddWithValue("@Password", password);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string userName = reader["Admin_Name"].ToString();
                                    string userEmail = reader["Email"].ToString();
                                    string userMobile = reader["Mobile_Number"].ToString();
                                    string userRole = reader["Role"].ToString();

                                    Session["UserName"] = userName;
                                    Session["UserRole"] = userRole;
                                    Session["UserEmail"] = userEmail;
                                    Session["UserMobile"] = userMobile;
                                    Session["LoginUsername"] = username;

                                    ShowMessage($"Welcome {userName}! Login Successful as {userRole}!", true);
                                    ClearLoginFields();
                                    Response.Redirect("StudentDashboard.aspx");
                                    return;
                                }
                                else
                                {
                                    ShowMessage("Invalid username or password for Admin!", false);
                                }
                            }
                        }
                    }
                    else if (CurrentRole == "WARDEN")
                    {
                        string wardenQuery = @"SELECT * FROM Warden 
                                          WHERE Username = @Username 
                                          AND Password = @Password";

                        using (SqlCommand cmd = new SqlCommand(wardenQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Username", username);
                            cmd.Parameters.AddWithValue("@Password", password);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string userName = reader["Warden_Name"].ToString();
                                    string userEmail = reader["Email"].ToString();
                                    string userMobile = reader["Mobile_Number"].ToString();
                                    string userRole = reader["Role"].ToString();

                                    Session["UserName"] = userName;
                                    Session["UserRole"] = userRole;
                                    Session["UserEmail"] = userEmail;
                                    Session["UserMobile"] = userMobile;
                                    Session["LoginUsername"] = username;

                                    ShowMessage($"Welcome {userName}! Login Successful as {userRole}!", true);
                                    ClearLoginFields();
                                    Response.Redirect("StudentDashboard.aspx");
                                    return;
                                }
                                else
                                {
                                    ShowMessage("Invalid username or password for Warden!", false);
                                }
                            }
                        }
                    }
                    else if (CurrentRole == "STUDENT")
                    {
                        string studentQuery = @"SELECT * FROM STUDENT 
                                          WHERE Username = @Username 
                                          AND Password = @Password AND IsActive = 1";

                        using (SqlCommand cmd = new SqlCommand(studentQuery, conn))
                        {
                            cmd.Parameters.AddWithValue("@Username", username);
                            cmd.Parameters.AddWithValue("@Password", password);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    string studentName = reader["Student_Name"].ToString();
                                    string studentEmail = reader["Email"].ToString();
                                    string studentMobile = reader["MobileNumber"].ToString();
                                    string userRole = reader["UserRole"]?.ToString() ?? "Student";

                                    Session["UserName"] = studentName;
                                    Session["UserRole"] = userRole;
                                    Session["UserEmail"] = studentEmail;
                                    Session["UserMobile"] = studentMobile;
                                    Session["LoginUsername"] = username;
                                    Session["StudentID"] = reader["StudentID"].ToString();

                                    ShowMessage($"Welcome {studentName}! Login Successful as Student!", true);
                                    ClearLoginFields();
                                    Response.Redirect("StudentDashboard.aspx");
                                    return;
                                }
                                else
                                {
                                    ShowMessage("Invalid username or password for Student!", false);
                                }
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                ShowMessage("Database Error: " + ex.Message, false);
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        // ==================== FORGET PASSWORD ====================
        protected void btnReset_Click(object sender, EventArgs e)
        {
            try
            {
                string emailOrMobile = txtFPEmail.Text.Trim();
                string newPassword = txtFPNewPass.Text.Trim();
                string confirmPassword = txtFPConfirmPass.Text.Trim();

                if (string.IsNullOrEmpty(emailOrMobile))
                {
                    ShowMessage("Please enter email or mobile number!", false);
                    txtFPEmail.Focus();
                    return;
                }

                if (!IsValidEmail(emailOrMobile) && !IsValidMobile(emailOrMobile))
                {
                    ShowMessage("Please enter a valid email or 10-digit mobile number!", false);
                    txtFPEmail.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(newPassword))
                {
                    ShowMessage("Please enter new password!", false);
                    txtFPNewPass.Focus();
                    return;
                }

                if (newPassword.Length < 6)
                {
                    ShowMessage("Password must be at least 6 characters long!", false);
                    txtFPNewPass.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(confirmPassword))
                {
                    ShowMessage("Please confirm password!", false);
                    txtFPConfirmPass.Focus();
                    return;
                }

                if (newPassword != confirmPassword)
                {
                    ShowMessage("New password and confirm password do not match!", false);
                    txtFPConfirmPass.Focus();
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string tableName = "";
                    string checkQuery = @"
                        SELECT 
                            CASE 
                                WHEN EXISTS (SELECT 1 FROM Warden WHERE Email = @EmailOrMobile OR Mobile_Number = @EmailOrMobile) THEN 'Warden'
                                WHEN EXISTS (SELECT 1 FROM Admin WHERE Email = @EmailOrMobile OR Mobile_Number = @EmailOrMobile) THEN 'Admin'
                                WHEN EXISTS (SELECT 1 FROM STUDENT WHERE Email = @EmailOrMobile OR MobileNumber = @EmailOrMobile) THEN 'Student'
                                ELSE NULL 
                            END AS TableName";

                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@EmailOrMobile", emailOrMobile);
                        object result = checkCmd.ExecuteScalar();

                        if (result == null || result == DBNull.Value)
                        {
                            ShowMessage("Email or Mobile number not found in database!", false);
                            return;
                        }

                        tableName = result.ToString();
                    }

                    string updateQuery = "";
                    if (tableName == "Warden")
                    {
                        updateQuery = "UPDATE Warden SET Password = @Password WHERE Email = @EmailOrMobile OR Mobile_Number = @EmailOrMobile";
                    }
                    else if (tableName == "Admin")
                    {
                        updateQuery = "UPDATE Admin SET Password = @Password WHERE Email = @EmailOrMobile OR Mobile_Number = @EmailOrMobile";
                    }
                    else if (tableName == "Student")
                    {
                        updateQuery = "UPDATE STUDENT SET Password = @Password WHERE Email = @EmailOrMobile OR MobileNumber = @EmailOrMobile";
                    }

                    using (SqlCommand updateCmd = new SqlCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@Password", newPassword);
                        updateCmd.Parameters.AddWithValue("@EmailOrMobile", emailOrMobile);

                        int rowsAffected = updateCmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            ShowMessage("Password reset successfully! You can now login with new password.", true);

                            loginPanel.Attributes["class"] = "panel active";
                            forgetPanel.Attributes["class"] = "panel";
                            registerPanel.Attributes["class"] = "panel";
                            ClearLoginFields();
                            ClearForgetFields();
                        }
                        else
                        {
                            ShowMessage("Password reset failed! Please try again.", false);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                ShowMessage("Database Error: " + ex.Message, false);
            }
            catch (Exception ex)
            {
                ShowMessage("Error: " + ex.Message, false);
            }
        }

        // ==================== OTHER METHODS ====================
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(email, pattern);
        }

        private bool IsValidMobile(string mobile)
        {
            string pattern = @"^\d{10}$";
            return Regex.IsMatch(mobile, pattern);
        }

        private void ClearLoginFields()
        {
            txtUsername.Text = "";
            txtPassword.Text = "";
        }

        private void ClearForgetFields()
        {
            txtFPEmail.Text = "";
            txtFPNewPass.Text = "";
            txtFPConfirmPass.Text = "";
        }

        private void ClearRegisterFields()
        {
            txtRegName.Text = "";
            txtRegMobile.Text = "";
            txtRegEmail.Text = "";
            txtRegUsername.Text = "";
            txtRegPassword.Text = "";
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            string script = $"showMessage('{message.Replace("'", "\\'")}', {isSuccess.ToString().ToLower()});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", script, true);
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearLoginFields();
        }

        protected void btnClearForget_Click(object sender, EventArgs e)
        {
            ClearForgetFields();
        }
    }
}