using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GSP_ManageApp
{
    public partial class Complaints : System.Web.UI.Page
    {
        private string connectionString;
        private int deleteComplaintId = 0;
        private string userRole = "";

        public int SelectedComplaintId
        {
            get { return ViewState["SelectedComplaintId"] != null ? (int)ViewState["SelectedComplaintId"] : 0; }
            set { ViewState["SelectedComplaintId"] = value; }
        }

        public int SelectedStudentId
        {
            get { return ViewState["SelectedStudentId"] != null ? (int)ViewState["SelectedStudentId"] : 0; }
            set { ViewState["SelectedStudentId"] = value; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["UserName"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            connectionString = ConfigurationManager.ConnectionStrings["GSPDatabaseConnection1"].ConnectionString;
            userRole = Session["UserRole"].ToString();

            if (!IsPostBack)
            {
                LoadAllStudents();
                LoadAllComplaints();
                UpdateStatistics();
                LoadNextComplaintID();
                complaintFormPanel.Style["display"] = "none";

                SelectedComplaintId = 0;
                SelectedStudentId = 0;

                // Status dropdown - only Pending for everyone
                ddlStatus.Items.Clear();
                ddlStatus.Items.Add(new ListItem("Pending", "Pending"));

                // Student-specific restrictions
                if (userRole == "Student")
                {
                    // Student can select from dropdown (ENABLED)
                    ddlStudent.Enabled = true;

                    // Hide admin-only buttons
                    btnResolveComplaint.Visible = false;
                    btnUpdateComplaint.Visible = false;
                    btnDeleteComplaint.Visible = false;

                    // Get student ID from session
                    string studentId = Session["StudentID"]?.ToString();
                    if (!string.IsNullOrEmpty(studentId))
                    {
                        // Pre-select this student in dropdown
                        foreach (ListItem item in ddlStudent.Items)
                        {
                            if (item.Value == studentId)
                            {
                                item.Selected = true;
                                break;
                            }
                        }
                        // Auto-load room for this student
                        if (!string.IsNullOrEmpty(studentId))
                        {
                            LoadStudentRoom(Convert.ToInt32(studentId));
                        }
                    }
                }
                else
                {
                    // Admin/Warden can select any student
                    ddlStudent.Enabled = true;
                }
            }
        }

        public string GetStatusWithIcon(string status)
        {
            switch (status)
            {
                case "Pending": return "🔴 Pending";
                case "In Progress": return "🟡 In Progress";
                case "Resolved": return "✅ Resolved";
                case "Rejected": return "❌ Rejected";
                default: return status;
            }
        }

        private void LoadNextComplaintID()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(ComplaintID), 0) + 1 FROM [dbo].[Complaint]", conn);
                    int nextId = Convert.ToInt32(cmd.ExecuteScalar());
                    txtComplaintID.Text = nextId.ToString();
                    conn.Close();
                }
            }
            catch
            {
                txtComplaintID.Text = "Auto";
            }
        }

        private void LoadAllComplaints()
        {
            try
            {
                string query = @"
                    SELECT 
                        c.ComplaintID,
                        c.StudentID,
                        c.Student_Name AS StudentName,
                        ISNULL(c.RoomNumber, 'N/A') AS RoomNumber,
                        c.ComplaintType,
                        c.Description,
                        c.Priority,
                        c.Status,
                        c.ComplaintDate,
                        ISNULL(c.ResolutionRemarks, '') AS ResolutionRemarks
                    FROM Complaint c";

                if (userRole == "Student")
                {
                    string studentId = Session["StudentID"]?.ToString();
                    if (!string.IsNullOrEmpty(studentId))
                    {
                        query += " WHERE c.StudentID = " + studentId;
                    }
                }

                query += @"
                    ORDER BY 
                        CASE c.Priority 
                            WHEN 'Urgent' THEN 1
                            WHEN 'High' THEN 2
                            WHEN 'Medium' THEN 3
                            WHEN 'Low' THEN 4
                        END,
                        c.ComplaintDate DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grdComplaints.DataSource = dt;
                    grdComplaints.DataBind();
                    lblRecordCount.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading complaints: " + ex.Message);
                ShowMessage("Error loading complaints: " + ex.Message, false);
                lblRecordCount.Text = "0";
            }
        }

        private void LoadAllStudents()
        {
            try
            {
                ddlStudent.Items.Clear();
                ddlStudent.Items.Add(new ListItem("-- Select Student --", ""));

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT StudentID, Student_Name FROM TotalStudents WHERE Status = 'Active' ORDER BY Student_Name";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ddlStudent.Items.Add(new ListItem(reader["Student_Name"].ToString(), reader["StudentID"].ToString()));
                    }
                    reader.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading students: " + ex.Message, false);
            }
        }

        private void FilterData()
        {
            try
            {
                string searchTerm = txtSearch.Text.Trim();
                string status = ddlFilterStatus.SelectedValue;

                string query = @"
                    SELECT 
                        c.ComplaintID,
                        c.StudentID,
                        c.Student_Name AS StudentName,
                        ISNULL(c.RoomNumber, 'N/A') AS RoomNumber,
                        c.ComplaintType,
                        c.Description,
                        c.Priority,
                        c.Status,
                        c.ComplaintDate,
                        ISNULL(c.ResolutionRemarks, '') AS ResolutionRemarks
                    FROM Complaint c
                    WHERE (@Status = 'All' OR c.Status = @Status)
                    AND (c.Student_Name LIKE @Search OR c.RoomNumber LIKE @Search OR c.ComplaintType LIKE @Search OR c.Description LIKE @Search)";

                if (userRole == "Student")
                {
                    string studentId = Session["StudentID"]?.ToString();
                    if (!string.IsNullOrEmpty(studentId))
                    {
                        query += " AND c.StudentID = " + studentId;
                    }
                }

                query += @"
                    ORDER BY 
                        CASE c.Priority 
                            WHEN 'Urgent' THEN 1
                            WHEN 'High' THEN 2
                            WHEN 'Medium' THEN 3
                            WHEN 'Low' THEN 4
                        END,
                        c.ComplaintDate DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grdComplaints.DataSource = dt;
                    grdComplaints.DataBind();
                    lblRecordCount.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error filtering data: " + ex.Message, false);
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string studentFilter = "";
                    if (userRole == "Student")
                    {
                        string studentId = Session["StudentID"]?.ToString();
                        if (!string.IsNullOrEmpty(studentId))
                        {
                            studentFilter = " WHERE StudentID = " + studentId;
                        }
                    }

                    SqlCommand cmdTotal = new SqlCommand("SELECT COUNT(*) FROM Complaint" + studentFilter, conn);
                    lblTotalComplaints.Text = cmdTotal.ExecuteScalar().ToString();

                    SqlCommand cmdPending = new SqlCommand("SELECT COUNT(*) FROM Complaint WHERE Status = 'Pending'" + (studentFilter == "" ? "" : " AND StudentID = " + Session["StudentID"]), conn);
                    lblPendingComplaints.Text = cmdPending.ExecuteScalar().ToString();

                    SqlCommand cmdResolved = new SqlCommand("SELECT COUNT(*) FROM Complaint WHERE Status = 'Resolved'" + (studentFilter == "" ? "" : " AND StudentID = " + Session["StudentID"]), conn);
                    lblResolvedComplaints.Text = cmdResolved.ExecuteScalar().ToString();

                    SqlCommand cmdUrgent = new SqlCommand("SELECT COUNT(*) FROM Complaint WHERE Priority = 'Urgent' AND Status != 'Resolved'" + (studentFilter == "" ? "" : " AND StudentID = " + Session["StudentID"]), conn);
                    lblUrgentComplaints.Text = cmdUrgent.ExecuteScalar().ToString();

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error updating stats: " + ex.Message);
            }
        }

        private void LoadStudentRoom(int studentId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(@"SELECT ISNULL(r.RoomNumber, 'Not Allocated') AS RoomNumber 
                                                    FROM RoomAllocation ra
                                                    LEFT JOIN Rooms r ON ra.RoomID = r.RoomID
                                                    WHERE ra.StudentID = @StudentID AND ra.Status = 'Active'", conn);
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    object result = cmd.ExecuteScalar();
                    string roomNumber = result?.ToString() ?? "Not Allocated";
                    txtRoomNumber.Text = roomNumber;

                    // Check if room is allocated
                    if (roomNumber == "Not Allocated")
                    {
                        ViewState["HasRoomAllocation"] = false;
                    }
                    else
                    {
                        ViewState["HasRoomAllocation"] = true;
                    }
                    conn.Close();
                }
            }
            catch
            {
                txtRoomNumber.Text = "Not Allocated";
                ViewState["HasRoomAllocation"] = false;
            }
        }

        private void SaveComplaint()
        {
            try
            {
                if (string.IsNullOrEmpty(ddlStudent.SelectedValue) || string.IsNullOrEmpty(ddlComplaintType.SelectedValue) || string.IsNullOrEmpty(txtDescription.Text.Trim()))
                {
                    ShowMessage("Please fill all required fields!", false);
                    return;
                }

                int studentId = Convert.ToInt32(ddlStudent.SelectedValue);

                // Check if student has active room allocation
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand checkAllocationCmd = new SqlCommand(
                        "SELECT COUNT(*) FROM RoomAllocation WHERE StudentID = @StudentID AND Status = 'Active'", conn);
                    checkAllocationCmd.Parameters.AddWithValue("@StudentID", studentId);
                    int allocationCount = (int)checkAllocationCmd.ExecuteScalar();

                    if (allocationCount == 0)
                    {
                        ShowMessage("❌ Cannot register complaint!\n\nThis student does not have any active room allocation.\n\nPlease allocate a room to the student first.", false);
                        conn.Close();
                        return;
                    }
                    conn.Close();
                }

                string studentName = "";
                string roomNumber = "";
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand getAllocationCmd = new SqlCommand(
                        "SELECT TOP 1 ra.Student_Name, r.RoomNumber FROM RoomAllocation ra " +
                        "INNER JOIN Rooms r ON ra.RoomID = r.RoomID " +
                        "WHERE ra.StudentID = @StudentID AND ra.Status = 'Active'", conn);
                    getAllocationCmd.Parameters.AddWithValue("@StudentID", studentId);
                    SqlDataReader allocReader = getAllocationCmd.ExecuteReader();

                    if (allocReader.Read())
                    {
                        studentName = allocReader["Student_Name"].ToString();
                        roomNumber = allocReader["RoomNumber"].ToString();
                    }
                    allocReader.Close();
                    conn.Close();
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        INSERT INTO Complaint (StudentID, Student_Name, RoomNumber, ComplaintType, Description, Priority, Status, ComplaintDate) 
                        VALUES (@StudentID, @StudentName, @RoomNumber, @ComplaintType, @Description, @Priority, 'Pending', GETDATE())";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    cmd.Parameters.AddWithValue("@StudentName", studentName);
                    cmd.Parameters.AddWithValue("@RoomNumber", roomNumber);
                    cmd.Parameters.AddWithValue("@ComplaintType", ddlComplaintType.SelectedValue);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@Priority", ddlPriority.SelectedValue);

                    cmd.ExecuteNonQuery();
                    conn.Close();
                }

                ShowMessage("✓ Complaint registered successfully!", true);
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error: " + ex.Message, false);
            }
        }

        private void UpdateComplaint()
        {
            if (SelectedComplaintId == 0)
            {
                ShowMessage("Please select a complaint first (use Select button from grid).", false);
                return;
            }

            if (userRole == "Student")
            {
                ShowMessage("Students cannot update complaints. Only Admin/Warden can update.", false);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE Complaint 
                        SET ComplaintType = @ComplaintType, 
                            Description = @Description, 
                            Priority = @Priority, 
                            ResolutionRemarks = @ResolutionRemarks,
                            UpdatedAt = GETDATE()
                        WHERE ComplaintID = @ComplaintID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ComplaintID", SelectedComplaintId);
                    cmd.Parameters.AddWithValue("@ComplaintType", ddlComplaintType.SelectedValue);
                    cmd.Parameters.AddWithValue("@Description", txtDescription.Text.Trim());
                    cmd.Parameters.AddWithValue("@Priority", ddlPriority.SelectedValue);
                    cmd.Parameters.AddWithValue("@ResolutionRemarks", string.IsNullOrEmpty(txtResolutionRemarks.Text) ? DBNull.Value : (object)txtResolutionRemarks.Text.Trim());

                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        ShowMessage("✓ Complaint updated successfully!", true);
                    }
                    else
                    {
                        ShowMessage("✗ Failed to update complaint!", false);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error: " + ex.Message, false);
            }
        }

        private void UpdateComplaintStatus(int complaintId, string newStatus, string remarks)
        {
            if (userRole == "Student")
            {
                ShowMessage("Students cannot resolve complaints. Only Admin/Warden can resolve.", false);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        UPDATE Complaint 
                        SET Status = @Status, 
                            ResolutionRemarks = @Remarks,
                            ResolutionDate = CASE WHEN @Status IN ('Resolved', 'Rejected') THEN GETDATE() ELSE NULL END,
                            UpdatedAt = GETDATE()
                        WHERE ComplaintID = @ComplaintID";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ComplaintID", complaintId);
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@Remarks", remarks);
                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage($"✓ Complaint marked as {newStatus}!", true);
                    }
                    else
                    {
                        ShowMessage("✗ Failed to update status!", false);
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error: " + ex.Message, false);
            }
        }

        private void DeleteComplaint(int complaintId)
        {
            if (userRole == "Student")
            {
                ShowMessage("Students cannot delete complaints. Only Admin/Warden can delete.", false);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "DELETE FROM Complaint WHERE ComplaintID = @ComplaintID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ComplaintID", complaintId);
                    int rows = cmd.ExecuteNonQuery();
                    conn.Close();

                    if (rows > 0)
                    {
                        ShowMessage("✓ Complaint permanently deleted from database!", true);
                        System.Diagnostics.Debug.WriteLine($"Complaint {complaintId} permanently deleted");
                    }
                    else
                    {
                        ShowMessage("✗ Complaint not found!", false);
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                System.Diagnostics.Debug.WriteLine("SQL Error: " + sqlEx.Message);
                if (sqlEx.Message.Contains("REFERENCE"))
                {
                    ShowMessage("✗ Cannot delete! This complaint is linked to other records.", false);
                }
                else
                {
                    ShowMessage("✗ Database error: " + sqlEx.Message, false);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Delete error: " + ex.Message);
                ShowMessage("✗ Error: " + ex.Message, false);
            }
        }

        private void LoadComplaintToForm(int complaintId)
        {
            try
            {
                string query = @"
                    SELECT ComplaintID, StudentID, Student_Name, RoomNumber, ComplaintType, Description, 
                           Priority, Status, ResolutionRemarks
                    FROM Complaint WHERE ComplaintID = @ComplaintID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ComplaintID", complaintId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        int studentId = Convert.ToInt32(reader["StudentID"]);

                        if (userRole == "Student")
                        {
                            string loggedInStudentId = Session["StudentID"]?.ToString();
                            if (string.IsNullOrEmpty(loggedInStudentId) || studentId != Convert.ToInt32(loggedInStudentId))
                            {
                                ShowMessage("You can only view your own complaints!", false);
                                reader.Close();
                                return;
                            }
                        }

                        SelectedComplaintId = complaintId;
                        SelectedStudentId = studentId;

                        txtComplaintID.Text = reader["ComplaintID"].ToString();
                        txtRoomNumber.Text = reader["RoomNumber"].ToString();
                        ddlComplaintType.SelectedValue = reader["ComplaintType"].ToString();
                        txtDescription.Text = reader["Description"].ToString();
                        ddlPriority.SelectedValue = reader["Priority"].ToString();
                        txtResolutionRemarks.Text = reader["ResolutionRemarks"]?.ToString() ?? "";

                        ddlStudent.ClearSelection();
                        foreach (ListItem item in ddlStudent.Items)
                        {
                            if (item.Value == SelectedStudentId.ToString())
                            {
                                item.Selected = true;
                                break;
                            }
                        }

                        lblFormTitle.Text = "Update/Resolve/Delete Complaint";
                        complaintFormPanel.Style["display"] = "block";
                        ShowMessage($"✓ Data loaded! Complaint ID: {SelectedComplaintId}", true);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error loading complaint: " + ex.Message, false);
            }
        }

        private void ClearForm()
        {
            txtComplaintID.Text = "";
            if (ddlStudent.Items.Count > 0)
                ddlStudent.SelectedIndex = 0;
            txtRoomNumber.Text = "";
            ddlComplaintType.SelectedIndex = 0;
            txtDescription.Text = "";
            ddlPriority.SelectedIndex = 1;
            txtResolutionRemarks.Text = "";
            LoadNextComplaintID();
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            string script = $"showMessage('{message.Replace("'", "\\'")}', {isSuccess.ToString().ToLower()});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", script, true);
        }

        private void RefreshAllData()
        {
            LoadAllComplaints();
            LoadAllStudents();
            UpdateStatistics();
            ClearForm();
            complaintFormPanel.Style["display"] = "none";
            LoadNextComplaintID();
            SelectedComplaintId = 0;
            SelectedStudentId = 0;
            deleteComplaintId = 0;
            ShowMessage("✓ Data refreshed!", true);
        }

        // ==================== EVENT HANDLERS ====================

        protected void ddlStudent_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ddlStudent.SelectedValue))
            {
                int studentId = Convert.ToInt32(ddlStudent.SelectedValue);
                LoadStudentRoom(studentId);

                // Check if room is allocated
                if (ViewState["HasRoomAllocation"] != null && (bool)ViewState["HasRoomAllocation"] == false)
                {
                    ShowMessage("⚠️ This student does not have any active room allocation. Please allocate a room first.", false);
                }
            }
        }

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
                LoadAllComplaints();
            else
                FilterData();
        }

        protected void ddlFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterData();
        }

        protected void btnNewComplaint_Click(object sender, EventArgs e)
        {
            lblFormTitle.Text = "Register New Complaint";
            ClearForm();
            complaintFormPanel.Style["display"] = "block";
            ShowMessage("✓ Add Mode - Fill the form and click Save", true);
        }

        protected void btnSaveComplaint_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlStudent.SelectedValue)) { ShowMessage("✗ Please select a student!", false); return; }
            if (string.IsNullOrEmpty(ddlComplaintType.SelectedValue)) { ShowMessage("✗ Please select complaint type!", false); return; }
            if (string.IsNullOrEmpty(txtDescription.Text.Trim())) { ShowMessage("✗ Description is required!", false); return; }

            // Check if student has room allocation before saving
            int studentId = Convert.ToInt32(ddlStudent.SelectedValue);
            bool hasRoomAllocation = false;
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM RoomAllocation WHERE StudentID = @StudentID AND Status = 'Active'", conn);
                checkCmd.Parameters.AddWithValue("@StudentID", studentId);
                int count = (int)checkCmd.ExecuteScalar();
                hasRoomAllocation = count > 0;
                conn.Close();
            }

            if (!hasRoomAllocation)
            {
                ShowMessage("❌ Cannot register complaint! This student does not have any active room allocation.", false);
                return;
            }

            SaveComplaint();
            RefreshAllData();
            complaintFormPanel.Style["display"] = "none";
        }

        protected void btnUpdateComplaint_Click(object sender, EventArgs e)
        {
            if (SelectedComplaintId == 0)
            {
                ShowMessage("Please select a complaint first (use Select button from grid).", false);
                return;
            }
            UpdateComplaint();
            RefreshAllData();
            complaintFormPanel.Style["display"] = "none";
        }

        protected void btnResolveComplaint_Click(object sender, EventArgs e)
        {
            if (SelectedComplaintId == 0)
            {
                ShowMessage("Please select a complaint first (use Select button from grid).", false);
                return;
            }

            txtResolveRemarks.Text = "";
            ClientScript.RegisterStartupScript(this.GetType(), "openResolveModal", "openResolveModal();", true);
        }

        protected void btnConfirmResolve_Click(object sender, EventArgs e)
        {
            if (SelectedComplaintId > 0)
            {
                string remarks = txtResolveRemarks.Text.Trim();
                if (string.IsNullOrEmpty(remarks))
                {
                    ShowMessage("Please enter resolution remarks.", false);
                    return;
                }
                UpdateComplaintStatus(SelectedComplaintId, "Resolved", remarks);
                RefreshAllData();
                ClientScript.RegisterStartupScript(this.GetType(), "closeModal", "closeResolveModal();", true);
            }
        }

        protected void btnDeleteComplaint_Click(object sender, EventArgs e)
        {
            if (SelectedComplaintId == 0)
            {
                ShowMessage("Please select a complaint first (use Select button from grid).", false);
                return;
            }

            deleteComplaintId = SelectedComplaintId;
            string script = "if(confirm('Are you sure you want to permanently delete this complaint? This action cannot be undone.')) { " +
                            "document.getElementById('" + btnConfirmDelete.ClientID + "').click(); }";
            ClientScript.RegisterStartupScript(this.GetType(), "deleteConfirm", script, true);
        }

        protected void btnCancelComplaint_Click(object sender, EventArgs e)
        {
            complaintFormPanel.Style["display"] = "none";
            ClearForm();
            ShowMessage("Form cancelled", true);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAllData();
        }

        protected void btnConfirmDelete_Click(object sender, EventArgs e)
        {
            if (deleteComplaintId > 0)
            {
                DeleteComplaint(deleteComplaintId);
                RefreshAllData();
                deleteComplaintId = 0;
                SelectedComplaintId = 0;
            }
        }

        protected void grdComplaints_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int complaintId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "SelectComplaint")
            {
                LoadComplaintToForm(complaintId);
            }
            else if (e.CommandName == "ViewComplaint")
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(@"SELECT ComplaintID, Student_Name, RoomNumber, ComplaintType, Description, 
                                Priority, Status, ComplaintDate, ResolutionRemarks, ResolutionDate 
                                FROM Complaint WHERE ComplaintID = @ID", conn);
                    cmd.Parameters.AddWithValue("@ID", complaintId);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string details = "<div style='font-family: Arial; line-height: 1.8;'>" +
                                        "<p><strong>📌 Complaint ID:</strong> " + reader["ComplaintID"] + "</p>" +
                                        "<p><strong>👤 Student:</strong> " + reader["Student_Name"] + "</p>" +
                                        "<p><strong>🚪 Room:</strong> " + reader["RoomNumber"] + "</p>" +
                                        "<p><strong>📋 Type:</strong> " + reader["ComplaintType"] + "</p>" +
                                        "<p><strong>📝 Description:</strong> " + reader["Description"] + "</p>" +
                                        "<p><strong>⚠️ Priority:</strong> <span style='font-weight:bold;color:" +
                                        (reader["Priority"].ToString() == "Urgent" ? "red" : (reader["Priority"].ToString() == "High" ? "orange" : "blue")) + "'>" +
                                        reader["Priority"] + "</span></p>" +
                                        "<p><strong>⚡ Status:</strong> <span style='font-weight:bold;color:" +
                                        (reader["Status"].ToString() == "Resolved" ? "green" : "red") + "'>" +
                                        reader["Status"] + "</span></p>" +
                                        "<p><strong>📅 Date:</strong> " + Convert.ToDateTime(reader["ComplaintDate"]).ToString("dd/MM/yyyy HH:mm") + "</p>" +
                                        "<p><strong>💬 Resolution Remarks:</strong> " + (string.IsNullOrEmpty(reader["ResolutionRemarks"]?.ToString()) ? "N/A" : reader["ResolutionRemarks"]) + "</p>" +
                                        "<p><strong>📅 Resolution Date:</strong> " + (reader["ResolutionDate"] == DBNull.Value ? "N/A" : Convert.ToDateTime(reader["ResolutionDate"]).ToString("dd/MM/yyyy HH:mm")) + "</p></div>";

                        ClientScript.RegisterStartupScript(this.GetType(), "openViewModal", $"openViewModal(`{details.Replace("'", "\\'")}`);", true);
                    }
                    reader.Close();
                    conn.Close();
                }
            }
        }

        protected void grdComplaints_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["style"] = "cursor:pointer";
            }
        }

        protected void grdComplaints_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}