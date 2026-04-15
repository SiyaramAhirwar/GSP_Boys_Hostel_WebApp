using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GSP_ManageApp
{
    public partial class StudentDashboard : System.Web.UI.Page
    {
        private string connectionString;
        private string studentId = "";
        private string studentName = "";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["UserName"] == null || Session["UserRole"] == null)
            {
                Response.Redirect("Login.aspx");
                return;
            }

            connectionString = ConfigurationManager.ConnectionStrings["GSPDatabaseConnection1"].ConnectionString;

            if (!IsPostBack)
            {
                GetStudentInfo();
                LoadStudentStats();
                LoadCharts();
                LoadStudentComplaints();
            }
        }

        // ==================== GET STUDENT INFO ====================
        private void GetStudentInfo()
        {
            try
            {
                string username = Session["UserName"].ToString();
                System.Diagnostics.Debug.WriteLine($"Looking for student with name: {username}");

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Search by Student_Name
                    SqlCommand cmd = new SqlCommand("SELECT StudentID, Student_Name FROM TotalStudents WHERE Student_Name = @Username", conn);
                    cmd.Parameters.AddWithValue("@Username", username);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        studentId = reader["StudentID"].ToString();
                        studentName = reader["Student_Name"].ToString();
                        System.Diagnostics.Debug.WriteLine($"Found student - ID: {studentId}, Name: {studentName}");
                    }
                    else
                    {
                        reader.Close();
                        // If not found, take first student (for testing)
                        SqlCommand cmd2 = new SqlCommand("SELECT TOP 1 StudentID, Student_Name FROM TotalStudents", conn);
                        reader = cmd2.ExecuteReader();
                        if (reader.Read())
                        {
                            studentId = reader["StudentID"].ToString();
                            studentName = reader["Student_Name"].ToString();
                            System.Diagnostics.Debug.WriteLine($"Using first student - ID: {studentId}, Name: {studentName}");
                        }
                    }
                    reader.Close();
                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error getting student info: " + ex.Message);
            }
        }

        // ==================== LOAD STATISTICS CARDS ====================
        private void LoadStudentStats()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 1. Total Students
                    SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM TotalStudents WHERE IsActive = 1", conn);
                    lblTotalStudents.Text = cmd1.ExecuteScalar().ToString();

                    // 2. Total Rooms
                    SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE IsActive = 1", conn);
                    lblTotalRooms.Text = cmd2.ExecuteScalar().ToString();

                    // 3. Available Rooms
                    SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Available' AND IsActive = 1", conn);
                    lblAvailableRooms.Text = cmd3.ExecuteScalar().ToString();

                    // 4. My Pending Complaints
                    if (!string.IsNullOrEmpty(studentId))
                    {
                        SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM Complaint WHERE StudentID = @StudentID AND Status = 'Pending' AND IsActive = 1", conn);
                        cmd4.Parameters.AddWithValue("@StudentID", studentId);
                        int pendingCount = (int)cmd4.ExecuteScalar();
                        lblPendingComplaints.Text = pendingCount.ToString();
                        System.Diagnostics.Debug.WriteLine($"Pending complaints for student {studentId}: {pendingCount}");
                    }
                    else
                    {
                        lblPendingComplaints.Text = "0";
                        System.Diagnostics.Debug.WriteLine("No student ID found");
                    }

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading stats: " + ex.Message);
                lblPendingComplaints.Text = "0";
            }
        }

        // ==================== LOAD CHARTS ====================
        private void LoadCharts()
        {
            try
            {
                System.Diagnostics.Debug.WriteLine("========== LOAD CHARTS STARTED ==========");

                string allocationLabels = "";
                string allocationValues = "";
                string roomLabels = "";
                string roomValues = "";
                string availableLabels = "";
                string availableValues = "";
                string complaintLabels = "";
                string complaintValues = "";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    System.Diagnostics.Debug.WriteLine("Database connection opened");

                    // ========== 1. ROOM ALLOCATION STATUS ==========
                    string allocQuery = @"
                        SELECT 
                            CASE 
                                WHEN EXISTS (SELECT 1 FROM RoomAllocation WHERE StudentID = @StudentID AND Status = 'Active') 
                                THEN 'Allocated'
                                ELSE 'Not Allocated'
                            END as Status,
                            1 as Count";

                    SqlCommand cmdAlloc = new SqlCommand(allocQuery, conn);
                    cmdAlloc.Parameters.AddWithValue("@StudentID", studentId);
                    SqlDataReader dr = cmdAlloc.ExecuteReader();

                    while (dr.Read())
                    {
                        string status = dr["Status"].ToString();
                        string count = dr["Count"].ToString();
                        allocationLabels += (allocationLabels == "" ? "" : ",") + status;
                        allocationValues += (allocationValues == "" ? "" : ",") + count;
                    }
                    dr.Close();

                    if (string.IsNullOrEmpty(allocationLabels))
                    {
                        allocationLabels = "Not Allocated";
                        allocationValues = "1";
                    }

                    // ========== 2. ROOM STATUS DISTRIBUTION ==========
                    string roomQuery = "SELECT Status, COUNT(*) AS Count FROM Rooms WHERE IsActive = 1 GROUP BY Status";
                    SqlCommand cmdRoom = new SqlCommand(roomQuery, conn);
                    dr = cmdRoom.ExecuteReader();

                    while (dr.Read())
                    {
                        string status = dr["Status"].ToString();
                        string count = dr["Count"].ToString();
                        roomLabels += (roomLabels == "" ? "" : ",") + status;
                        roomValues += (roomValues == "" ? "" : ",") + count;
                    }
                    dr.Close();

                    if (string.IsNullOrEmpty(roomLabels))
                    {
                        roomLabels = "Available,Occupied,Maintenance";
                        roomValues = "0,0,0";
                    }

                    // ========== 3. AVAILABLE ROOMS BY TYPE ==========
                    string availableQuery = "SELECT RoomType, COUNT(*) AS Count FROM Rooms WHERE Status = 'Available' AND IsActive = 1 GROUP BY RoomType";
                    SqlCommand cmdAvailable = new SqlCommand(availableQuery, conn);
                    dr = cmdAvailable.ExecuteReader();

                    while (dr.Read())
                    {
                        string roomType = dr["RoomType"].ToString();
                        string count = dr["Count"].ToString();
                        availableLabels += (availableLabels == "" ? "" : ",") + roomType;
                        availableValues += (availableValues == "" ? "" : ",") + count;
                    }
                    dr.Close();

                    if (string.IsNullOrEmpty(availableLabels))
                    {
                        availableLabels = "No Available Rooms";
                        availableValues = "0";
                    }

                    // ========== 4. COMPLAINTS STATUS ==========
                    if (!string.IsNullOrEmpty(studentId))
                    {
                        string complaintQuery = @"
                            SELECT Status, COUNT(*) AS Count 
                            FROM Complaint 
                            WHERE StudentID = @StudentID AND IsActive = 1
                            GROUP BY Status";

                        SqlCommand cmdComplaint = new SqlCommand(complaintQuery, conn);
                        cmdComplaint.Parameters.AddWithValue("@StudentID", studentId);
                        dr = cmdComplaint.ExecuteReader();

                        while (dr.Read())
                        {
                            string status = dr["Status"].ToString();
                            string count = dr["Count"].ToString();
                            complaintLabels += (complaintLabels == "" ? "" : ",") + status;
                            complaintValues += (complaintValues == "" ? "" : ",") + count;
                        }
                        dr.Close();
                    }

                    if (string.IsNullOrEmpty(complaintLabels))
                    {
                        complaintLabels = "No Complaints";
                        complaintValues = "0";
                    }

                    conn.Close();
                }

                System.Diagnostics.Debug.WriteLine($"Complaint Labels: {complaintLabels}");
                System.Diagnostics.Debug.WriteLine($"Complaint Values: {complaintValues}");

                // Pass data to JavaScript
                string script = $@"
                    try {{
                        window.chartData = {{
                            allocation: {{ labels: '{allocationLabels}'.split(','), values: '{allocationValues}'.split(',').map(Number) }},
                            roomStatus: {{ labels: '{roomLabels}'.split(','), values: '{roomValues}'.split(',').map(Number) }},
                            availableRooms: {{ labels: '{availableLabels}'.split(','), values: '{availableValues}'.split(',').map(Number) }},
                            complaints: {{ labels: '{complaintLabels}'.split(','), values: '{complaintValues}'.split(',').map(Number) }}
                        }};
                        
                        if (typeof loadCharts === 'function') {{
                            loadCharts();
                        }}
                    }} catch(e) {{
                        console.log('Error:', e.message);
                    }}
                ";

                ClientScript.RegisterStartupScript(this.GetType(), "loadCharts", script, true);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading charts: " + ex.Message);
            }
        }

        // ==================== LOAD STUDENT COMPLAINTS TABLE ====================
        private void LoadStudentComplaints()
        {
            try
            {
                if (string.IsNullOrEmpty(studentId))
                {
                    grdRecentStudents.EmptyDataText = "No complaints found";
                    grdRecentStudents.DataBind();
                    return;
                }

                string query = @"SELECT ComplaintID, ComplaintType, Description, ComplaintDate, Status 
                                FROM Complaint 
                                WHERE StudentID = @StudentID AND IsActive = 1
                                ORDER BY ComplaintDate DESC";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@StudentID", studentId);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grdRecentStudents.DataSource = dt;
                    grdRecentStudents.DataBind();

                    System.Diagnostics.Debug.WriteLine($"Loaded {dt.Rows.Count} complaints for student {studentId}");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error loading complaints: " + ex.Message);
                grdRecentStudents.EmptyDataText = "Error loading complaints";
                grdRecentStudents.DataBind();
            }
        }

        // ==================== REFRESH BUTTON ====================
        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            GetStudentInfo();
            LoadStudentStats();
            LoadCharts();
            LoadStudentComplaints();

            string script = "alert('Dashboard refreshed successfully!');";
            ClientScript.RegisterStartupScript(this.GetType(), "refresh", script, true);
        }
    }
}