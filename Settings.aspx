<%@ Page Title="Settings" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Settings.aspx.cs" Inherits="GSP_ManageApp.Settings" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <style type="text/css">
        .settings-cards {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(280px, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }
        .settings-card {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-radius: 12px;
            padding: 25px;
            color: white;
            cursor: pointer;
            transition: all 0.3s;
            text-align: center;
        }
        .settings-card:hover {
            transform: translateY(-5px);
            box-shadow: 0 10px 25px rgba(0,0,0,0.2);
        }
        .settings-icon { font-size: 48px; margin-bottom: 15px; }
        .settings-title { font-size: 18px; font-weight: bold; margin-bottom: 10px; }
        .settings-desc { font-size: 12px; opacity: 0.8; }
        
        .section {
            display: none;
            margin-top: 20px;
        }
        .section-title {
            font-size: 18px;
            font-weight: bold;
            color: #2c3e50;
            margin-bottom: 20px;
            padding-bottom: 10px;
            border-bottom: 2px solid #3498db;
        }
        
        .form-panel {
            background: white;
            border-radius: 12px;
            padding: 25px;
            margin-bottom: 25px;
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
            grid-template-columns: repeat(auto-fit, minmax(350px, 1fr));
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
        .form-control:focus { outline: none; border-color: #3498db; }
        .form-control-readonly { background: #f5f5f5; color: #666; }
        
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
        .btn-secondary { background: #95a5a6; color: white; }
        .btn:hover { transform: translateY(-2px); opacity: 0.9; }
        
        .action-buttons {
            display: flex;
            gap: 15px;
            justify-content: flex-end;
            margin-top: 20px;
        }
        
        .data-grid {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
            background: white;
            border-radius: 10px;
            overflow: hidden;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
        }
        .data-grid th {
            background: #34495e;
            color: white;
            padding: 12px;
            text-align: left;
            font-weight: 500;
        }
        .data-grid td {
            padding: 10px 12px;
            border-bottom: 1px solid #ecf0f1;
        }
        .data-grid tr:hover { background: #f8f9fa; }
        
        .action-link { 
            margin: 0 3px; 
            text-decoration: none; 
            padding: 5px 10px; 
            border-radius: 4px; 
            display: inline-block;
            font-size: 12px;
            cursor: pointer;
            border: none;
        }
        .action-select { background: #9b59b6; color: white; }
        .action-view { background: #2ecc71; color: white; }
        
        .grid-container {
            background: white;
            padding: 20px;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            overflow-x: auto;
        }
        .grid-title {
            font-size: 18px;
            font-weight: bold;
            color: #2c3e50;
            margin-bottom: 15px;
        }
        
        .add-button {
            margin-bottom: 15px;
            text-align: right;
        }
        
        .toast-message {
            position: fixed;
            top: 20px;
            right: 20px;
            padding: 15px 20px;
            border-radius: 8px;
            color: white;
            font-weight: bold;
            z-index: 9999;
            animation: slideIn 0.3s ease-out;
        }
        .toast-success { background: #2ecc71; }
        .toast-error { background: #e74c3c; }
        @keyframes slideIn {
            from { transform: translateX(100%); opacity: 0; }
            to { transform: translateX(0); opacity: 1; }
        }
        
        /* View Modal Styles */
        .view-modal {
            display: none;
            position: fixed;
            z-index: 10000;
            left: 0;
            top: 0;
            width: 100%;
            height: 100%;
            background-color: rgba(0,0,0,0.5);
            animation: fadeIn 0.3s ease-out;
        }
        
        .view-modal-content {
            background-color: #fff;
            margin: 5% auto;
            width: 450px;
            border-radius: 16px;
            box-shadow: 0 20px 60px rgba(0,0,0,0.3);
            animation: slideDown 0.3s ease-out;
            overflow: hidden;
        }
        
        .view-modal-header {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            color: white;
            padding: 20px 25px;
            display: flex;
            justify-content: space-between;
            align-items: center;
        }
        
        .view-modal-header h3 {
            margin: 0;
            font-size: 20px;
            font-weight: 600;
        }
        
        .view-modal-close {
            font-size: 28px;
            font-weight: bold;
            cursor: pointer;
            transition: 0.3s;
            line-height: 1;
        }
        
        .view-modal-close:hover {
            opacity: 0.7;
            transform: scale(1.1);
        }
        
        .view-modal-body {
            padding: 25px;
            max-height: 400px;
            overflow-y: auto;
        }
        
        .detail-row {
            display: flex;
            padding: 12px 0;
            border-bottom: 1px solid #eee;
        }
        
        .detail-label {
            width: 100px;
            font-weight: 600;
            color: #555;
        }
        
        .detail-value {
            flex: 1;
            color: #333;
            word-break: break-word;
        }
        
        .view-modal-footer {
            padding: 15px 25px;
            background: #f8f9fa;
            text-align: right;
            border-top: 1px solid #eee;
        }
        
        @keyframes fadeIn {
            from { opacity: 0; }
            to { opacity: 1; }
        }
        
        @keyframes slideDown {
            from {
                transform: translateY(-50px);
                opacity: 0;
            }
            to {
                transform: translateY(0);
                opacity: 1;
            }
        }
        
        @media (max-width: 600px) {
            .view-modal-content {
                width: 90%;
                margin: 20% auto;
            }
            .detail-row {
                flex-direction: column;
            }
            .detail-label {
                width: 100%;
                margin-bottom: 5px;
            }
        }
    </style>

    <div>
        <div class="settings-cards">
            <div class="settings-card" onclick="showSection('warden')">
                <div class="settings-icon">👤</div>
                <div class="settings-title">Warden Management</div>
                <div class="settings-desc">Add, edit, or delete warden accounts</div>
            </div>
            <div class="settings-card" onclick="showSection('admin')">
                <div class="settings-icon">👑</div>
                <div class="settings-title">Admin Management</div>
                <div class="settings-desc">Manage admin users</div>
            </div>
            <div class="settings-card" onclick="showSection('student')">
                <div class="settings-icon">👨‍🎓</div>
                <div class="settings-title">Student Management</div>
                <div class="settings-desc">Add, edit, or delete student accounts</div>
            </div>
            <div class="settings-card" onclick="showSection('system')">
                <div class="settings-icon">⚙️</div>
                <div class="settings-title">System Settings</div>
                <div class="settings-desc">Configure system preferences</div>
            </div>
        </div>

        <!-- WARDEN SECTION -->
        <div id="wardenSection" class="section">
            <div class="section-title">👤 Warden Management</div>
            
            <div class="add-button">
                <asp:Button ID="btnShowWardenForm" runat="server" Text="+ Add New Warden" CssClass="btn btn-primary" OnClick="btnShowWardenForm_Click" />
            </div>
            
            <div id="wardenFormPanel" runat="server" class="form-panel">
                <div class="form-title"><asp:Label ID="lblWardenFormTitle" runat="server" Text="Add New Warden"></asp:Label></div>
                <div class="form-grid">
                    <div class="form-group"><label>Warden ID</label><asp:TextBox ID="txtWardenID" runat="server" CssClass="form-control form-control-readonly" ReadOnly="true"></asp:TextBox></div>
                    <div class="form-group"><label>Full Name *</label><asp:TextBox ID="txtWardenName" runat="server" CssClass="form-control"></asp:TextBox></div>
                    <div class="form-group"><label>Mobile Number *</label><asp:TextBox ID="txtWardenMobile" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox></div>
                    <div class="form-group"><label>Email *</label><asp:TextBox ID="txtWardenEmail" runat="server" CssClass="form-control"></asp:TextBox></div>
                    <div class="form-group"><label>Username *</label><asp:TextBox ID="txtWardenUsername" runat="server" CssClass="form-control"></asp:TextBox></div>
                    <div class="form-group"><label>Password *</label><asp:TextBox ID="txtWardenPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox></div>
                </div>
                <div class="action-buttons">
                    <asp:Button ID="btnSaveWarden" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSaveWarden_Click" />
                    <asp:Button ID="btnUpdateWarden" runat="server" Text="📝 Update" CssClass="btn btn-info" OnClick="btnUpdateWarden_Click" />
                    <asp:Button ID="btnDeleteWarden" runat="server" Text="🗑️ Delete" CssClass="btn btn-danger" OnClick="btnDeleteWarden_Click" />
                    <asp:Button ID="btnCancelWarden" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancelWarden_Click" />
                </div>
            </div>

            <div class="grid-container">
                <div class="grid-title">📋 Wardens List (Total: <asp:Label ID="lblWardenCount" runat="server" Text="0"></asp:Label> records)</div>
                <asp:GridView ID="gvWardens" runat="server" CssClass="data-grid" AutoGenerateColumns="False" DataKeyNames="WardenID" OnRowCommand="gvWardens_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="WardenID" HeaderText="ID" />
                        <asp:BoundField DataField="Warden_Name" HeaderText="Name" />
                        <asp:BoundField DataField="Mobile_Number" HeaderText="Mobile" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="Username" HeaderText="Username" />
                        <asp:TemplateField HeaderText="Select">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkSelect" runat="server" CommandName="SelectWarden" CommandArgument='<%# Eval("WardenID") %>' CssClass="action-link action-select">📋 Select</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="View">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkView" runat="server" CommandName="ViewWarden" CommandArgument='<%# Eval("WardenID") %>' CssClass="action-link action-view">👁️ View</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <!-- ADMIN SECTION -->
        <div id="adminSection" class="section">
            <div class="section-title">👑 Admin Management</div>
            
            <div class="add-button">
                <asp:Button ID="btnShowAdminForm" runat="server" Text="+ Add New Admin" CssClass="btn btn-primary" OnClick="btnShowAdminForm_Click" />
            </div>
            
            <div id="adminFormPanel" runat="server" class="form-panel">
                <div class="form-title"><asp:Label ID="lblAdminFormTitle" runat="server" Text="Add New Admin"></asp:Label></div>
                <div class="form-grid">
                    <div class="form-group"><label>Admin ID</label><asp:TextBox ID="txtAdminID" runat="server" CssClass="form-control form-control-readonly" ReadOnly="true"></asp:TextBox></div>
                    <div class="form-group"><label>Full Name *</label><asp:TextBox ID="txtAdminName" runat="server" CssClass="form-control"></asp:TextBox></div>
                    <div class="form-group"><label>Mobile Number *</label><asp:TextBox ID="txtAdminMobile" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox></div>
                    <div class="form-group"><label>Email *</label><asp:TextBox ID="txtAdminEmail" runat="server" CssClass="form-control"></asp:TextBox></div>
                    <div class="form-group"><label>Username *</label><asp:TextBox ID="txtAdminUsername" runat="server" CssClass="form-control"></asp:TextBox></div>
                    <div class="form-group"><label>Password *</label><asp:TextBox ID="txtAdminPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox></div>
                </div>
                <div class="action-buttons">
                    <asp:Button ID="btnSaveAdmin" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSaveAdmin_Click" />
                    <asp:Button ID="btnUpdateAdmin" runat="server" Text="📝 Update" CssClass="btn btn-info" OnClick="btnUpdateAdmin_Click" />
                    <asp:Button ID="btnDeleteAdmin" runat="server" Text="🗑️ Delete" CssClass="btn btn-danger" OnClick="btnDeleteAdmin_Click" />
                    <asp:Button ID="btnCancelAdmin" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancelAdmin_Click" />
                </div>
            </div>

            <div class="grid-container">
                <div class="grid-title">📋 Admins List (Total: <asp:Label ID="lblAdminCount" runat="server" Text="0"></asp:Label> records)</div>
                <asp:GridView ID="gvAdmins" runat="server" CssClass="data-grid" AutoGenerateColumns="False" DataKeyNames="AdminID" OnRowCommand="gvAdmins_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="AdminID" HeaderText="ID" />
                        <asp:BoundField DataField="Admin_Name" HeaderText="Name" />
                        <asp:BoundField DataField="Mobile_Number" HeaderText="Mobile" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="Username" HeaderText="Username" />
                        <asp:TemplateField HeaderText="Select">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkSelect" runat="server" CommandName="SelectAdmin" CommandArgument='<%# Eval("AdminID") %>' CssClass="action-link action-select">📋 Select</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="View">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkView" runat="server" CommandName="ViewAdmin" CommandArgument='<%# Eval("AdminID") %>' CssClass="action-link action-view">👁️ View</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <!-- STUDENT SECTION -->
        <div id="studentSection" class="section">
            <div class="section-title">👨‍🎓 Student Management</div>
            
            <div class="add-button">
                <asp:Button ID="btnShowStudentForm" runat="server" Text="+ Add New Student" CssClass="btn btn-primary" OnClick="btnShowStudentForm_Click" />
            </div>
            
            <div id="studentFormPanel" runat="server" class="form-panel">
                <div class="form-title"><asp:Label ID="lblStudentFormTitle" runat="server" Text="Add New Student"></asp:Label></div>
                <div class="form-grid">
                    <div class="form-group"><label>Student ID</label><asp:TextBox ID="txtStudentID" runat="server" CssClass="form-control form-control-readonly" ReadOnly="true"></asp:TextBox></div>
                    <div class="form-group"><label>Full Name *</label><asp:TextBox ID="txtStudentName" runat="server" CssClass="form-control"></asp:TextBox></div>
                    <div class="form-group"><label>Mobile Number *</label><asp:TextBox ID="txtStudentMobile" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox></div>
                    <div class="form-group"><label>Email *</label><asp:TextBox ID="txtStudentEmail" runat="server" CssClass="form-control"></asp:TextBox></div>
                    <div class="form-group"><label>Username *</label><asp:TextBox ID="txtStudentUsername" runat="server" CssClass="form-control"></asp:TextBox></div>
                    <div class="form-group"><label>Password *</label><asp:TextBox ID="txtStudentPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox></div>
                </div>
                <div class="action-buttons">
                    <asp:Button ID="btnSaveStudent" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSaveStudent_Click" />
                    <asp:Button ID="btnUpdateStudent" runat="server" Text="📝 Update" CssClass="btn btn-info" OnClick="btnUpdateStudent_Click" />
                    <asp:Button ID="btnDeleteStudent" runat="server" Text="🗑️ Delete" CssClass="btn btn-danger" OnClick="btnDeleteStudent_Click" />
                    <asp:Button ID="btnCancelStudent" runat="server" Text="Cancel" CssClass="btn btn-secondary" OnClick="btnCancelStudent_Click" />
                </div>
            </div>

            <div class="grid-container">
                <div class="grid-title">📋 Students List (Total: <asp:Label ID="lblStudentCount" runat="server" Text="0"></asp:Label> records)</div>
                <asp:GridView ID="gvStudents" runat="server" CssClass="data-grid" AutoGenerateColumns="False" DataKeyNames="StudentID" OnRowCommand="gvStudents_RowCommand">
                    <Columns>
                        <asp:BoundField DataField="StudentID" HeaderText="ID" />
                        <asp:BoundField DataField="Student_Name" HeaderText="Name" />
                        <asp:BoundField DataField="MobileNumber" HeaderText="Mobile" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="Username" HeaderText="Username" />
                        <asp:TemplateField HeaderText="Select">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkSelect" runat="server" CommandName="SelectStudent" CommandArgument='<%# Eval("StudentID") %>' CssClass="action-link action-select">📋 Select</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                        <asp:TemplateField HeaderText="View">
                            <ItemTemplate>
                                <asp:LinkButton ID="lnkView" runat="server" CommandName="ViewStudent" CommandArgument='<%# Eval("StudentID") %>' CssClass="action-link action-view">👁️ View</asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <div id="systemSection" class="section">
            <div class="section-title">⚙️ System Settings</div>
            <div style="text-align: center; padding: 50px; background: #f8f9fa; border-radius: 10px;">
                <div style="font-size: 64px; margin-bottom: 20px;">⚙️</div>
                <h3>System Settings - Coming Soon</h3>
            </div>
        </div>
    </div>

    <!-- View Details Modal -->
    <div id="viewDetailsModal" class="view-modal" style="display:none;">
        <div class="view-modal-content">
            <div class="view-modal-header">
                <h3>📋 Details</h3>
                <span class="view-modal-close" onclick="closeViewModal()">&times;</span>
            </div>
            <div class="view-modal-body" id="viewModalBody">
                <!-- Details will be loaded here -->
            </div>
            <div class="view-modal-footer">
                <button type="button" class="btn btn-secondary" onclick="closeViewModal()">Close</button>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        var currentActiveSection = '';

        function showSection(section) {
            document.getElementById('wardenSection').style.display = 'none';
            document.getElementById('adminSection').style.display = 'none';
            document.getElementById('studentSection').style.display = 'none';
            document.getElementById('systemSection').style.display = 'none';
            document.getElementById(section + 'Section').style.display = 'block';
            currentActiveSection = section;
        }

        function showMessage(message, isSuccess) {
            var toast = document.createElement('div');
            toast.className = 'toast-message ' + (isSuccess ? 'toast-success' : 'toast-error');
            toast.innerHTML = message;
            document.body.appendChild(toast);
            setTimeout(function () { toast.remove(); }, 3000);
        }

        function showViewModal(details) {
            var modal = document.getElementById('viewDetailsModal');
            var body = document.getElementById('viewModalBody');
            body.innerHTML = details;
            modal.style.display = 'block';
            document.body.style.overflow = 'hidden';
        }

        function closeViewModal() {
            var modal = document.getElementById('viewDetailsModal');
            modal.style.display = 'none';
            document.body.style.overflow = 'auto';
            restoreCurrentSection();
        }

        function restoreCurrentSection() {
            if (currentActiveSection) {
                document.getElementById('wardenSection').style.display = 'none';
                document.getElementById('adminSection').style.display = 'none';
                document.getElementById('studentSection').style.display = 'none';
                document.getElementById('systemSection').style.display = 'none';
                document.getElementById(currentActiveSection + 'Section').style.display = 'block';
            }
        }

        window.onclick = function (event) {
            var modal = document.getElementById('viewDetailsModal');
            if (event.target == modal) {
                closeViewModal();
            }
        }

        document.addEventListener('DOMContentLoaded', function () {
            document.getElementById('wardenSection').style.display = 'none';
            document.getElementById('adminSection').style.display = 'none';
            document.getElementById('studentSection').style.display = 'none';
            document.getElementById('systemSection').style.display = 'none';
            currentActiveSection = '';
        });
    </script>
</asp:Content>