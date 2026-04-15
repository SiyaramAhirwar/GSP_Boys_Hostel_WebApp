<%@ Page Title="Room Allocation" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Allocation.aspx.cs" Inherits="GSP_ManageApp.Allocation" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <style type="text/css">
        /* Stats Cards */
        .stats-container {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(220px, 1fr));
            gap: 20px;
            margin-bottom: 25px;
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

        .stat-card:hover {
            transform: translateY(-5px);
        }

        .stat-info h3 {
            font-size: 14px;
            opacity: 0.9;
            margin-bottom: 10px;
        }

        .stat-number {
            font-size: 32px;
            font-weight: bold;
        }

        .stat-icon {
            font-size: 48px;
            opacity: 0.8;
        }

        .card-blue { background: linear-gradient(135deg, #3498db, #2980b9); }
        .card-green { background: linear-gradient(135deg, #2ecc71, #27ae60); }
        .card-purple { background: linear-gradient(135deg, #9b59b6, #8e44ad); }
        .card-yellow { background: linear-gradient(135deg, #f1c40f, #f39c12); }

        /* Room Type Stats */
        .room-type-stats {
            background: white;
            border-radius: 12px;
            padding: 15px 20px;
            margin-bottom: 25px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.05);
        }

        .room-type-title {
            font-size: 14px;
            font-weight: bold;
            color: #2c3e50;
            margin-bottom: 15px;
            padding-bottom: 8px;
            border-bottom: 2px solid #3498db;
            display: inline-block;
        }

        .room-type-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
            gap: 15px;
            margin-top: 10px;
        }

        .room-type-card {
            background: #f8f9fa;
            border-radius: 8px;
            padding: 12px;
            text-align: center;
            transition: all 0.3s;
        }

        .room-type-card:hover {
            transform: translateY(-3px);
            box-shadow: 0 5px 15px rgba(0,0,0,0.1);
        }

        .room-type-name {
            font-size: 14px;
            font-weight: bold;
            color: #555;
            margin-bottom: 8px;
        }

        .room-type-count {
            font-size: 20px;
            font-weight: bold;
            color: #3498db;
        }

        /* Allocation Form */
        .allocation-form {
            background: white;
            border-radius: 12px;
            padding: 20px;
            margin-bottom: 25px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.05);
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

        .form-group {
            margin-bottom: 15px;
        }

        .form-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: 500;
            color: #555;
        }

        .form-control {
            width: 100%;
            padding: 10px;
            border: 1px solid #ddd;
            border-radius: 6px;
            font-size: 14px;
        }

        .form-control:focus {
            outline: none;
            border-color: #3498db;
        }

        .form-control-readonly {
            background-color: #f5f5f5;
            color: #666;
        }

        /* Search Bar */
        .search-bar {
            background: white;
            border-radius: 12px;
            padding: 15px 20px;
            margin-bottom: 20px;
            display: flex;
            gap: 15px;
            flex-wrap: wrap;
            align-items: center;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
        }

        .search-box {
            flex: 1;
            min-width: 200px;
        }

        .search-box input {
            width: 100%;
            padding: 10px;
            border: 1px solid #ddd;
            border-radius: 6px;
        }

        .filter-box {
            min-width: 150px;
        }

        .filter-box select {
            width: 100%;
            padding: 10px;
            border: 1px solid #ddd;
            border-radius: 6px;
        }

        /* Buttons */
        .btn {
            padding: 10px 24px;
            border: none;
            border-radius: 6px;
            cursor: pointer;
            font-weight: bold;
            transition: all 0.3s;
        }

        .btn-primary { background: #2ecc71; color: white; }
        .btn-info { background: #3498db; color: white; }
        .btn-danger { background: #e74c3c; color: white; }
        .btn-warning { background: #f1c40f; color: white; }
        .btn-secondary { background: #95a5a6; color: white; }

        .btn:hover {
            transform: translateY(-2px);
            opacity: 0.9;
        }

        .action-buttons {
            display: flex;
            gap: 15px;
            justify-content: flex-end;
            margin-top: 20px;
            padding: 15px;
            background: #f8f9fa;
            border-radius: 8px;
        }

        /* Grid */
        .allocation-grid {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
        }

        .allocation-grid th {
            background: #34495e;
            color: white;
            padding: 12px;
            text-align: left;
            font-weight: 500;
        }

        .allocation-grid td {
            padding: 10px 12px;
            border-bottom: 1px solid #ecf0f1;
        }

        .allocation-grid tr:hover {
            background: #f8f9fa;
            cursor: pointer;
        }

        .status-active { color: #2ecc71; font-weight: bold; }
        .status-released { color: #e74c3c; font-weight: bold; }
        .status-transferred { color: #3498db; font-weight: bold; }

        /* Action Links */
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

        .grid-container {
            background: white;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            overflow-x: auto;
        }
        .grid-title { font-size: 18px; font-weight: bold; color: #2c3e50; margin-bottom: 15px; }

        /* Modal */
        .modal {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0,0,0,0.5);
            z-index: 1000;
        }

        .modal-content {
            background: white;
            width: 450px;
            margin: 15% auto;
            padding: 25px;
            border-radius: 12px;
            animation: slideDown 0.3s ease;
        }

        .details-modal {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0,0,0,0.5);
            z-index: 1001;
        }
        .details-content {
            background: white;
            width: 500px;
            margin: 10% auto;
            padding: 25px;
            border-radius: 12px;
        }
        .details-row {
            margin-bottom: 12px;
            padding: 8px;
            border-bottom: 1px solid #eee;
        }
        .details-label { font-weight: bold; color: #2c3e50; width: 130px; display: inline-block; }
        .details-value { color: #555; }

        @keyframes slideDown {
            from { transform: translateY(-50px); opacity: 0; }
            to { transform: translateY(0); opacity: 1; }
        }

        .modal-footer {
            margin-top: 20px;
            text-align: right;
            display: flex;
            gap: 10px;
            justify-content: flex-end;
        }

        /* Responsive */
        @media (max-width: 768px) {
            .stats-container {
                grid-template-columns: 1fr;
            }
            .search-bar {
                flex-direction: column;
            }
            .search-box, .filter-box {
                width: 100%;
            }
            .action-buttons {
                flex-wrap: wrap;
            }
            .form-grid {
                grid-template-columns: 1fr;
            }
        }
    </style>

    <!-- Statistics Cards -->
    <div class="stats-container">
        <div class="stat-card card-blue">
            <div class="stat-info">
                <h3>Total Students</h3>
                <div class="stat-number">
                    <asp:Label ID="lblTotalStudents" runat="server" Text="0"></asp:Label>
                </div>
            </div>
            <div class="stat-icon">👥</div>
        </div>
        <div class="stat-card card-green">
            <div class="stat-info">
                <h3>Allocated Students</h3>
                <div class="stat-number">
                    <asp:Label ID="lblAllocatedStudents" runat="server" Text="0"></asp:Label>
                </div>
            </div>
            <div class="stat-icon">✅</div>
        </div>
        <div class="stat-card card-purple">
            <div class="stat-info">
                <h3>Available Rooms</h3>
                <div class="stat-number">
                    <asp:Label ID="lblAvailableRooms" runat="server" Text="0"></asp:Label>
                </div>
            </div>
            <div class="stat-icon">🏠</div>
        </div>
        <div class="stat-card card-yellow">
            <div class="stat-info">
                <h3>Occupied Rooms</h3>
                <div class="stat-number">
                    <asp:Label ID="lblOccupiedRooms" runat="server" Text="0"></asp:Label>
                </div>
            </div>
            <div class="stat-icon">🔒</div>
        </div>
    </div>

    <!-- Room Type Statistics -->
    <div class="room-type-stats">
        <div class="room-type-title">📊 Room Type Occupancy</div>
        <div class="room-type-grid">
            <div class="room-type-card">
                <div class="room-type-name">Single Rooms</div>
                <div class="room-type-count">
                    <asp:Label ID="lblSingleOccupied" runat="server" Text="0/0"></asp:Label>
                </div>
            </div>
            <div class="room-type-card">
                <div class="room-type-name">Double Rooms</div>
                <div class="room-type-count">
                    <asp:Label ID="lblDoubleOccupied" runat="server" Text="0/0"></asp:Label>
                </div>
            </div>
            <div class="room-type-card">
                <div class="room-type-name">Triple Rooms</div>
                <div class="room-type-count">
                    <asp:Label ID="lblTripleOccupied" runat="server" Text="0/0"></asp:Label>
                </div>
            </div>
            <div class="room-type-card">
                <div class="room-type-name">Dormitory</div>
                <div class="room-type-count">
                    <asp:Label ID="lblDormitoryOccupied" runat="server" Text="0/0"></asp:Label>
                </div>
            </div>
        </div>
    </div>

    <!-- Allocation Form -->
    <div id="allocationForm" runat="server" class="allocation-form">
        <div class="form-title">
            <asp:Label ID="lblFormTitle" runat="server" Text="➕ New Room Allocation"></asp:Label>
        </div>
        <div class="form-grid">
            <div class="form-group">
                <label>Allocation ID (Auto)</label>
                <asp:TextBox ID="txtAllocationID" runat="server" CssClass="form-control form-control-readonly" ReadOnly="true"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Select Student *</label>
                <asp:DropDownList ID="ddlStudent" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>
            <div class="form-group">
                <label>Select Room *</label>
                <asp:DropDownList ID="ddlRoom" runat="server" CssClass="form-control"></asp:DropDownList>
            </div>
            <div class="form-group">
                <label>Allocation Date</label>
                <asp:TextBox ID="txtAllocationDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Remarks</label>
                <asp:TextBox ID="txtRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" 
                    placeholder="Additional remarks..."></asp:TextBox>
            </div>
        </div>
        <div class="action-buttons">
            <asp:Button ID="btnSave" runat="server" Text="💾 Save Allocation" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <asp:Button ID="btnUpdate" runat="server" Text="📝 Update" CssClass="btn btn-info" OnClick="btnUpdate_Click" />
            <asp:Button ID="btnRelease" runat="server" Text="🚪 Release Room" CssClass="btn btn-warning" OnClick="btnRelease_Click" />
            <asp:Button ID="btnDelete" runat="server" Text="🗑️ Delete" CssClass="btn btn-danger" OnClick="btnDelete_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="❌ Cancel" CssClass="btn btn-secondary" OnClick="btnCancel_Click" />
        </div>
    </div>

    <!-- Search and Filter Bar -->
    <div class="search-bar">
        <div class="search-box">
            <asp:TextBox ID="txtSearch" runat="server" placeholder="🔍 Search by student name or room number..." CssClass="form-control" AutoPostBack="True" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
        </div>
        <div class="filter-box">
            <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlFilterStatus_SelectedIndexChanged">
                <asp:ListItem Value="All">All Status</asp:ListItem>
                <asp:ListItem Value="Active">Active</asp:ListItem>
                <asp:ListItem Value="Released">Released</asp:ListItem>
                <asp:ListItem Value="Transferred">Transferred</asp:ListItem>
            </asp:DropDownList>
        </div>
        <asp:Button ID="btnRefresh" runat="server" Text="🔄 Refresh" CssClass="btn btn-info" OnClick="btnRefresh_Click" />
    </div>

    <!-- Allocation Grid with Select and View Buttons -->
    <div class="grid-container">
        <div class="grid-title">📋 Allocations List (Total: <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label> records)</div>
        <asp:GridView ID="grdAllocations" runat="server" CssClass="allocation-grid" AutoGenerateColumns="False" 
            GridLines="None" DataKeyNames="AllocationID" 
            OnRowCommand="grdAllocations_RowCommand"
            OnRowDataBound="grdAllocations_RowDataBound">
            <Columns>
                <asp:BoundField DataField="AllocationID" HeaderText="ID" ItemStyle-Width="50px" />
                <asp:BoundField DataField="StudentName" HeaderText="Student Name" ItemStyle-Width="180px" />
                <asp:BoundField DataField="RoomNumber" HeaderText="Room No." ItemStyle-Width="80px" />
                <asp:BoundField DataField="RoomType" HeaderText="Room Type" ItemStyle-Width="100px" />
                <asp:BoundField DataField="AllocationDate" HeaderText="Allocation Date" ItemStyle-Width="100px" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:TemplateField HeaderText="Status" ItemStyle-Width="80px">
                    <ItemTemplate>
                        <span class='status-<%# Eval("Status").ToString().ToLower() %>'>
                            <%# Eval("Status") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="Remarks" HeaderText="Remarks" />
                <asp:TemplateField HeaderText="Select" ItemStyle-Width="70px">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkSelect" runat="server" CommandName="SelectAllocation" 
                            CommandArgument='<%# Eval("AllocationID") %>' CssClass="action-link action-select">📋 Select</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="View" ItemStyle-Width="70px">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkView" runat="server" CommandName="ViewAllocation" 
                            CommandArgument='<%# Eval("AllocationID") %>' CssClass="action-link action-view">👁️ View</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <!-- Action Buttons for New Allocation -->
    <div class="action-buttons" style="margin-top: 20px;">
        <asp:Button ID="btnNewAllocation" runat="server" Text="➕ New Allocation" CssClass="btn btn-primary" OnClick="btnNewAllocation_Click" />
    </div>

    <!-- Release Confirmation Modal -->
    <div id="releaseModal" class="modal" style="display:none;">
        <div class="modal-content">
            <h3>⚠️ Confirm Release</h3>
            <p><asp:Label ID="lblReleaseMessage" runat="server"></asp:Label></p>
            <div class="modal-footer">
                <asp:Button ID="btnConfirmRelease" runat="server" Text="Yes, Release" CssClass="btn btn-danger" OnClick="btnConfirmRelease_Click" />
                <button type="button" class="btn btn-secondary" onclick="closeReleaseModal()">Cancel</button>
            </div>
        </div>
    </div>

    <!-- View Details Modal -->
    <div id="viewModal" class="details-modal" style="display:none;">
        <div class="details-content">
            <h3 style="margin-bottom: 20px;">📋 Allocation Details</h3>
            <div id="viewDetailsContent" runat="server"></div>
            <div style="text-align: right; margin-top: 20px;">
                <button type="button" class="btn btn-secondary" onclick="closeViewModal()">Close</button>
            </div>
        </div>
    </div>

    <!-- Hidden Button for Delete Confirmation -->
    <asp:Button ID="btnConfirmDelete" runat="server" Text="Confirm Delete" Style="display: none;" OnClick="btnConfirmDelete_Click" />

    <script type="text/javascript">
        function openReleaseModal(studentName, roomNumber) {
            var modal = document.getElementById('releaseModal');
            var msgLabel = document.getElementById('<%= lblReleaseMessage.ClientID %>');
            msgLabel.innerHTML = 'Are you sure you want to release room ' + roomNumber + ' for student ' + studentName + '?';
            modal.style.display = 'block';
        }

        function closeReleaseModal() {
            document.getElementById('releaseModal').style.display = 'none';
        }

        function openViewModal(details) {
            var modal = document.getElementById('viewModal');
            var content = document.getElementById('<%= viewDetailsContent.ClientID %>');
            content.innerHTML = details;
            modal.style.display = 'block';
        }

        function closeViewModal() {
            document.getElementById('viewModal').style.display = 'none';
        }

        window.onclick = function (event) {
            var releaseModal = document.getElementById('releaseModal');
            var viewModal = document.getElementById('viewModal');
            if (event.target == releaseModal) {
                releaseModal.style.display = 'none';
            }
            if (event.target == viewModal) {
                viewModal.style.display = 'none';
            }
        }
    </script>
</asp:Content>