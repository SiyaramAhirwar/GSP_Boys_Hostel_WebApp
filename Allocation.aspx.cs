using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GSP_ManageApp
{
    public partial class Allocation : System.Web.UI.Page
    {
        private string connectionString;
        private int deleteAllocationId = 0;

        // Store selected values in ViewState to persist across postbacks
        public int SelectedAllocationId
        {
            get { return ViewState["SelectedAllocationId"] != null ? (int)ViewState["SelectedAllocationId"] : 0; }
            set { ViewState["SelectedAllocationId"] = value; }
        }

        public int SelectedStudentId
        {
            get { return ViewState["SelectedStudentId"] != null ? (int)ViewState["SelectedStudentId"] : 0; }
            set { ViewState["SelectedStudentId"] = value; }
        }

        public int SelectedRoomId
        {
            get { return ViewState["SelectedRoomId"] != null ? (int)ViewState["SelectedRoomId"] : 0; }
            set { ViewState["SelectedRoomId"] = value; }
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
                LoadAllAllocations();
                LoadAllStudents();
                LoadAllRooms();
                UpdateStatistics();
                UpdateRoomTypeStats();
                LoadNextAllocationID();
                allocationForm.Style["display"] = "none";

                // Reset selected values on fresh page load
                SelectedAllocationId = 0;
                SelectedStudentId = 0;
                SelectedRoomId = 0;
            }
        }

        private void LoadNextAllocationID()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(AllocationID), 0) + 1 FROM [dbo].[RoomAllocation]", conn);
                    int nextId = Convert.ToInt32(cmd.ExecuteScalar());
                    txtAllocationID.Text = nextId.ToString();
                    conn.Close();
                }
            }
            catch
            {
                txtAllocationID.Text = "Auto";
            }
        }

        private void LoadAllAllocations()
        {
            try
            {
                string query = @"
                    SELECT 
                        RA.AllocationID,
                        RA.StudentID,
                        RA.RoomID,
                        RA.Student_Name AS StudentName,
                        RA.RoomNumber,
                        R.RoomType,
                        RA.AllocationDate,
                        RA.Status,
                        ISNULL(RA.Remarks, '') AS Remarks
                    FROM RoomAllocation RA
                    INNER JOIN Rooms R ON RA.RoomID = R.RoomID
                    ORDER BY RA.AllocationDate DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grdAllocations.DataSource = dt;
                    grdAllocations.DataBind();
                    lblRecordCount.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading allocations: " + ex.Message, false);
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
                    string query = @"
                        SELECT StudentID, Student_Name 
                        FROM TotalStudents 
                        WHERE Status = 'Active'
                        ORDER BY Student_Name";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ddlStudent.Items.Add(new ListItem(reader["Student_Name"].ToString(), reader["StudentID"].ToString()));
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading students: " + ex.Message, false);
            }
        }

        private void LoadAllRooms()
        {
            try
            {
                ddlRoom.Items.Clear();
                ddlRoom.Items.Add(new ListItem("-- Select Room --", ""));

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            R.RoomID, 
                            R.RoomNumber + ' - ' + R.RoomType + ' (Capacity: ' + CAST(R.Capacity AS VARCHAR) + ') - ' + 
                            CASE 
                                WHEN R.Status = 'Available' THEN '🟢 Available'
                                WHEN R.Status = 'Partial' THEN '🟡 Partial (' + CAST(
                                    (SELECT COUNT(*) FROM RoomAllocation WHERE RoomID = R.RoomID AND Status = 'Active') AS VARCHAR) + '/' + CAST(R.Capacity AS VARCHAR) + ')'
                                WHEN R.Status = 'Occupied' THEN '🔴 Occupied'
                                ELSE R.Status
                            END AS RoomDisplay
                        FROM Rooms R
                        WHERE R.IsActive = 1
                        ORDER BY R.RoomNumber";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ddlRoom.Items.Add(new ListItem(reader["RoomDisplay"].ToString(), reader["RoomID"].ToString()));
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading rooms: " + ex.Message, false);
            }
        }

        private void LoadAvailableRooms()
        {
            try
            {
                ddlRoom.Items.Clear();
                ddlRoom.Items.Add(new ListItem("-- Select Room --", ""));

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT 
                            R.RoomID, 
                            R.RoomNumber + ' - ' + R.RoomType + ' (Available: ' + 
                            CAST(R.Capacity - ISNULL((SELECT COUNT(*) FROM RoomAllocation WHERE RoomID = R.RoomID AND Status = 'Active'), 0) AS VARCHAR) + '/' + 
                            CAST(R.Capacity AS VARCHAR) + ')' AS RoomDisplay
                        FROM Rooms R
                        WHERE R.IsActive = 1
                        AND (R.Capacity > (SELECT COUNT(*) FROM RoomAllocation WHERE RoomID = R.RoomID AND Status = 'Active'))
                        ORDER BY R.RoomNumber";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ddlRoom.Items.Add(new ListItem(reader["RoomDisplay"].ToString(), reader["RoomID"].ToString()));
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading rooms: " + ex.Message, false);
            }
        }

        private void LoadUnallocatedStudents()
        {
            try
            {
                ddlStudent.Items.Clear();
                ddlStudent.Items.Add(new ListItem("-- Select Student --", ""));

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT StudentID, Student_Name 
                        FROM TotalStudents 
                        WHERE Status = 'Active'
                        AND StudentID NOT IN (
                            SELECT StudentID FROM RoomAllocation WHERE Status = 'Active'
                        )
                        ORDER BY Student_Name";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        ddlStudent.Items.Add(new ListItem(reader["Student_Name"].ToString(), reader["StudentID"].ToString()));
                    }
                    reader.Close();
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
                        RA.AllocationID,
                        RA.StudentID,
                        RA.RoomID,
                        RA.Student_Name AS StudentName,
                        RA.RoomNumber,
                        R.RoomType,
                        RA.AllocationDate,
                        RA.Status,
                        ISNULL(RA.Remarks, '') AS Remarks
                    FROM RoomAllocation RA
                    INNER JOIN Rooms R ON RA.RoomID = R.RoomID
                    WHERE (@Status = 'All' OR RA.Status = @Status)
                    AND (RA.Student_Name LIKE @Search OR RA.RoomNumber LIKE @Search)
                    ORDER BY RA.AllocationDate DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Search", "%" + searchTerm + "%");

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grdAllocations.DataSource = dt;
                    grdAllocations.DataBind();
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

                    SqlCommand cmdTotal = new SqlCommand("SELECT COUNT(*) FROM TotalStudents WHERE Status = 'Active'", conn);
                    lblTotalStudents.Text = cmdTotal.ExecuteScalar().ToString();

                    SqlCommand cmdAllocated = new SqlCommand("SELECT COUNT(*) FROM RoomAllocation WHERE Status = 'Active'", conn);
                    lblAllocatedStudents.Text = cmdAllocated.ExecuteScalar().ToString();

                    SqlCommand cmdAvailable = new SqlCommand(@"SELECT COUNT(*) FROM Rooms R 
                        WHERE R.IsActive = 1 
                        AND R.Capacity > (SELECT ISNULL(COUNT(*), 0) FROM RoomAllocation WHERE RoomID = R.RoomID AND Status = 'Active')", conn);
                    lblAvailableRooms.Text = cmdAvailable.ExecuteScalar().ToString();

                    SqlCommand cmdOccupied = new SqlCommand(@"SELECT COUNT(*) FROM Rooms R 
                        WHERE R.IsActive = 1 
                        AND R.Capacity <= (SELECT ISNULL(COUNT(*), 0) FROM RoomAllocation WHERE RoomID = R.RoomID AND Status = 'Active')", conn);
                    lblOccupiedRooms.Text = cmdOccupied.ExecuteScalar().ToString();

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error updating stats: " + ex.Message);
            }
        }

        private void UpdateRoomTypeStats()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Single Rooms
                    SqlCommand cmdSingle = new SqlCommand(@"
                        SELECT 
                            ISNULL((SELECT COUNT(*) FROM RoomAllocation RA INNER JOIN Rooms R ON RA.RoomID = R.RoomID WHERE R.RoomType = 'Single' AND RA.Status = 'Active'), 0) AS Occupied,
                            (SELECT COUNT(*) FROM Rooms WHERE RoomType = 'Single' AND IsActive = 1) AS Total", conn);
                    SqlDataReader reader = cmdSingle.ExecuteReader();
                    if (reader.Read())
                    {
                        lblSingleOccupied.Text = $"{reader["Occupied"]}/{reader["Total"]}";
                    }
                    reader.Close();

                    // Double Rooms
                    SqlCommand cmdDouble = new SqlCommand(@"
                        SELECT 
                            ISNULL((SELECT COUNT(*) FROM RoomAllocation RA INNER JOIN Rooms R ON RA.RoomID = R.RoomID WHERE R.RoomType = 'Double' AND RA.Status = 'Active'), 0) AS Occupied,
                            (SELECT COUNT(*) FROM Rooms WHERE RoomType = 'Double' AND IsActive = 1) AS Total", conn);
                    reader = cmdDouble.ExecuteReader();
                    if (reader.Read())
                    {
                        lblDoubleOccupied.Text = $"{reader["Occupied"]}/{reader["Total"]}";
                    }
                    reader.Close();

                    // Triple Rooms
                    SqlCommand cmdTriple = new SqlCommand(@"
                        SELECT 
                            ISNULL((SELECT COUNT(*) FROM RoomAllocation RA INNER JOIN Rooms R ON RA.RoomID = R.RoomID WHERE R.RoomType = 'Triple' AND RA.Status = 'Active'), 0) AS Occupied,
                            (SELECT COUNT(*) FROM Rooms WHERE RoomType = 'Triple' AND IsActive = 1) AS Total", conn);
                    reader = cmdTriple.ExecuteReader();
                    if (reader.Read())
                    {
                        lblTripleOccupied.Text = $"{reader["Occupied"]}/{reader["Total"]}";
                    }
                    reader.Close();

                    // Dormitory Rooms
                    SqlCommand cmdDorm = new SqlCommand(@"
                        SELECT 
                            ISNULL((SELECT COUNT(*) FROM RoomAllocation RA INNER JOIN Rooms R ON RA.RoomID = R.RoomID WHERE R.RoomType LIKE '%Dormitory%' AND RA.Status = 'Active'), 0) AS Occupied,
                            (SELECT COUNT(*) FROM Rooms WHERE RoomType LIKE '%Dormitory%' AND IsActive = 1) AS Total", conn);
                    reader = cmdDorm.ExecuteReader();
                    if (reader.Read())
                    {
                        lblDormitoryOccupied.Text = $"{reader["Occupied"]}/{reader["Total"]}";
                    }
                    reader.Close();

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error updating room stats: " + ex.Message);
            }
        }

        // ========== SAVE ALLOCATION WITH PROPER CAPACITY CHECK ==========
        private void SaveAllocation()
        {
            try
            {
                if (string.IsNullOrEmpty(ddlStudent.SelectedValue) || string.IsNullOrEmpty(ddlRoom.SelectedValue))
                {
                    ShowMessage("Please select both student and room.", false);
                    return;
                }

                int studentId = Convert.ToInt32(ddlStudent.SelectedValue);
                int roomId = Convert.ToInt32(ddlRoom.SelectedValue);
                DateTime allocDate = string.IsNullOrEmpty(txtAllocationDate.Text) ? DateTime.Now : Convert.ToDateTime(txtAllocationDate.Text);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check if student already has active allocation
                    SqlCommand checkStudentCmd = new SqlCommand("SELECT COUNT(*) FROM RoomAllocation WHERE StudentID = @StudentID AND Status = 'Active'", conn);
                    checkStudentCmd.Parameters.AddWithValue("@StudentID", studentId);
                    int existingAlloc = (int)checkStudentCmd.ExecuteScalar();

                    if (existingAlloc > 0)
                    {
                        ShowMessage("❌ This student already has an active room allocation!", false);
                        conn.Close();
                        return;
                    }

                    // Get room capacity and current occupancy
                    SqlCommand getRoomInfoCmd = new SqlCommand(@"
                        SELECT R.Capacity, 
                               ISNULL((SELECT COUNT(*) FROM RoomAllocation WHERE RoomID = R.RoomID AND Status = 'Active'), 0) AS CurrentOccupancy
                        FROM Rooms R WHERE R.RoomID = @RoomID", conn);
                    getRoomInfoCmd.Parameters.AddWithValue("@RoomID", roomId);
                    SqlDataReader reader = getRoomInfoCmd.ExecuteReader();

                    int capacity = 0;
                    int currentOccupancy = 0;
                    if (reader.Read())
                    {
                        capacity = Convert.ToInt32(reader["Capacity"]);
                        currentOccupancy = Convert.ToInt32(reader["CurrentOccupancy"]);
                    }
                    reader.Close();

                    // Check if room has available space
                    if (currentOccupancy >= capacity)
                    {
                        ShowMessage($"❌ This room is already fully occupied! (Capacity: {capacity}, Current: {currentOccupancy})", false);
                        conn.Close();
                        return;
                    }

                    // Get student name and room number
                    string studentName = "";
                    string roomNumber = "";

                    SqlCommand cmdStudent = new SqlCommand("SELECT Student_Name FROM TotalStudents WHERE StudentID = @StudentID", conn);
                    cmdStudent.Parameters.AddWithValue("@StudentID", studentId);
                    studentName = cmdStudent.ExecuteScalar().ToString();

                    SqlCommand cmdRoom = new SqlCommand("SELECT RoomNumber FROM Rooms WHERE RoomID = @RoomID", conn);
                    cmdRoom.Parameters.AddWithValue("@RoomID", roomId);
                    roomNumber = cmdRoom.ExecuteScalar().ToString();

                    // Insert allocation
                    string query = @"
                        INSERT INTO RoomAllocation 
                        (StudentID, RoomID, RoomNumber, Student_Name, AllocationDate, Remarks, Status) 
                        VALUES 
                        (@StudentID, @RoomID, @RoomNumber, @StudentName, @AllocationDate, @Remarks, 'Active')";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    cmd.Parameters.AddWithValue("@RoomID", roomId);
                    cmd.Parameters.AddWithValue("@RoomNumber", roomNumber);
                    cmd.Parameters.AddWithValue("@StudentName", studentName);
                    cmd.Parameters.AddWithValue("@AllocationDate", allocDate);
                    cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrEmpty(txtRemarks.Text) ? DBNull.Value : (object)txtRemarks.Text.Trim());
                    cmd.ExecuteNonQuery();

                    // Update room status based on new occupancy
                    int newOccupancy = currentOccupancy + 1;
                    string roomStatus = newOccupancy >= capacity ? "Occupied" : "Partial";

                    SqlCommand cmdUpdateRoom = new SqlCommand(@"
                        UPDATE Rooms SET Status = @Status, UpdatedAt = GETDATE() WHERE RoomID = @RoomID", conn);
                    cmdUpdateRoom.Parameters.AddWithValue("@Status", roomStatus);
                    cmdUpdateRoom.Parameters.AddWithValue("@RoomID", roomId);
                    cmdUpdateRoom.ExecuteNonQuery();

                    conn.Close();

                    // ========== FIXED: Calculate remaining slots correctly ==========
                    int remainingSlots = capacity - newOccupancy;

                    if (remainingSlots > 0)
                    {
                        ShowMessage($"✓ Room allocated successfully! {remainingSlots} more slot(s) available in this room.", true);
                    }
                    else
                    {
                        ShowMessage($"✓ Room allocated successfully! Room is now fully occupied.", true);
                    }
                    // ========== END OF FIX ==========

                    RefreshAllData();
                    allocationForm.Style["display"] = "none";
                }
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error saving allocation: " + ex.Message, false);
            }
        }

        // ========== UPDATE ALLOCATION ==========
        private void UpdateAllocation()
        {
            if (SelectedAllocationId == 0)
            {
                ShowMessage("Please select an allocation first (use Select button from grid).", false);
                return;
            }

            try
            {
                int newRoomId = Convert.ToInt32(ddlRoom.SelectedValue);
                DateTime allocDate = string.IsNullOrEmpty(txtAllocationDate.Text) ? DateTime.Now : Convert.ToDateTime(txtAllocationDate.Text);

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Get old room ID
                    SqlCommand getOldRoomCmd = new SqlCommand("SELECT RoomID FROM RoomAllocation WHERE AllocationID = @AllocationID", conn);
                    getOldRoomCmd.Parameters.AddWithValue("@AllocationID", SelectedAllocationId);
                    int oldRoomId = (int)getOldRoomCmd.ExecuteScalar();

                    // Check capacity for new room
                    SqlCommand getRoomInfoCmd = new SqlCommand(@"
                        SELECT R.Capacity, 
                               ISNULL((SELECT COUNT(*) FROM RoomAllocation WHERE RoomID = R.RoomID AND Status = 'Active' AND AllocationID != @AllocationID), 0) AS CurrentOccupancy
                        FROM Rooms R WHERE R.RoomID = @RoomID", conn);
                    getRoomInfoCmd.Parameters.AddWithValue("@RoomID", newRoomId);
                    getRoomInfoCmd.Parameters.AddWithValue("@AllocationID", SelectedAllocationId);
                    SqlDataReader reader = getRoomInfoCmd.ExecuteReader();

                    int capacity = 0;
                    int currentOccupancy = 0;
                    if (reader.Read())
                    {
                        capacity = Convert.ToInt32(reader["Capacity"]);
                        currentOccupancy = Convert.ToInt32(reader["CurrentOccupancy"]);
                    }
                    reader.Close();

                    if (currentOccupancy >= capacity)
                    {
                        ShowMessage($"❌ Target room is already fully occupied! (Capacity: {capacity})", false);
                        conn.Close();
                        return;
                    }

                    // Get new room number
                    string newRoomNumber = "";
                    SqlCommand cmdRoom = new SqlCommand("SELECT RoomNumber FROM Rooms WHERE RoomID = @RoomID", conn);
                    cmdRoom.Parameters.AddWithValue("@RoomID", newRoomId);
                    newRoomNumber = cmdRoom.ExecuteScalar().ToString();

                    // Update allocation
                    string updateQuery = @"
                        UPDATE RoomAllocation 
                        SET RoomID = @RoomID,
                            RoomNumber = @RoomNumber,
                            AllocationDate = @AllocationDate,
                            Remarks = @Remarks
                        WHERE AllocationID = @AllocationID";

                    SqlCommand cmd = new SqlCommand(updateQuery, conn);
                    cmd.Parameters.AddWithValue("@AllocationID", SelectedAllocationId);
                    cmd.Parameters.AddWithValue("@RoomID", newRoomId);
                    cmd.Parameters.AddWithValue("@RoomNumber", newRoomNumber);
                    cmd.Parameters.AddWithValue("@AllocationDate", allocDate);
                    cmd.Parameters.AddWithValue("@Remarks", string.IsNullOrEmpty(txtRemarks.Text) ? DBNull.Value : (object)txtRemarks.Text.Trim());
                    cmd.ExecuteNonQuery();

                    // Update both rooms' status
                    UpdateRoomStatus(conn, oldRoomId);
                    UpdateRoomStatus(conn, newRoomId);

                    conn.Close();
                }

                ShowMessage("✓ Allocation updated successfully!", true);
                RefreshAllData();
                allocationForm.Style["display"] = "none";
                SelectedAllocationId = 0;
                SelectedStudentId = 0;
                SelectedRoomId = 0;
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error updating allocation: " + ex.Message, false);
            }
        }

        // Helper method to update room status based on current occupancy
        private void UpdateRoomStatus(SqlConnection conn, int roomId)
        {
            SqlCommand cmd = new SqlCommand(@"
                UPDATE Rooms 
                SET Status = CASE 
                    WHEN (SELECT COUNT(*) FROM RoomAllocation WHERE RoomID = @RoomID AND Status = 'Active') >= Capacity 
                    THEN 'Occupied' 
                    WHEN (SELECT COUNT(*) FROM RoomAllocation WHERE RoomID = @RoomID AND Status = 'Active') > 0 
                    THEN 'Partial' 
                    ELSE 'Available' 
                END,
                UpdatedAt = GETDATE()
                WHERE RoomID = @RoomID", conn);
            cmd.Parameters.AddWithValue("@RoomID", roomId);
            cmd.ExecuteNonQuery();
        }

        // ========== RELEASE ROOM ==========
        private void ReleaseRoom()
        {
            if (SelectedAllocationId == 0)
            {
                ShowMessage("Please select an allocation to release first (use Select button).", false);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Get allocation details
                            string studentName = "";
                            string roomNumber = "";
                            int roomId = 0;

                            SqlCommand getDetailsCmd = new SqlCommand(
                                "SELECT Student_Name, RoomNumber, RoomID FROM RoomAllocation WHERE AllocationID = @AllocationID",
                                conn, transaction);
                            getDetailsCmd.Parameters.AddWithValue("@AllocationID", SelectedAllocationId);
                            SqlDataReader reader = getDetailsCmd.ExecuteReader();
                            if (reader.Read())
                            {
                                studentName = reader["Student_Name"].ToString();
                                roomNumber = reader["RoomNumber"].ToString();
                                roomId = Convert.ToInt32(reader["RoomID"]);
                            }
                            reader.Close();

                            // Update allocation status to Released
                            string updateQuery = @"
                                UPDATE RoomAllocation 
                                SET Status = 'Released', 
                                    ReleaseDate = GETDATE(),
                                    Remarks = ISNULL(Remarks, '') + ' - Released on ' + CONVERT(VARCHAR, GETDATE(), 106)
                                WHERE AllocationID = @AllocationID";

                            SqlCommand cmd = new SqlCommand(updateQuery, conn, transaction);
                            cmd.Parameters.AddWithValue("@AllocationID", SelectedAllocationId);
                            cmd.ExecuteNonQuery();

                            // Update room status
                            UpdateRoomStatus(conn, roomId);

                            transaction.Commit();
                            ShowMessage($"✓ Room {roomNumber} released successfully for student {studentName}!", true);

                            // Reset selected allocation
                            SelectedAllocationId = 0;
                            SelectedStudentId = 0;
                            SelectedRoomId = 0;

                            // Refresh data
                            RefreshAllData();
                            allocationForm.Style["display"] = "none";
                            ClearForm();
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
                ShowMessage("✗ Error releasing room: " + ex.Message, false);
            }
        }

        private void DeleteAllocation(int allocationId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Get room ID before deletion
                            SqlCommand getRoomCmd = new SqlCommand("SELECT RoomID FROM RoomAllocation WHERE AllocationID = @AllocationID", conn, transaction);
                            getRoomCmd.Parameters.AddWithValue("@AllocationID", allocationId);
                            int roomId = (int)getRoomCmd.ExecuteScalar();

                            // Delete allocation
                            SqlCommand cmd = new SqlCommand("DELETE FROM RoomAllocation WHERE AllocationID = @AllocationID", conn, transaction);
                            cmd.Parameters.AddWithValue("@AllocationID", allocationId);
                            cmd.ExecuteNonQuery();

                            // Update room status
                            UpdateRoomStatus(conn, roomId);

                            transaction.Commit();
                            ShowMessage("✓ Allocation deleted successfully!", true);
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }

                RefreshAllData();
                SelectedAllocationId = 0;
                SelectedStudentId = 0;
                SelectedRoomId = 0;
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error deleting allocation: " + ex.Message, false);
            }
        }

        private void LoadAllocationToForm(int allocationId)
        {
            try
            {
                string query = @"
                    SELECT AllocationID, StudentID, RoomID, Student_Name, RoomNumber, AllocationDate, Status, Remarks
                    FROM RoomAllocation WHERE AllocationID = @AllocationID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@AllocationID", allocationId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        SelectedAllocationId = allocationId;
                        SelectedStudentId = Convert.ToInt32(reader["StudentID"]);
                        SelectedRoomId = Convert.ToInt32(reader["RoomID"]);

                        txtAllocationID.Text = reader["AllocationID"].ToString();
                        txtAllocationDate.Text = Convert.ToDateTime(reader["AllocationDate"]).ToString("yyyy-MM-dd");
                        txtRemarks.Text = reader["Remarks"]?.ToString() ?? "";

                        LoadAllStudents();
                        ddlStudent.ClearSelection();
                        foreach (ListItem item in ddlStudent.Items)
                        {
                            if (item.Value == SelectedStudentId.ToString())
                            {
                                item.Selected = true;
                                break;
                            }
                        }

                        LoadAllRooms();
                        ddlRoom.ClearSelection();
                        foreach (ListItem item in ddlRoom.Items)
                        {
                            if (item.Value == SelectedRoomId.ToString())
                            {
                                item.Selected = true;
                                break;
                            }
                        }

                        lblFormTitle.Text = "Update/Release/Delete Allocation";
                        allocationForm.Style["display"] = "block";
                        ShowMessage($"✓ Data loaded! Allocation ID: {SelectedAllocationId}", true);
                    }
                    else
                    {
                        ShowMessage("✗ Allocation not found!", false);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error loading allocation: " + ex.Message, false);
            }
        }

        private void ClearForm()
        {
            txtAllocationID.Text = "";
            ddlStudent.ClearSelection();
            if (ddlStudent.Items.Count > 0)
                ddlStudent.SelectedIndex = 0;
            ddlRoom.ClearSelection();
            if (ddlRoom.Items.Count > 0)
                ddlRoom.SelectedIndex = 0;
            txtAllocationDate.Text = DateTime.Now.ToString("yyyy-MM-dd");
            txtRemarks.Text = "";
            LoadNextAllocationID();
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            string script = $"showMessage('{message.Replace("'", "\\'")}', {isSuccess.ToString().ToLower()});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", script, true);
        }

        private void RefreshAllData()
        {
            LoadAllAllocations();
            LoadAllStudents();
            LoadAllRooms();
            UpdateStatistics();
            UpdateRoomTypeStats();
            FilterData();
            ClearForm();
            allocationForm.Style["display"] = "none";
            LoadNextAllocationID();
        }

        // ==================== EVENT HANDLERS ====================

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
                LoadAllAllocations();
            else
                FilterData();
        }

        protected void ddlFilterStatus_SelectedIndexChanged(object sender, EventArgs e)
        {
            FilterData();
        }

        protected void btnNewAllocation_Click(object sender, EventArgs e)
        {
            lblFormTitle.Text = "➕ New Room Allocation";
            LoadUnallocatedStudents();
            LoadAvailableRooms();
            ClearForm();
            allocationForm.Style["display"] = "block";
            ShowMessage("✓ Add Mode - Fill the form and click Save", true);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(ddlStudent.SelectedValue)) { ShowMessage("✗ Please select a student!", false); return; }
            if (string.IsNullOrEmpty(ddlRoom.SelectedValue)) { ShowMessage("✗ Please select a room!", false); return; }

            SaveAllocation();
            RefreshAllData();
            allocationForm.Style["display"] = "none";
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (SelectedAllocationId == 0)
            {
                ShowMessage("Please select an allocation first (use Select button from grid).", false);
                return;
            }
            UpdateAllocation();
        }

        protected void btnRelease_Click(object sender, EventArgs e)
        {
            if (SelectedAllocationId == 0)
            {
                ShowMessage("Please select an allocation first (use Select button from grid).", false);
                return;
            }

            // Get student name and room number for confirmation
            string studentName = "";
            string roomNumber = "";

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(
                        "SELECT Student_Name, RoomNumber FROM RoomAllocation WHERE AllocationID = @AllocationID",
                        conn);
                    cmd.Parameters.AddWithValue("@AllocationID", SelectedAllocationId);
                    SqlDataReader reader = cmd.ExecuteReader();
                    if (reader.Read())
                    {
                        studentName = reader["Student_Name"].ToString();
                        roomNumber = reader["RoomNumber"].ToString();
                    }
                    reader.Close();
                    conn.Close();
                }

                string script = $"openReleaseModal('{studentName}', '{roomNumber}');";
                ClientScript.RegisterStartupScript(this.GetType(), "openReleaseModal", script, true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error getting allocation details: " + ex.Message, false);
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (SelectedAllocationId == 0)
            {
                ShowMessage("Please select an allocation first (use Select button from grid).", false);
                return;
            }

            deleteAllocationId = SelectedAllocationId;
            string script = $"if(confirm('Are you sure you want to delete this allocation? This action cannot be undone.')) {{ __doPostBack('{btnConfirmDelete.UniqueID}', '{SelectedAllocationId}'); }}";
            ClientScript.RegisterStartupScript(this.GetType(), "deleteConfirm", script, true);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            allocationForm.Style["display"] = "none";
            ClearForm();
            ShowMessage("Form cancelled", true);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshAllData();
        }

        protected void btnConfirmRelease_Click(object sender, EventArgs e)
        {
            ReleaseRoom();
            ClientScript.RegisterStartupScript(this.GetType(), "closeModal", "closeReleaseModal();", true);
        }

        protected void btnConfirmDelete_Click(object sender, EventArgs e)
        {
            DeleteAllocation(deleteAllocationId);
            RefreshAllData();
        }

        protected void grdAllocations_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int allocationId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "SelectAllocation")
            {
                LoadAllocationToForm(allocationId);
            }
            else if (e.CommandName == "ViewAllocation")
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(@"SELECT RA.AllocationID, RA.Student_Name, RA.RoomNumber, R.RoomType, 
                                RA.AllocationDate, RA.Status, RA.Remarks, RA.ReleaseDate
                                FROM RoomAllocation RA
                                INNER JOIN Rooms R ON RA.RoomID = R.RoomID
                                WHERE RA.AllocationID = @ID", conn);
                    cmd.Parameters.AddWithValue("@ID", allocationId);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string details = "<div style='font-family: Arial; line-height: 1.8;'>" +
                                        "<p><strong>📌 Allocation ID:</strong> " + reader["AllocationID"] + "</p>" +
                                        "<p><strong>👤 Student Name:</strong> " + reader["Student_Name"] + "</p>" +
                                        "<p><strong>🚪 Room Number:</strong> " + reader["RoomNumber"] + "</p>" +
                                        "<p><strong>🏷️ Room Type:</strong> " + reader["RoomType"] + "</p>" +
                                        "<p><strong>📅 Allocation Date:</strong> " + Convert.ToDateTime(reader["AllocationDate"]).ToString("dd/MM/yyyy") + "</p>" +
                                        "<p><strong>📊 Status:</strong> <span style='font-weight:bold;color:" +
                                        (reader["Status"].ToString() == "Active" ? "green" : (reader["Status"].ToString() == "Released" ? "red" : "orange")) + "'>" +
                                        reader["Status"] + "</span></p>" +
                                        "<p><strong>💬 Remarks:</strong> " + (string.IsNullOrEmpty(reader["Remarks"]?.ToString()) ? "N/A" : reader["Remarks"]) + "</p>" +
                                        "<p><strong>📅 Release Date:</strong> " + (reader["ReleaseDate"] == DBNull.Value ? "N/A" : Convert.ToDateTime(reader["ReleaseDate"]).ToString("dd/MM/yyyy")) + "</p></div>";

                        ClientScript.RegisterStartupScript(this.GetType(), "openViewModal", $"openViewModal(`{details.Replace("'", "\\'")}`);", true);
                    }
                    reader.Close();
                    conn.Close();
                }
            }
        }

        protected void grdAllocations_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["style"] = "cursor:pointer";
            }
        }

        protected void grdAllocations_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}