<%@ Page Title="Room Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="RoomManagement.aspx.cs" Inherits="GSP_ManageApp.RoomManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <style type="text/css">
        .stats-container {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }
        .stat-card {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-radius: 12px;
            padding: 20px;
            color: white;
            display: flex;
            justify-content: space-between;
            align-items: center;
            transition: transform 0.3s;
        }
        .stat-card:hover { transform: translateY(-5px); }
        .stat-info h3 { font-size: 14px; opacity: 0.9; margin-bottom: 10px; }
        .stat-number { font-size: 32px; font-weight: bold; }
        .stat-icon { font-size: 48px; opacity: 0.8; }
        .card-blue { background: linear-gradient(135deg, #3498db, #2980b9); }
        .card-green { background: linear-gradient(135deg, #2ecc71, #27ae60); }
        .card-yellow { background: linear-gradient(135deg, #f1c40f, #f39c12); }
        .card-red { background: linear-gradient(135deg, #e74c3c, #c0392b); }

        .action-bar {
            background: white;
            padding: 15px 20px;
            margin-bottom: 20px;
            border-radius: 10px;
            display: flex;
            gap: 15px;
            flex-wrap: wrap;
            align-items: center;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }
        .search-box { flex: 1; min-width: 250px; }
        .search-box input { width: 100%; padding: 10px; border: 1px solid #ddd; border-radius: 5px; }

        .btn {
            padding: 10px 20px;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            font-weight: bold;
            transition: 0.3s;
        }
        .btn-primary { background: #2ecc71; color: white; }
        .btn-info { background: #3498db; color: white; }
        .btn-danger { background: #e74c3c; color: white; }
        .btn-secondary { background: #95a5a6; color: white; }
        .btn-warning { background: #f1c40f; color: white; }
        .btn-sm { padding: 5px 10px; font-size: 12px; }
        .btn:hover { transform: translateY(-2px); opacity: 0.9; }

        .room-form-panel {
            background: white;
            margin-bottom: 20px;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            display: none;
        }
        .form-title {
            font-size: 18px;
            font-weight: bold;
            color: #2c3e50;
            margin-bottom: 20px;
            padding-bottom: 10px;
            border-bottom: 2px solid #3498db;
        }
        .form-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
            gap: 20px;
        }
        .form-group { margin-bottom: 15px; }
        .form-group label { display: block; margin-bottom: 5px; font-weight: 500; color: #555; }
        .form-control {
            width: 100%;
            padding: 10px;
            border: 1px solid #ddd;
            border-radius: 5px;
            font-size: 14px;
        }
        .form-control:focus { outline: none; border-color: #3498db; }
        .form-control-readonly { background: #f5f5f5; color: #666; }
        .form-buttons {
            display: flex;
            gap: 10px;
            margin-top: 20px;
            justify-content: center;
        }

        .grid-container {
            background: white;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            overflow-x: auto;
        }
        .grid-title { font-size: 18px; font-weight: bold; color: #2c3e50; margin-bottom: 15px; }
        
        .rooms-grid {
            width: 100%;
            border-collapse: collapse;
        }
        .rooms-grid th {
            background: #34495e;
            color: white;
            padding: 12px;
            text-align: left;
        }
        .rooms-grid td {
            padding: 10px 12px;
            border-bottom: 1px solid #ecf0f1;
        }
        .rooms-grid tr:hover { background: #f8f9fa; cursor: pointer; }
        
        .status-available { color: #2ecc71; font-weight: bold; }
        .status-occupied { color: #e74c3c; font-weight: bold; }
        .status-maintenance { color: #f1c40f; font-weight: bold; }
        .status-reserved { color: #3498db; font-weight: bold; }
        
        .action-link { 
            margin: 0 3px; 
            text-decoration: none; 
            padding: 5px 10px; 
            border-radius: 4px; 
            display: inline-block;
            font-size: 12px;
            cursor: pointer;
        }
        .action-select { background: #9b59b6; color: white; }
        .action-view { background: #2ecc71; color: white; }
        .action-link:hover { opacity: 0.8; }

        .modal {
            display: none;
            position: fixed;
            z-index: 1001;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            background: rgba(0,0,0,0.5);
        }
        .modal-content {
            background: white;
            margin: 10% auto;
            padding: 20px;
            width: 450px;
            border-radius: 10px;
        }
        .modal-header { font-size: 18px; font-weight: bold; margin-bottom: 15px; border-bottom: 1px solid #ddd; padding-bottom: 10px; }
        .modal-body { margin-bottom: 20px; line-height: 1.8; }
        .modal-footer { display: flex; gap: 10px; justify-content: flex-end; margin-top: 20px; }

        @media (max-width: 768px) {
            .action-bar { flex-direction: column; }
            .search-box { width: 100%; }
            .btn { width: 100%; }
            .form-grid { grid-template-columns: 1fr; }
        }
    </style>

    <!-- Statistics Cards -->
    <div class="stats-container">
        <div class="stat-card card-blue">
            <div class="stat-info"><h3>Total Rooms</h3><div class="stat-number"><asp:Label ID="lblTotalRooms" runat="server" Text="0"></asp:Label></div></div>
            <div class="stat-icon">🏠</div>
        </div>
        <div class="stat-card card-green">
            <div class="stat-info"><h3>Available Rooms</h3><div class="stat-number"><asp:Label ID="lblAvailableRooms" runat="server" Text="0"></asp:Label></div></div>
            <div class="stat-icon">✅</div>
        </div>
        <div class="stat-card card-yellow">
            <div class="stat-info"><h3>Occupied Rooms</h3><div class="stat-number"><asp:Label ID="lblOccupiedRooms" runat="server" Text="0"></asp:Label></div></div>
            <div class="stat-icon">👥</div>
        </div>
        <div class="stat-card card-red">
            <div class="stat-info"><h3>Maintenance</h3><div class="stat-number"><asp:Label ID="lblMaintenanceRooms" runat="server" Text="0"></asp:Label></div></div>
            <div class="stat-icon">🔧</div>
        </div>
    </div>

    <!-- Search and Action Bar -->
    <div class="action-bar">
        <div class="search-box">
            <asp:TextBox ID="txtSearch" runat="server" placeholder="🔍 Search by room number, type, status..." CssClass="form-control" AutoPostBack="True" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
        </div>
        <asp:Button ID="btnAddRoom" runat="server" Text="+ Add Room" CssClass="btn btn-primary" OnClick="btnAddRoom_Click" />
        <asp:Button ID="btnRefresh" runat="server" Text="🔄 Refresh" CssClass="btn btn-secondary" OnClick="btnRefresh_Click" />
    </div>

    <!-- Room Form Panel -->
    <div id="roomFormPanel" runat="server" class="room-form-panel">
        <div class="form-title">
            <asp:Label ID="lblFormTitle" runat="server" Text="Add New Room"></asp:Label>
        </div>
        <div class="form-grid">
            <div class="form-group">
                <label>Room ID (Auto)</label>
                <asp:TextBox ID="txtRoomID" runat="server" CssClass="form-control form-control-readonly" ReadOnly="true"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Room Number *</label>
                <asp:TextBox ID="txtRoomNumber" runat="server" CssClass="form-control" placeholder="e.g., 101, A-101"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Room Type *</label>
                <asp:DropDownList ID="ddlRoomType" runat="server" CssClass="form-control">
                    <asp:ListItem Value="">-- Select Room Type --</asp:ListItem>
                    <asp:ListItem>Single</asp:ListItem>
                    <asp:ListItem>Double</asp:ListItem>
                    <asp:ListItem>Triple</asp:ListItem>
                    <asp:ListItem>Dormitory (4 beds)</asp:ListItem>
                    <asp:ListItem>Dormitory (6 beds)</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="form-group">
                <label>Capacity *</label>
                <asp:TextBox ID="txtCapacity" runat="server" CssClass="form-control" TextMode="Number" Text="1"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Status *</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                    <asp:ListItem Value="">-- Select Status --</asp:ListItem>
                    <asp:ListItem>Available</asp:ListItem>
                    <asp:ListItem>Occupied</asp:ListItem>
                    <asp:ListItem>Maintenance</asp:ListItem>
                    <asp:ListItem>Reserved</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="form-group">
                <label>Description</label>
                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" placeholder="Additional details..."></asp:TextBox>
            </div>
        </div>
        <div class="form-buttons">
            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <asp:Button ID="btnUpdateRoom" runat="server" Text="📝 Update" CssClass="btn btn-info" OnClick="btnUpdateRoom_Click" />
            <asp:Button ID="btnDeleteRoom" runat="server" Text="🗑️ Delete" CssClass="btn btn-danger" OnClick="btnDeleteRoom_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="❌ Cancel" CssClass="btn btn-secondary" OnClick="btnCancel_Click" />
        </div>
    </div>

    <!-- Rooms Grid with ONLY Select and View Buttons -->
    <div class="grid-container">
        <div class="grid-title">📋 Rooms List (Total: <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label> records)</div>
        <asp:GridView ID="grdRooms" runat="server" CssClass="rooms-grid" AutoGenerateColumns="False" 
            GridLines="None" DataKeyNames="RoomID" 
            OnRowCommand="grdRooms_RowCommand"
            OnRowDataBound="grdRooms_RowDataBound">
            <Columns>
                <asp:BoundField DataField="RoomID" HeaderText="ID" ItemStyle-Width="50px" />
                <asp:BoundField DataField="RoomNumber" HeaderText="Room Number" ItemStyle-Width="120px" />
                <asp:BoundField DataField="RoomType" HeaderText="Room Type" ItemStyle-Width="150px" />
                <asp:BoundField DataField="Capacity" HeaderText="Capacity" ItemStyle-Width="80px" />
                <asp:TemplateField HeaderText="Status" ItemStyle-Width="100px">
                    <ItemTemplate>
                        <span class='status-<%# Eval("Status").ToString().ToLower() %>'>
                            <%# Eval("Status") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <asp:TemplateField HeaderText="Select" ItemStyle-Width="70px">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkSelect" runat="server" CommandName="SelectRoom" 
                            CommandArgument='<%# Eval("RoomID") %>' CssClass="action-link action-select">📋 Select</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="View" ItemStyle-Width="70px">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkView" runat="server" CommandName="ViewRoom" 
                            CommandArgument='<%# Eval("RoomID") %>' CssClass="action-link action-view">👁️ View</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <!-- Delete Confirmation Modal -->
    <div id="deleteModal" class="modal" style="display:none;">
        <div class="modal-content">
            <div class="modal-header">⚠️ Confirm Delete</div>
            <div class="modal-body">
                <asp:Label ID="lblDeleteMessage" runat="server"></asp:Label>
            </div>
            <div class="modal-footer">
                <asp:Button ID="btnConfirmDelete" runat="server" Text="Yes, Delete" CssClass="btn btn-danger" OnClick="btnConfirmDelete_Click" />
                <button type="button" class="btn btn-secondary" onclick="closeModal()">Cancel</button>
            </div>
        </div>
    </div>

    <!-- View Details Modal -->
    <div id="viewModal" class="modal" style="display:none;">
        <div class="modal-content">
            <div class="modal-header">📋 Room Details</div>
            <div class="modal-body">
                <asp:Label ID="lblViewDetails" runat="server"></asp:Label>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-primary" onclick="closeViewModal()">Close</button>
            </div>
        </div>
    </div>

    <!-- Hidden Button for Delete Confirmation -->
    <asp:Button ID="btnHiddenConfirmDelete" runat="server" Text="Confirm Delete" Style="display: none;" OnClick="btnConfirmDelete_Click" />

    <script type="text/javascript">
        function openDeleteModal(roomNumber, allocationCount) {
            var modal = document.getElementById('deleteModal');
            var msgLabel = document.getElementById('<%= lblDeleteMessage.ClientID %>');
            if (allocationCount > 0) {
                msgLabel.innerHTML = '⚠️ This room has ' + allocationCount + ' active allocation(s).<br/><br/>Deleting this room will also remove all allocations.<br/><br/>Are you sure you want to delete Room ' + roomNumber + '?';
            } else {
                msgLabel.innerHTML = 'Are you sure you want to delete Room ' + roomNumber + '?';
            }
            modal.style.display = 'block';
        }
        function closeModal() { document.getElementById('deleteModal').style.display = 'none'; }
        function openViewModal(details) {
            var modal = document.getElementById('viewModal');
            var lblMsg = document.getElementById('<%= lblViewDetails.ClientID %>');
            if (lblMsg) lblMsg.innerHTML = details;
            modal.style.display = 'block';
        }
        function closeViewModal() { document.getElementById('viewModal').style.display = 'none'; }
        window.onclick = function (event) {
            var delModal = document.getElementById('deleteModal');
            var viewModal = document.getElementById('viewModal');
            if (event.target == delModal) delModal.style.display = 'none';
            if (event.target == viewModal) viewModal.style.display = 'none';
        }
    </script>
</asp:Content>