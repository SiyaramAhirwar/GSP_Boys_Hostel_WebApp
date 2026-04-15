using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GSP_ManageApp
{
    public partial class RoomManagement : System.Web.UI.Page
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
                LoadAllRooms();
                UpdateStatistics();
                LoadNextRoomID();
                roomFormPanel.Style["display"] = "none";
            }
        }

        private void LoadNextRoomID()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(RoomID), 0) + 1 FROM [dbo].[Rooms]", conn);
                    int nextId = Convert.ToInt32(cmd.ExecuteScalar());
                    txtRoomID.Text = nextId.ToString();
                    conn.Close();
                }
            }
            catch
            {
                txtRoomID.Text = "Auto";
            }
        }

        private void LoadAllRooms()
        {
            try
            {
                string query = @"SELECT RoomID, RoomNumber, RoomType, Capacity, Status, 
                                ISNULL(Description, '') AS Description 
                                FROM Rooms 
                                ORDER BY RoomNumber";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grdRooms.DataSource = dt;
                    grdRooms.DataBind();
                    lblRecordCount.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error loading rooms: " + ex.Message, false);
                lblRecordCount.Text = "0";
            }
        }

        private void SearchRooms(string searchTerm)
        {
            try
            {
                string query = @"SELECT RoomID, RoomNumber, RoomType, Capacity, Status, 
                                ISNULL(Description, '') AS Description 
                                FROM Rooms 
                                WHERE RoomNumber LIKE @search 
                                   OR RoomType LIKE @search 
                                   OR Status LIKE @search 
                                   OR Description LIKE @search
                                ORDER BY RoomNumber";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    grdRooms.DataSource = dt;
                    grdRooms.DataBind();
                    lblRecordCount.Text = dt.Rows.Count.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("Error searching: " + ex.Message, false);
            }
        }

        private void UpdateStatistics()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    SqlCommand cmdTotal = new SqlCommand("SELECT COUNT(*) FROM Rooms", conn);
                    lblTotalRooms.Text = cmdTotal.ExecuteScalar().ToString();

                    SqlCommand cmdAvailable = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Available'", conn);
                    lblAvailableRooms.Text = cmdAvailable.ExecuteScalar().ToString();

                    SqlCommand cmdOccupied = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Occupied'", conn);
                    lblOccupiedRooms.Text = cmdOccupied.ExecuteScalar().ToString();

                    SqlCommand cmdMaintenance = new SqlCommand("SELECT COUNT(*) FROM Rooms WHERE Status = 'Maintenance'", conn);
                    lblMaintenanceRooms.Text = cmdMaintenance.ExecuteScalar().ToString();

                    conn.Close();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error updating stats: " + ex.Message);
            }
        }

        private void AddRoom()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO Rooms (RoomNumber, RoomType, Capacity, Status, Description) 
                                    VALUES (@RoomNumber, @RoomType, @Capacity, @Status, @Description)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@RoomType", ddlRoomType.SelectedValue);
                        cmd.Parameters.AddWithValue("@Capacity", Convert.ToInt32(txtCapacity.Text));
                        cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
                        cmd.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(txtDescription.Text) ? DBNull.Value : (object)txtDescription.Text.Trim());

                        cmd.ExecuteNonQuery();
                        ShowMessage("✓ Room added successfully!", true);
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                    ShowMessage("✗ Room number already exists! Please use a different room number.", false);
                else
                    ShowMessage("✗ Database error: " + ex.Message, false);
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error: " + ex.Message, false);
            }
        }

        private void UpdateRoom()
        {
            // Get selected ID from ViewState
            int selectedId = 0;
            if (ViewState["SelectedRoomId"] != null)
            {
                selectedId = (int)ViewState["SelectedRoomId"];
            }

            if (selectedId == 0)
            {
                ShowMessage("Please select a room first using Select button from grid!", false);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Rooms 
                                    SET RoomNumber = @RoomNumber, 
                                        RoomType = @RoomType, 
                                        Capacity = @Capacity, 
                                        Status = @Status, 
                                        Description = @Description
                                    WHERE RoomID = @RoomID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@RoomID", selectedId);
                        cmd.Parameters.AddWithValue("@RoomNumber", txtRoomNumber.Text.Trim());
                        cmd.Parameters.AddWithValue("@RoomType", ddlRoomType.SelectedValue);
                        cmd.Parameters.AddWithValue("@Capacity", Convert.ToInt32(txtCapacity.Text));
                        cmd.Parameters.AddWithValue("@Status", ddlStatus.SelectedValue);
                        cmd.Parameters.AddWithValue("@Description", string.IsNullOrEmpty(txtDescription.Text) ? DBNull.Value : (object)txtDescription.Text.Trim());

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            ShowMessage("✓ Room updated successfully!", true);
                        }
                        else
                        {
                            ShowMessage("✗ Room not found!", false);
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                    ShowMessage("✗ Room number already exists! Please use a different room number.", false);
                else
                    ShowMessage("✗ Database error: " + ex.Message, false);
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error: " + ex.Message, false);
            }
        }

        private int GetAllocationCount(int roomId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM RoomAllocation WHERE RoomID = @RoomID AND Status = 'Active'", conn);
                    cmd.Parameters.AddWithValue("@RoomID", roomId);
                    return (int)cmd.ExecuteScalar();
                }
            }
            catch
            {
                return 0;
            }
        }

        private void DeleteRoom(int roomId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction trans = conn.BeginTransaction())
                    {
                        try
                        {
                            // First delete allocations for this room
                            SqlCommand cmdAlloc = new SqlCommand("DELETE FROM RoomAllocation WHERE RoomID = @RoomID", conn, trans);
                            cmdAlloc.Parameters.AddWithValue("@RoomID", roomId);
                            cmdAlloc.ExecuteNonQuery();

                            // Delete room
                            SqlCommand cmdRoom = new SqlCommand("DELETE FROM Rooms WHERE RoomID = @RoomID", conn, trans);
                            cmdRoom.Parameters.AddWithValue("@RoomID", roomId);
                            int rows = cmdRoom.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                trans.Commit();
                                ShowMessage("✓ Room deleted successfully!", true);
                            }
                            else
                            {
                                trans.Rollback();
                                ShowMessage("✗ Room not found!", false);
                            }
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            throw ex;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error deleting room: " + ex.Message, false);
            }
        }

        private void LoadRoomToForm(int roomId)
        {
            try
            {
                string query = @"SELECT RoomID, RoomNumber, RoomType, Capacity, Status, 
                                ISNULL(Description, '') AS Description 
                                FROM Rooms WHERE RoomID = @RoomID";

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@RoomID", roomId);
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        // Store selected ID in ViewState
                        ViewState["SelectedRoomId"] = roomId;

                        txtRoomID.Text = reader["RoomID"].ToString();
                        txtRoomNumber.Text = reader["RoomNumber"].ToString();
                        ddlRoomType.SelectedValue = reader["RoomType"].ToString();
                        txtCapacity.Text = reader["Capacity"].ToString();
                        ddlStatus.SelectedValue = reader["Status"].ToString();
                        txtDescription.Text = reader["Description"].ToString();

                        lblFormTitle.Text = "Update/Delete Room";
                        roomFormPanel.Style["display"] = "block";
                        ShowMessage($"✓ Data loaded! Room: {txtRoomNumber.Text}", true);
                    }
                    else
                    {
                        ShowMessage("✗ Room not found!", false);
                    }
                    reader.Close();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("✗ Error loading room: " + ex.Message, false);
            }
        }

        private void ClearForm()
        {
            txtRoomID.Text = "";
            txtRoomNumber.Text = "";
            ddlRoomType.SelectedIndex = 0;
            txtCapacity.Text = "1";
            ddlStatus.SelectedIndex = 0;
            txtDescription.Text = "";
            LoadNextRoomID();
        }

        private void ResetRoomForm()
        {
            ClearForm();
            lblFormTitle.Text = "Add New Room";
            ViewState["SelectedRoomId"] = null;
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text))
            {
                ShowMessage("Please enter room number.", false);
                return false;
            }
            if (ddlRoomType.SelectedIndex == 0)
            {
                ShowMessage("Please select room type.", false);
                return false;
            }
            if (ddlStatus.SelectedIndex == 0)
            {
                ShowMessage("Please select status.", false);
                return false;
            }
            int capacity;
            if (!int.TryParse(txtCapacity.Text, out capacity) || capacity < 1 || capacity > 10)
            {
                ShowMessage("Capacity must be between 1 and 10.", false);
                return false;
            }
            return true;
        }

        private void ShowMessage(string message, bool isSuccess)
        {
            string script = $"showMessage('{message.Replace("'", "\\'")}', {isSuccess.ToString().ToLower()});";
            ScriptManager.RegisterStartupScript(this, this.GetType(), "msg", script, true);
        }

        private void RestoreSection()
        {
            // Keep current section visible - no action needed as we're staying on same page
        }

        // ==================== EVENT HANDLERS ====================

        protected void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string searchTerm = txtSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
                LoadAllRooms();
            else
                SearchRooms(searchTerm);
        }

        protected void btnAddRoom_Click(object sender, EventArgs e)
        {
            ResetRoomForm();
            roomFormPanel.Style["display"] = "block";
            ShowMessage("✓ Add Mode - Fill the form and click Save", true);
        }

        protected void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllRooms();
            UpdateStatistics();
            ResetRoomForm();
            roomFormPanel.Style["display"] = "none";
            ShowMessage("✓ Data refreshed!", true);
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            AddRoom();
            LoadAllRooms();
            UpdateStatistics();
            ResetRoomForm();
            roomFormPanel.Style["display"] = "none";
            LoadNextRoomID();
        }

        protected void btnUpdateRoom_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;
            UpdateRoom();
            LoadAllRooms();
            UpdateStatistics();
            ResetRoomForm();
            roomFormPanel.Style["display"] = "none";
            LoadNextRoomID();
        }

        protected void btnDeleteRoom_Click(object sender, EventArgs e)
        {
            // Get selected ID from ViewState
            int selectedId = 0;
            if (ViewState["SelectedRoomId"] != null)
            {
                selectedId = (int)ViewState["SelectedRoomId"];
            }

            if (selectedId == 0)
            {
                ShowMessage("Please select a room first using Select button from grid!", false);
                return;
            }

            ViewState["DeleteRoomId"] = selectedId;
            string roomNumber = txtRoomNumber.Text;
            int allocationCount = GetAllocationCount(selectedId);

            string script = $"openDeleteModal('{roomNumber}', {allocationCount})";
            ClientScript.RegisterStartupScript(this.GetType(), "openModal", script, true);
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            ResetRoomForm();
            roomFormPanel.Style["display"] = "none";
            ShowMessage("Form cancelled", true);
        }

        protected void btnConfirmDelete_Click(object sender, EventArgs e)
        {
            int deleteId = 0;
            if (ViewState["DeleteRoomId"] != null)
            {
                deleteId = (int)ViewState["DeleteRoomId"];
            }

            if (deleteId > 0)
            {
                DeleteRoom(deleteId);
                LoadAllRooms();
                UpdateStatistics();
                ResetRoomForm();
                roomFormPanel.Style["display"] = "none";
                LoadNextRoomID();
                ViewState["DeleteRoomId"] = null;
            }
            ClientScript.RegisterStartupScript(this.GetType(), "closeModal", "closeModal();", true);
        }

        protected void grdRooms_RowCommand(object sender, GridViewCommandEventArgs e)
        {
            int roomId = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "SelectRoom")
            {
                LoadRoomToForm(roomId);
            }
            else if (e.CommandName == "ViewRoom")
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(@"SELECT RoomID, RoomNumber, RoomType, Capacity, Status, 
                                ISNULL(Description, '') AS Description 
                                FROM Rooms WHERE RoomID = @ID", conn);
                    cmd.Parameters.AddWithValue("@ID", roomId);
                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        string details = "<div style='font-family: Arial; line-height: 1.8;'>" +
                                        "<p><strong>📌 Room ID:</strong> " + reader["RoomID"] + "</p>" +
                                        "<p><strong>🔢 Room Number:</strong> " + reader["RoomNumber"] + "</p>" +
                                        "<p><strong>🏷️ Room Type:</strong> " + reader["RoomType"] + "</p>" +
                                        "<p><strong>👥 Capacity:</strong> " + reader["Capacity"] + "</p>" +
                                        "<p><strong>📊 Status:</strong> <span style='font-weight:bold;color:" +
                                        (reader["Status"].ToString() == "Available" ? "green" : (reader["Status"].ToString() == "Occupied" ? "red" : "orange")) + "'>" +
                                        reader["Status"] + "</span></p>" +
                                        "<p><strong>📝 Description:</strong> " + (string.IsNullOrEmpty(reader["Description"].ToString()) ? "N/A" : reader["Description"]) + "</p></div>";

                        ClientScript.RegisterStartupScript(this.GetType(), "openViewModal", $"openViewModal(`{details.Replace("'", "\\'")}`);", true);
                    }
                    reader.Close();
                    conn.Close();
                }
            }
        }

        protected void grdRooms_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                e.Row.Attributes["style"] = "cursor:pointer";
            }
        }

        protected void grdRooms_SelectedIndexChanged(object sender, EventArgs e) { }
    }
}