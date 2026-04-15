using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GSP_ManageApp
{
    public partial class Reports : System.Web.UI.Page
    {
        private string connectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            connectionString = ConfigurationManager.ConnectionStrings["GSPDatabaseConnection1"].ConnectionString;

            if (!IsPostBack)
            {
                // Set default dates
                txtFromDate.Text = DateTime.Now.AddMonths(-1).ToString("yyyy-MM-dd");
                txtToDate.Text = DateTime.Now.ToString("yyyy-MM-dd");

                // Load statistics
                LoadStatistics();

                // Load default report
                LoadStudentReport();
                lblReportTitle.Text = "Student Details Report";
            }
        }

        // ==================== STATISTICS ====================
        private void LoadStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM TotalStudents", conn);
                    lblTotalStudents.Text = cmd1.ExecuteScalar().ToString();

                    SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Warden", conn);
                    lblTotalWardens.Text = cmd2.ExecuteScalar().ToString();

                    SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Rooms", conn);
                    lblTotalRooms.Text = cmd3.ExecuteScalar().ToString();

                    SqlCommand cmd4 = new SqlCommand("SELECT COUNT(*) FROM RoomAllocation", conn);
                    lblTotalAllocations.Text = cmd4.ExecuteScalar().ToString();

                    SqlCommand cmd5 = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Available'", conn);
                    lblAvailableRooms.Text = cmd5.ExecuteScalar().ToString();

                    SqlCommand cmd6 = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Occupied'", conn);
                    lblOccupiedRooms.Text = cmd6.ExecuteScalar().ToString();

                    SqlCommand cmd7 = new SqlCommand("SELECT COUNT(*) FROM Complaint WHERE IsActive = 1", conn);
                    lblTotalComplaints.Text = cmd7.ExecuteScalar().ToString();

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading statistics: " + ex.Message, false);
            }
        }

        // ==================== REPORT LOADERS ====================
        private void LoadStudentReport()
        {
            string query = @"SELECT 
                                StudentID, 
                                Student_Name AS StudentName,
                                [Father's_Name] AS FatherName,
                                [Mother's_Name] AS MotherName,
                                Mobile_Number AS Mobile,
                                Email,
                                Course,
                                Batch,
                                Address,
                                Status
                            FROM TotalStudents 
                            ORDER BY StudentID";

            DataTable dt = GetData(query);
            grdReport.DataSource = dt;
            grdReport.DataBind();
        }

        private void LoadAllocationReport()
        {
            string query = @"SELECT 
                                ra.AllocationID, 
                                s.Student_Name AS StudentName,
                                r.RoomNumber, 
                                CONVERT(VARCHAR, ra.AllocationDate, 105) AS AllocationDate,
                                ISNULL(CONVERT(VARCHAR, ra.EndDate, 105), '') AS EndDate,
                                ra.Status
                            FROM RoomAllocation ra
                            INNER JOIN TotalStudents s ON ra.StudentID = s.StudentID
                            INNER JOIN Rooms r ON ra.RoomID = r.RoomID
                            WHERE ra.AllocationDate BETWEEN @FromDate AND @ToDate
                            ORDER BY ra.AllocationDate DESC";

            SqlParameter[] parameters = {
                new SqlParameter("@FromDate", Convert.ToDateTime(txtFromDate.Text).Date),
                new SqlParameter("@ToDate", Convert.ToDateTime(txtToDate.Text).Date.AddDays(1).AddSeconds(-1))
            };

            DataTable dt = GetData(query, parameters);
            grdReport.DataSource = dt;
            grdReport.DataBind();
        }

        private void LoadRoomStatusReport()
        {
            string query = @"SELECT 
                                RoomNumber, 
                                RoomType, 
                                Capacity, 
                                Status
                            FROM Rooms
                            ORDER BY RoomNumber";

            DataTable dt = GetData(query);
            grdReport.DataSource = dt;
            grdReport.DataBind();
        }

        private void LoadWardenReport()
        {
            string query = @"SELECT 
                                WardenID, 
                                Warden_Name AS WardenName,
                                Mobile_Number AS Mobile,
                                Email, 
                                Username, 
                                Role
                            FROM Warden 
                            ORDER BY WardenID";

            DataTable dt = GetData(query);
            grdReport.DataSource = dt;
            grdReport.DataBind();
        }

        private void LoadVacantRoomsReport()
        {
            string query = @"SELECT 
                                RoomNumber, 
                                RoomType, 
                                Capacity
                            FROM Rooms
                            WHERE Status = 'Available'
                            ORDER BY RoomNumber";

            DataTable dt = GetData(query);
            grdReport.DataSource = dt;
            grdReport.DataBind();
        }

        private void LoadStudentByRoomReport()
        {
            string query = @"SELECT 
                                r.RoomNumber, 
                                r.RoomType, 
                                r.Capacity,
                                s.Student_Name AS StudentName,
                                s.Mobile_Number AS Mobile,
                                s.Course,
                                s.Batch,
                                CONVERT(VARCHAR, ra.AllocationDate, 105) AS AllocationDate
                            FROM Rooms r
                            INNER JOIN RoomAllocation ra ON r.RoomID = ra.RoomID
                            INNER JOIN TotalStudents s ON ra.StudentID = s.StudentID
                            WHERE ra.Status = 'Active'
                            ORDER BY r.RoomNumber";

            DataTable dt = GetData(query);
            grdReport.DataSource = dt;
            grdReport.DataBind();
        }

        private void LoadComplaintsReport()
        {
            string query = @"SELECT 
                                c.ComplaintID, 
                                s.Student_Name AS StudentName,
                                CONVERT(VARCHAR, c.ComplaintDate, 105) AS ComplaintDate,
                                c.Description AS ComplaintText,
                                c.Priority,
                                c.Status,
                                ISNULL(c.ResolutionRemarks, '') AS ResolutionRemarks
                            FROM Complaint c
                            INNER JOIN TotalStudents s ON c.StudentID = s.StudentID
                            WHERE c.ComplaintDate BETWEEN @FromDate AND @ToDate
                            AND c.IsActive = 1
                            ORDER BY c.ComplaintDate DESC";

            SqlParameter[] parameters = {
                new SqlParameter("@FromDate", Convert.ToDateTime(txtFromDate.Text).Date),
                new SqlParameter("@ToDate", Convert.ToDateTime(txtToDate.Text).Date.AddDays(1).AddSeconds(-1))
            };

            DataTable dt = GetData(query, parameters);
            grdReport.DataSource = dt;
            grdReport.DataBind();
        }

        // ==================== HELPER METHODS ====================
        private DataTable GetData(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (parameters != null)
                        {
                            cmd.Parameters.AddRange(parameters);
                        }

                        using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Database error: " + ex.Message, false);
            }

            return dt;
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            string script = $"showMessage('{message.Replace("'", "\\'")}', {isSuccess.ToString().ToLower()});";
            ClientScript.RegisterStartupScript(this.GetType(), "msg", script, true);
        }

        // ==================== EVENT HANDLERS ====================
        protected void ddlReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            int reportType = Convert.ToInt32(ddlReportType.SelectedValue);

            // Enable/disable date filters for reports that need them
            bool enableDates = (reportType == 1 || reportType == 6);
            txtFromDate.Enabled = enableDates;
            txtToDate.Enabled = enableDates;
        }

        protected void btnGenerateReport_Click(object sender, EventArgs e)
        {
            try
            {
                ClientScript.RegisterStartupScript(this.GetType(), "showLoading", "showLoading();", true);

                int reportType = Convert.ToInt32(ddlReportType.SelectedValue);
                string reportTitle = "";

                switch (reportType)
                {
                    case 0:
                        LoadStudentReport();
                        reportTitle = "Student Details Report";
                        break;
                    case 1:
                        LoadAllocationReport();
                        reportTitle = "Room Allocation Report";
                        break;
                    case 2:
                        LoadRoomStatusReport();
                        reportTitle = "Room Status Report";
                        break;
                    case 3:
                        LoadWardenReport();
                        reportTitle = "Warden Details Report";
                        break;
                    case 4:
                        LoadVacantRoomsReport();
                        reportTitle = "Vacant Rooms Report";
                        break;
                    case 5:
                        LoadStudentByRoomReport();
                        reportTitle = "Student by Room Report";
                        break;
                    case 6:
                        LoadComplaintsReport();
                        reportTitle = "Complaints Report";
                        break;
                }

                // Add date range to title if applicable
                if (reportType == 1 || reportType == 6)
                {
                    reportTitle += $" ({txtFromDate.Text} to {txtToDate.Text})";
                }

                lblReportTitle.Text = reportTitle;
                Session["ReportData"] = grdReport.DataSource;
                Session["ReportTitle"] = reportTitle;

                ClientScript.RegisterStartupScript(this.GetType(), "hideLoading", "hideLoading();", true);
                ShowMessage("Report generated successfully!", true);
            }
            catch (Exception ex)
            {
                ClientScript.RegisterStartupScript(this.GetType(), "hideLoading", "hideLoading();", true);
                ShowMessage("Error generating report: " + ex.Message, false);
            }
        }

        protected void btnPrintReport_Click(object sender, EventArgs e)
        {
            if (grdReport.Rows.Count == 0)
            {
                ShowMessage("No data to print. Please generate a report first.", false);
                return;
            }

            ClientScript.RegisterStartupScript(this.GetType(), "openPrintModal", "openPrintModal();", true);
        }

        protected void btnConfirmPrint_Click(object sender, EventArgs e)
        {
            try
            {
                string reportTitle = lblReportTitle.Text;
                string html = GeneratePrintHTML(reportTitle);

                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "application/octet-stream";
                Response.AddHeader("Content-Disposition", "attachment;filename=Report.html");
                Response.Charset = "UTF-8";
                Response.Write(html);
                Response.Flush();
                Response.End();

                ClientScript.RegisterStartupScript(this.GetType(), "closeModal", "closePrintModal();", true);
            }
            catch (Exception ex)
            {
                ShowMessage("Error printing: " + ex.Message, false);
            }
        }

        private string GeneratePrintHTML(string reportTitle)
        {
            System.Text.StringBuilder sb = new System.Text.StringBuilder();

            sb.AppendLine("<!DOCTYPE html>");
            sb.AppendLine("<html>");
            sb.AppendLine("<head>");
            sb.AppendLine("<title>" + reportTitle + "</title>");
            sb.AppendLine("<style>");
            sb.AppendLine("body { font-family: Arial, sans-serif; margin: 20px; }");
            sb.AppendLine("h1 { color: #2c3e50; text-align: center; margin-bottom: 20px; }");
            sb.AppendLine(".date { text-align: right; color: #7f8c8d; margin-bottom: 20px; }");
            sb.AppendLine("table { width: 100%; border-collapse: collapse; margin-top: 20px; }");
            sb.AppendLine("th { background: #34495e; color: white; padding: 10px; text-align: left; }");
            sb.AppendLine("td { padding: 8px; border-bottom: 1px solid #ddd; }");
            sb.AppendLine("tr:hover { background: #f5f5f5; }");
            sb.AppendLine("</style>");
            sb.AppendLine("</head>");
            sb.AppendLine("<body>");
            sb.AppendLine($"<h1>{reportTitle}</h1>");
            sb.AppendLine($"<div class='date'>Generated: {DateTime.Now:dd/MM/yyyy hh:mm:ss tt}</div>");

            sb.AppendLine("<table>");
            sb.AppendLine("<thead><tr>");

            // Add headers
            foreach (DataControlField column in grdReport.Columns)
            {
                sb.AppendLine($"<th>{column.HeaderText}</th>");
            }
            sb.AppendLine("</tr></thead><tbody>");

            // Add rows
            foreach (GridViewRow row in grdReport.Rows)
            {
                sb.AppendLine("<tr>");
                foreach (DataControlFieldCell cell in row.Cells)
                {
                    sb.AppendLine($"<td>{HttpUtility.HtmlEncode(cell.Text)}</td>");
                }
                sb.AppendLine("</tr>");
            }

            sb.AppendLine("</tbody></table>");
            sb.AppendLine($"<div style='margin-top: 30px; text-align: center; color: #7f8c8d;'>");
            sb.AppendLine($"<p>Generated by SSRGSP Hostel Management System</p>");
            sb.AppendLine($"</div>");
            sb.AppendLine("</body></html>");

            return sb.ToString();
        }

        protected void btnExportExcel_Click(object sender, EventArgs e)
        {
            if (grdReport.Rows.Count == 0)
            {
                ShowMessage("No data to export. Please generate a report first.", false);
                return;
            }

            try
            {
                string reportTitle = lblReportTitle.Text;
                string fileName = $"Report_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                System.Text.StringBuilder sb = new System.Text.StringBuilder();

                // Headers
                for (int i = 0; i < grdReport.Columns.Count; i++)
                {
                    sb.Append(grdReport.Columns[i].HeaderText);
                    if (i < grdReport.Columns.Count - 1)
                        sb.Append(",");
                }
                sb.AppendLine();

                // Data
                foreach (GridViewRow row in grdReport.Rows)
                {
                    for (int i = 0; i < row.Cells.Count; i++)
                    {
                        string value = HttpUtility.HtmlDecode(row.Cells[i].Text).Replace(",", ";");
                        sb.Append(value);
                        if (i < row.Cells.Count - 1)
                            sb.Append(",");
                    }
                    sb.AppendLine();
                }

                Response.Clear();
                Response.Buffer = true;
                Response.ContentType = "text/csv";
                Response.AddHeader("Content-Disposition", $"attachment;filename={fileName}");
                Response.Charset = "UTF-8";
                Response.Write(sb.ToString());
                Response.Flush();
                Response.End();
            }
            catch (Exception ex)
            {
                ShowMessage("Error exporting: " + ex.Message, false);
            }
        }

        protected void grdReport_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                // Alternate row color is handled by CSS
                if (e.Row.RowIndex % 2 == 0)
                {
                    e.Row.Attributes["class"] = "alternate";
                }
            }
        }
    }
}