using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GSP_ManageApp
{
    public partial class StudentManagement : System.Web.UI.Page
    {
        private string connectionString;
        private int deleteStudentId = 0;

        // ViewState properties to persist selected student across postbacks
        public int SelectedStudentId
        {
            get { return ViewState["SelectedStudentId"] != null ? (int)ViewState["SelectedStudentId"] : 0; }
            set { ViewState["SelectedStudentId"] = value; }
        }

        // ViewState property for delete student ID
        public int DeleteStudentId
        {
            get { return ViewState["DeleteStudentId"] != null ? (int)ViewState["DeleteStudentId"] : 0; }
            set { ViewState["DeleteStudentId"] = value; }
        }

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
                LoadAllStudents();
                UpdateStats();
                LoadNextStudentID();
                studentFormPanel.Style["display"] = "none";

                // Reset selected values
                SelectedStudentId = 0;
                DeleteStudentId = 0;
            }
        }

        private void LoadNextStudentID()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(StudentID), 0) + 1 FROM [dbo].[TotalStudents]", conn);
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

        private void LoadAllStudents()
        {
            try
            {
                string query = @"SELECT StudentID, Student_Name, 
                                ISNULL([Father's_Name], '') AS Fathers_Name, 
                                ISNULL([Mother's_Name], '') AS Mothers_Name, 
                                Mobile_Number, Email, Course, Batch, 
                                ISNULL(Address, '') AS Address, Status 
                                FROM [dbo].[TotalStudents] 
                                ORDER BY StudentID DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grdStudents.DataSource = dt;
                    grdStudents.DataBind();
                    lblRecordCount.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading students: " + ex.Message, false);
                lblRecordCount.Text = "0";
            }
        }

        private void SearchStudents(string searchTerm)
        {
            try
            {
                string query = @"SELECT StudentID, Student_Name, 
                                ISNULL([Father's_Name], '') AS Fathers_Name, 
                                ISNULL([Mother's_Name], '') AS Mothers_Name, 
                                Mobile_Number, Email, Course, Batch, 
                                ISNULL(Address, '') AS Address, Status 
                                FROM [dbo].[TotalStudents] 
                                WHERE Student_Name LIKE @search 
                                   OR [Father's_Name] LIKE @search 
                                   OR [Mother's_Name] LIKE @search 
                                   OR Mobile_Number LIKE @search 
                                   OR Email LIKE @search 
                                   OR Course LIKE @search 
                                   OR Batch LIKE @search 
                                   OR Address LIKE @search 
                                   OR Status LIKE @search
                                ORDER BY StudentID DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grdStudents.DataSource = dt;
                    grdStudents.DataBind();
                    lblRecordCount.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error searching: " + ex.Message, false);
            }
        }

        private void UpdateStats()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmdTotal = new SqlCommand("SELECT COUNT(*) FROM [dbo].[TotalStudents]", conn);
                    lblTotalStudents.Text = cmdTotal.ExecuteScalar().ToString();

                    SqlCommand cmdActive = new SqlCommand("SELECT COUNT(*) FROM [dbo].[TotalStudents] WHERE Status = 'Active'", conn);
                    lblActiveStudents.Text = cmdActive.ExecuteScalar().ToString();

                    SqlCommand cmdInactive = new SqlCommand("SELECT COUNT(*) FROM [dbo].[TotalStudents] WHERE Status = 'Inactive'", conn);
                    lblInactiveStudents.Text = cmdInactive.ExecuteScalar().ToString();

                    SqlCommand cmdLeft = new SqlCommand("SELECT COUNT(*) FROM [dbo].[TotalStudents] WHERE Status = 'Left'", conn);
                    lblLeftStudents.Text = cmdLeft.ExecuteScalar().ToString();
                    conn.Close();
                }
            }
            catch (Exception ex) { }
        }

        private void AddStudent()
        {
            try
            {
                // Check for duplicate mobile
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand checkMobile = new SqlCommand("SELECT COUNT(*) FROM [dbo].[TotalStudents] WHERE Mobile_Number = @Mobile", conn);
                    checkMobile.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim());
                    int mobileCount = (int)checkMobile.ExecuteScalar();

                    if (mobileCount > 0)
                    {
                        ShowMessage("✗ Mobile number already exists!", false);
                        conn.Close();
                        return;
                    }

                    SqlCommand checkEmail = new SqlCommand("SELECT COUNT(*) FROM [dbo].[TotalStudents] WHERE Email = @Email", conn);
                    checkEmail.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    int emailCount = (int)checkEmail.ExecuteScalar();

                    if (emailCount > 0)
                    {
                        ShowMessage("✗ Email already exists!", false);
                        conn.Close();
                        return;
                    }
                    conn.Close();
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO [dbo].[TotalStudents] 
                                    (Student_Name, [Father's_Name], [Mother's_Name], Mobile_Number, Email, Course, Batch, Address, Status) 
                                    VALUES (@Student_Name, @Fathers_Name, @Mothers_Name, @Mobile_Number, @Email, @Course, @Batch, @Address, @Status)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Student_Name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Fathers_Name", string.IsNullOrEmpty(txtFatherName.Text) ? DBNull.Value : (object)txtFatherName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Mothers_Name", string.IsNullOrEmpty(txtMotherName.Text) ? DBNull.Value : (object)txtMotherName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Mobile_Number", txtMobile.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@Course", txtCourse.Text.Trim());
                        cmd.Parameters.AddWithValue("@Batch", txtBatch.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(txtAddress.Text) ? DBNull.Value : (object)txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);

                        cmd.ExecuteNonQuery();
                        ShowMessage("✓ Student added successfully!", true);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error: " + ex.Message, false);
            }
        }

        private void UpdateStudent()
        {
            if (SelectedStudentId == 0)
            {
                ShowMessage("Please select a student first (use Select button from grid).", false);
                return;
            }

            try
            {
                // Check for duplicate mobile (excluding current student)
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand checkMobile = new SqlCommand("SELECT COUNT(*) FROM [dbo].[TotalStudents] WHERE Mobile_Number = @Mobile AND StudentID != @StudentID", conn);
                    checkMobile.Parameters.AddWithValue("@Mobile", txtMobile.Text.Trim());
                    checkMobile.Parameters.AddWithValue("@StudentID", SelectedStudentId);
                    int mobileCount = (int)checkMobile.ExecuteScalar();

                    if (mobileCount > 0)
                    {
                        ShowMessage("✗ Mobile number already exists for another student!", false);
                        conn.Close();
                        return;
                    }

                    SqlCommand checkEmail = new SqlCommand("SELECT COUNT(*) FROM [dbo].[TotalStudents] WHERE Email = @Email AND StudentID != @StudentID", conn);
                    checkEmail.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                    checkEmail.Parameters.AddWithValue("@StudentID", SelectedStudentId);
                    int emailCount = (int)checkEmail.ExecuteScalar();

                    if (emailCount > 0)
                    {
                        ShowMessage("✗ Email already exists for another student!", false);
                        conn.Close();
                        return;
                    }
                    conn.Close();
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE [dbo].[TotalStudents] 
                                    SET Student_Name = @Student_Name, 
                                        [Father's_Name] = @Fathers_Name, 
                                        [Mother's_Name] = @Mothers_Name, 
                                        Mobile_Number = @Mobile_Number, 
                                        Email = @Email, 
                                        Course = @Course, 
                                        Batch = @Batch, 
                                        Address = @Address, 
                                        Status = @Status 
                                    WHERE StudentID = @StudentID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", SelectedStudentId);
                        cmd.Parameters.AddWithValue("@Student_Name", txtName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Fathers_Name", string.IsNullOrEmpty(txtFatherName.Text) ? DBNull.Value : (object)txtFatherName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Mothers_Name", string.IsNullOrEmpty(txtMotherName.Text) ? DBNull.Value : (object)txtMotherName.Text.Trim());
                        cmd.Parameters.AddWithValue("@Mobile_Number", txtMobile.Text.Trim());
                        cmd.Parameters.AddWithValue("@Email", txtEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@Course", txtCourse.Text.Trim());
                        cmd.Parameters.AddWithValue("@Batch", txtBatch.Text.Trim());
                        cmd.Parameters.AddWithValue("@Address", string.IsNullOrEmpty(txtAddress.Text) ? DBNull.Value : (object)txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            ShowMessage("✓ Student updated successfully!", true);
                        }
                        else
                        {
                            ShowMessage("✗ Student not found!", false);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error: " + ex.Message, false);
            }
        }

        private bool HasComplaintsOrAllocations(int studentId, out int complaintCount, out int allocationCount)
        {
            complaintCount = 0;
            allocationCount = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmdComplaint = new SqlCommand("SELECT COUNT(*) FROM Complaint WHERE StudentID = @StudentID AND IsActive = 1", conn);
                    cmdComplaint.Parameters.AddWithValue("@StudentID", studentId);
                    complaintCount = (int)cmdComplaint.ExecuteScalar();

                    SqlCommand cmdAllocation = new SqlCommand("SELECT COUNT(*) FROM RoomAllocation WHERE StudentID = @StudentID AND Status = 'Active'", conn);
                    cmdAllocation.Parameters.AddWithValue("@StudentID", studentId);
                    allocationCount = (int)cmdAllocation.ExecuteScalar();

                    conn.Close();
                }

                return (complaintCount > 0 || allocationCount > 0);
            }
            catch
            {
                return false;
            }
        }

        private void DeleteStudent(int studentId)
        {
            try
            {
                int complaintCount = 0;
                int allocationCount = 0;

                if (HasComplaintsOrAllocations(studentId, out complaintCount, out allocationCount))
                {
                    string message = "⚠️ Cannot delete this student because:\n\n";
                    if (complaintCount > 0)
                    {
                        message += $"• {complaintCount} active complaint(s) found\n";
                    }
                    if (allocationCount > 0)
                    {
                        message += $"• {allocationCount} active room allocation(s) found\n";
                    }
                    message += "\nPlease delete or resolve these first, then try again.";

                    ShowMessage(message, false);
                    return;
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string studentName = "";
                            SqlCommand getNameCmd = new SqlCommand("SELECT Student_Name FROM [dbo].[TotalStudents] WHERE StudentID = @StudentID", conn, transaction);
                            getNameCmd.Parameters.AddWithValue("@StudentID", studentId);
                            object nameObj = getNameCmd.ExecuteScalar();
                            if (nameObj != null)
                            {
                                studentName = nameObj.ToString();
                            }

                            SqlCommand deleteStudentCmd = new SqlCommand("DELETE FROM [dbo].[TotalStudents] WHERE StudentID = @StudentID", conn, transaction);
                            deleteStudentCmd.Parameters.AddWithValue("@StudentID", studentId);
                            int rowsAffected = deleteStudentCmd.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                transaction.Commit();
                                ShowMessage($"✓ Student '{studentName}' deleted successfully from database!", true);
                            }
                            else
                            {
                                transaction.Rollback();
                                ShowMessage("✗ Student not found!", false);
                            }
                        }
                        catch (SqlException ex)
                        {
                            transaction.Rollback();
                            ShowMessage("✗ Database error: " + ex.Message, false);
                        }
                        catch (Exception ex)
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error: " + ex.Message, false);
            }
        }

        private int GetComplaintCount(int studentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Complaint WHERE StudentID = @StudentID", conn);
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch { return 0; }
        }

        private int GetAllocationCount(int studentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM RoomAllocation WHERE StudentID = @StudentID AND Status = 'Active'", conn);
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch { return 0; }
        }

        private void LoadStudentToForm(int studentId)
        {
            try
            {
                string query = @"SELECT StudentID, Student_Name, [Father's_Name], [Mother's_Name], 
                                Mobile_Number, Email, Course, Batch, Address, Status 
                                FROM [dbo].[TotalStudents] WHERE StudentID = @StudentID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        SelectedStudentId = studentId;
                        txtStudentID.Text = reader["StudentID"].ToString();
                        txtName.Text = reader["Student_Name"].ToString();
                        txtFatherName.Text = reader["Father's_Name"]?.ToString() ?? "";
                        txtMotherName.Text = reader["Mother's_Name"]?.ToString() ?? "";
                        txtMobile.Text = reader["Mobile_Number"].ToString();
                        txtEmail.Text = reader["Email"].ToString();
                        txtCourse.Text = reader["Course"].ToString();
                        txtBatch.Text = reader["Batch"].ToString();
                        txtAddress.Text = reader["Address"]?.ToString() ?? "";
                        ddlStatus.SelectedValue = reader["Status"].ToString();

                        lblFormTitle.Text = "Update/Delete Student";
                        studentFormPanel.Style["display"] = "block";
                        ShowMessage($"✓ Data loaded! Student: {txtName.Text} (ID: {SelectedStudentId})", true);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error loading student: " + ex.Message, false);
            }
        }

        private void ClearForm()
        {
            txtStudentID.Text = "";
            txtName.Text = "";
            txtFatherName.Text = "";
            txtMotherName.Text = "";
            txtMobile.Text = "";
            txtEmail.Text = "";
            txtCourse.Text = "";
            txtBatch.Text = "";
            txtAddress.Text = "";
            ddlStatus.SelectedIndex = 0;
            LoadNextStudentID();
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            string script = $"showMessage('{message.Replace("'", "\\'")}', {isSuccess.ToString().ToLower()});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", script, true);
        }

        private void RefreshAll()
        {
            LoadAllStudents();
            UpdateStats();
            ClearForm();
            studentFormPanel.Style["display"] = "none";
            LoadNextStudentID();
            SelectedStudentId = 0;
            DeleteStudentId = 0;
            ShowMessage("✓ Data refreshed!", true);
        }

        // ==================== EVENT HANDLERS ====================

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
                LoadAllStudents();
            else
                SearchStudents(searchTerm);
        }

        protected void btnAddStudent_Click(object sender, EventArgs e)
        {
            lblFormTitle.Text = "Add New Student";
            ClearForm();
            studentFormPanel.Style["display"] = "block";
            ShowMessage("✓ Add Mode - Fill the form and click Save", true);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAll();
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text)) { ShowMessage("✗ Student Name is required!", false); return; }
            if (string.IsNullOrWhiteSpace(txtMobile.Text)) { ShowMessage("✗ Mobile number is required!", false); return; }
            if (string.IsNullOrWhiteSpace(txtEmail.Text)) { ShowMessage("✗ Email is required!", false); return; }
            if (string.IsNullOrWhiteSpace(txtCourse.Text)) { ShowMessage("✗ Course is required!", false); return; }
            if (string.IsNullOrWhiteSpace(txtBatch.Text)) { ShowMessage("✗ Batch is required!", false); return; }

            AddStudent();
            RefreshAll();
            studentFormPanel.Style["display"] = "none";
        }

        protected void btnUpdateStudent_Click(object sender, EventArgs e)
        {
            if (SelectedStudentId == 0)
            {
                ShowMessage("Please select a student first (use Select button from grid).", false);
                return;
            }

            UpdateStudent();
            RefreshAll();
            studentFormPanel.Style["display"] = "none";
        }

        protected void btnDeleteStudent_Click(object sender, EventArgs e)
        {
            if (SelectedStudentId == 0)
            {
                ShowMessage("Please select a student first (use Select button from grid).", false);
                return;
            }

            DeleteStudentId = SelectedStudentId;
            string studentName = txtName.Text;
            int complaintCount = GetComplaintCount(SelectedStudentId);
            int allocationCount = GetAllocationCount(SelectedStudentId);

            string script = $"openDeleteModal({SelectedStudentId}, '{studentName}', {complaintCount}, {allocationCount})";
            ClientScript.RegisterStartupScript(this.GetType(), "openModal", script, true);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            studentFormPanel.Style["display"] = "none";
            ClearForm();
            ShowMessage("Form cancelled", true);
        }

        protected void btnConfirmDelete_Click(object sender, EventArgs e)
        {
            DeleteStudent(DeleteStudentId);
            RefreshAll();
            ClientScript.RegisterStartupScript(this.GetType(), "closeModal", "closeModal();", true);
        }

        protected void grdStudents_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int studentId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "SelectStudent")
            {
                LoadStudentToForm(studentId);
            }
            else if (e.CommandName == "ViewStudent")
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(@"SELECT StudentID, Student_Name, [Father's_Name], [Mother's_Name], 
                                Mobile_Number, Email, Course, Batch, Address, Status 
                                FROM [dbo].[TotalStudents] WHERE StudentID = @ID", conn);
                    cmd.Parameters.AddWithValue("@ID", studentId);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string details = "<div style='font-family: Arial; line-height: 1.8;'>" +
                                        "<p><strong>📌 Student ID:</strong> " + studentId + "</p>" +
                                        "<p><strong>👤 Name:</strong> " + reader["Student_Name"] + "</p>" +
                                        "<p><strong>👨 Father's Name:</strong> " + (string.IsNullOrEmpty(reader["Father's_Name"]?.ToString()) ? "N/A" : reader["Father's_Name"]) + "</p>" +
                                        "<p><strong>👩 Mother's Name:</strong> " + (string.IsNullOrEmpty(reader["Mother's_Name"]?.ToString()) ? "N/A" : reader["Mother's_Name"]) + "</p>" +
                                        "<p><strong>📱 Mobile:</strong> " + reader["Mobile_Number"] + "</p>" +
                                        "<p><strong>📧 Email:</strong> " + reader["Email"] + "</p>" +
                                        "<p><strong>📚 Course:</strong> " + reader["Course"] + "</p>" +
                                        "<p><strong>📅 Batch:</strong> " + reader["Batch"] + "</p>" +
                                        "<p><strong>🏠 Address:</strong> " + (string.IsNullOrEmpty(reader["Address"]?.ToString()) ? "N/A" : reader["Address"]) + "</p>" +
                                        "<p><strong>⚡ Status:</strong> <span style='font-weight:bold;color:" +
                                        (reader["Status"].ToString() == "Active" ? "green" : (reader["Status"].ToString() == "Inactive" ? "orange" : "red")) + "'>" +
                                        reader["Status"] + "</span></p></div>";

                        ClientScript.RegisterStartupScript(this.GetType(), "openViewModal", $"openViewModal(`{details.Replace("'", "\\'")}`);", true);
                    }
                    reader.Close();
                    conn.Close();
                }
            }
        }

        protected void grdStudents_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["style"] = "cursor:pointer";
            }
        }

        protected void grdStudents_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}