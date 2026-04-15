<%@ Page Title="Complaints Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Complaints.aspx.cs" Inherits="GSP_ManageApp.Complaints" EnableEventValidation="false" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <style type="text/css">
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
        .stat-card:hover { transform: translateY(-5px); }
        .stat-info h3 { font-size: 14px; opacity: 0.9; margin-bottom: 10px; }
        .stat-number { font-size: 32px; font-weight: bold; }
        .stat-icon { font-size: 48px; opacity: 0.8; }
        .card-blue { background: linear-gradient(135deg, #3498db, #2980b9); }
        .card-yellow { background: linear-gradient(135deg, #f1c40f, #f39c12); }
        .card-green { background: linear-gradient(135deg, #2ecc71, #27ae60); }
        .card-red { background: linear-gradient(135deg, #e74c3c, #c0392b); }
        
        .new-complaint-btn {
            float: right;
            background: #3498db;
            color: white;
            border: none;
            padding: 10px 20px;
            border-radius: 8px;
            cursor: pointer;
            font-weight: bold;
            margin-bottom: 15px;
        }
        .new-complaint-btn:hover { background: #2980b9; }
        
        .complaint-form-panel {
            background: white;
            border-radius: 12px;
            padding: 20px;
            margin-bottom: 25px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            display: none;
            clear: both;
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
            border-radius: 6px;
            font-size: 14px;
        }
        textarea.form-control { resize: vertical; min-height: 80px; }
        .form-control-readonly { background: #f5f5f5; color: #666; }
        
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
        .search-box { flex: 1; min-width: 200px; }
        .search-box input { width: 100%; padding: 10px; border: 1px solid #ddd; border-radius: 6px; }
        .filter-box { min-width: 150px; }
        .filter-box select { width: 100%; padding: 10px; border: 1px solid #ddd; border-radius: 6px; }
        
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
        .btn-purple { background: #9b59b6; color: white; }
        .btn-sm { padding: 5px 10px; font-size: 12px; }
        .btn:hover { transform: translateY(-2px); opacity: 0.9; }
        
        .action-buttons {
            display: flex;
            gap: 15px;
            justify-content: flex-end;
            margin-top: 20px;
            padding: 15px;
            background: #f8f9fa;
            border-radius: 8px;
        }
        
        .complaints-grid {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
        }
        .complaints-grid th {
            background: #34495e;
            color: white;
            padding: 12px;
            text-align: left;
            font-weight: 500;
        }
        .complaints-grid td {
            padding: 10px 12px;
            border-bottom: 1px solid #ecf0f1;
        }
        .complaints-grid tr:hover { background: #f8f9fa; cursor: pointer; }
        
        .priority-urgent { color: #e74c3c; font-weight: bold; }
        .priority-high { color: #f1c40f; font-weight: bold; }
        .priority-medium { color: #3498db; }
        .priority-low { color: #2ecc71; }
        
        .status-pending { color: #e74c3c; font-weight: bold; }
        .status-inprogress { color: #f1c40f; font-weight: bold; }
        .status-resolved { color: #2ecc71; font-weight: bold; }
        .status-rejected { color: #95a5a6; }
        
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
        }
        .modal-footer {
            margin-top: 20px;
            text-align: right;
            display: flex;
            gap: 10px;
            justify-content: flex-end;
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
            width: 550px;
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
        
        .grid-container {
            background: white;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            overflow-x: auto;
        }
        .grid-title { font-size: 18px; font-weight: bold; color: #2c3e50; margin-bottom: 15px; }
        
        @media (max-width: 768px) {
            .stats-container { grid-template-columns: 1fr; }
            .search-bar { flex-direction: column; }
            .search-box, .filter-box { width: 100%; }
            .action-buttons { flex-wrap: wrap; }
            .new-complaint-btn { float: none; width: 100%; margin-bottom: 15px; }
        }
    </style>

    <!-- Statistics Cards -->
    <div class="stats-container">
        <div class="stat-card card-blue">
            <div class="stat-info"><h3>Total Complaints</h3><div class="stat-number"><asp:Label ID="lblTotalComplaints" runat="server" Text="0"></asp:Label></div></div>
            <div class="stat-icon">📋</div>
        </div>
        <div class="stat-card card-yellow">
            <div class="stat-info"><h3>Pending Complaints</h3><div class="stat-number"><asp:Label ID="lblPendingComplaints" runat="server" Text="0"></asp:Label></div></div>
            <div class="stat-icon">⏳</div>
        </div>
        <div class="stat-card card-green">
            <div class="stat-info"><h3>Resolved Complaints</h3><div class="stat-number"><asp:Label ID="lblResolvedComplaints" runat="server" Text="0"></asp:Label></div></div>
            <div class="stat-icon">✅</div>
        </div>
        <div class="stat-card card-red">
            <div class="stat-info"><h3>Urgent Complaints</h3><div class="stat-number"><asp:Label ID="lblUrgentComplaints" runat="server" Text="0"></asp:Label></div></div>
            <div class="stat-icon">⚠️</div>
        </div>
    </div>

    <!-- New Complaint Button -->
    <div style="text-align: right; margin-bottom: 15px;">
        <asp:Button ID="btnNewComplaint" runat="server" Text="➕ New Complaint" CssClass="new-complaint-btn" OnClick="btnNewComplaint_Click" />
    </div>

    <!-- Complaint Form Panel -->
    <div id="complaintFormPanel" runat="server" class="complaint-form-panel">
        <div class="form-title"><asp:Label ID="lblFormTitle" runat="server" Text="Register New Complaint"></asp:Label></div>
        <div class="form-grid">
            <div class="form-group">
                <label>Complaint ID (Auto)</label>
                <asp:TextBox ID="txtComplaintID" runat="server" CssClass="form-control form-control-readonly" ReadOnly="true"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Select Student *</label>
                <asp:DropDownList ID="ddlStudent" runat="server" CssClass="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlStudent_SelectedIndexChanged"></asp:DropDownList>
            </div>
            <div class="form-group">
                <label>Room Number</label>
                <asp:TextBox ID="txtRoomNumber" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Complaint Type *</label>
                <asp:DropDownList ID="ddlComplaintType" runat="server" CssClass="form-control">
                    <asp:ListItem Value="">-- Select Type --</asp:ListItem>
                    <asp:ListItem>Plumbing</asp:ListItem><asp:ListItem>Electricity</asp:ListItem>
                    <asp:ListItem>Cleaning</asp:ListItem><asp:ListItem>Furniture</asp:ListItem>
                    <asp:ListItem>Mess/Food</asp:ListItem><asp:ListItem>Internet/WiFi</asp:ListItem>
                    <asp:ListItem>Security</asp:ListItem><asp:ListItem>Noise Complaint</asp:ListItem>
                    <asp:ListItem>Other</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="form-group">
                <label>Priority *</label>
                <asp:DropDownList ID="ddlPriority" runat="server" CssClass="form-control">
                    <asp:ListItem>Low</asp:ListItem><asp:ListItem Selected="True">Medium</asp:ListItem>
                    <asp:ListItem>High</asp:ListItem><asp:ListItem>Urgent</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="form-group">
                <label>Status</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                    <asp:ListItem>Pending</asp:ListItem>
                    <asp:ListItem>In Progress</asp:ListItem>
                    <asp:ListItem>Resolved</asp:ListItem>
                    <asp:ListItem>Rejected</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="form-group">
                <label>Description *</label>
                <asp:TextBox ID="txtDescription" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Describe complaint..."></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Resolution Remarks</label>
                <asp:TextBox ID="txtResolutionRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2" placeholder="Resolution details..."></asp:TextBox>
            </div>
        </div>
        <div class="action-buttons">
            <asp:Button ID="btnSaveComplaint" runat="server" Text="💾 Save Complaint" CssClass="btn btn-primary" OnClick="btnSaveComplaint_Click" />
            <asp:Button ID="btnUpdateComplaint" runat="server" Text="📝 Update" CssClass="btn btn-info" OnClick="btnUpdateComplaint_Click" />
            <asp:Button ID="btnResolveComplaint" runat="server" Text="✅ Resolve" CssClass="btn btn-warning" OnClick="btnResolveComplaint_Click" />
            <asp:Button ID="btnDeleteComplaint" runat="server" Text="🗑️ Delete" CssClass="btn btn-danger" OnClick="btnDeleteComplaint_Click" />
            <asp:Button ID="btnCancelComplaint" runat="server" Text="❌ Cancel" CssClass="btn btn-secondary" OnClick="btnCancelComplaint_Click" />
        </div>
    </div>

    <!-- Search and Filter Bar -->
    <div class="search-bar">
        <div class="search-box">
            <asp:TextBox ID="txtSearch" runat="server" placeholder="🔍 Search by student, room, type..." CssClass="form-control" AutoPostBack="True" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
        </div>
        <div class="filter-box">
            <asp:DropDownList ID="ddlFilterStatus" runat="server" CssClass="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlFilterStatus_SelectedIndexChanged">
                <asp:ListItem Value="All">All Status</asp:ListItem>
                <asp:ListItem>Pending</asp:ListItem>
                <asp:ListItem>In Progress</asp:ListItem>
                <asp:ListItem>Resolved</asp:ListItem>
                <asp:ListItem>Rejected</asp:ListItem>
            </asp:DropDownList>
        </div>
        <asp:Button ID="btnRefresh" runat="server" Text="🔄 Refresh" CssClass="btn btn-info" OnClick="btnRefresh_Click" />
    </div>

    <!-- Complaints Grid with ONLY Select and View Buttons -->
    <div class="grid-container">
        <div class="grid-title">📋 Complaints List (Total: <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label> records)</div>
        <asp:GridView ID="grdComplaints" runat="server" CssClass="complaints-grid" AutoGenerateColumns="False" 
            GridLines="None" DataKeyNames="ComplaintID" 
            OnRowCommand="grdComplaints_RowCommand"
            OnRowDataBound="grdComplaints_RowDataBound">
            <Columns>
                <asp:BoundField DataField="ComplaintID" HeaderText="ID" ItemStyle-Width="50px" />
                <asp:BoundField DataField="StudentName" HeaderText="Student Name" ItemStyle-Width="150px" />
                <asp:BoundField DataField="RoomNumber" HeaderText="Room No." ItemStyle-Width="80px" />
                <asp:BoundField DataField="ComplaintType" HeaderText="Type" ItemStyle-Width="120px" />
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <asp:TemplateField HeaderText="Priority" ItemStyle-Width="80px">
                    <ItemTemplate>
                        <span class='priority-<%# Eval("Priority").ToString().ToLower() %>'>
                            <%# Eval("Priority") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Status" ItemStyle-Width="100px">
                    <ItemTemplate>
                        <span class='status-<%# Eval("Status").ToString().ToLower().Replace(" ", "") %>'>
                            <%# GetStatusWithIcon(Eval("Status").ToString()) %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:BoundField DataField="ComplaintDate" HeaderText="Date" ItemStyle-Width="100px" DataFormatString="{0:dd/MM/yyyy}" />
                <asp:TemplateField HeaderText="Select" ItemStyle-Width="70px">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkSelect" runat="server" CommandName="SelectComplaint" 
                            CommandArgument='<%# Eval("ComplaintID") %>' CssClass="action-link action-select">📋 Select</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="View" ItemStyle-Width="70px">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkView" runat="server" CommandName="ViewComplaint" 
                            CommandArgument='<%# Eval("ComplaintID") %>' CssClass="action-link action-view">👁️ View</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <!-- Resolve Modal -->
    <div id="resolveModal" class="modal" style="display:none;">
        <div class="modal-content">
            <h3>✅ Resolve Complaint</h3>
            <div class="form-group">
                <label>Resolution Remarks:</label>
                <asp:TextBox ID="txtResolveRemarks" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="3" placeholder="Enter resolution details..."></asp:TextBox>
            </div>
            <div class="modal-footer">
                <asp:Button ID="btnConfirmResolve" runat="server" Text="Confirm Resolve" CssClass="btn btn-primary" OnClick="btnConfirmResolve_Click" />
                <button type="button" class="btn btn-secondary" onclick="closeResolveModal()">Cancel</button>
            </div>
        </div>
    </div>

    <!-- View Details Modal -->
    <div id="viewModal" class="details-modal" style="display:none;">
        <div class="details-content">
            <h3 style="margin-bottom: 20px;">📋 Complaint Details</h3>
            <div id="viewDetailsContent" runat="server"></div>
            <div style="text-align: right; margin-top: 20px;">
                <button type="button" class="btn btn-secondary" onclick="closeViewModal()">Close</button>
            </div>
        </div>
    </div>

    <!-- Hidden Button for Delete Confirmation -->
    <asp:Button ID="btnConfirmDelete" runat="server" Text="Confirm Delete" Style="display: none;" OnClick="btnConfirmDelete_Click" />

    <script type="text/javascript">
        function openResolveModal() {
            document.getElementById('resolveModal').style.display = 'block';
        }
        function closeResolveModal() {
            document.getElementById('resolveModal').style.display = 'none';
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
            var resolveModal = document.getElementById('resolveModal');
            var viewModal = document.getElementById('viewModal');
            if (event.target == resolveModal) closeResolveModal();
            if (event.target == viewModal) closeViewModal();
        }
    </script>
</asp:Content>