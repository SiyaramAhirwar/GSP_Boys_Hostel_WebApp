<%@ Page Title="Student Management" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StudentManagement.aspx.cs" Inherits="GSP_ManageApp.StudentManagement" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <style type="text/css">
        .stats-container {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(250px, 1fr));
            gap: 20px;
            margin-bottom: 30px;
        }
        .stat-card {
            background: white;
            border-radius: 10px;
            padding: 20px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            display: flex;
            align-items: center;
            justify-content: space-between;
        }
        .stat-card:hover { transform: translateY(-3px); transition: 0.3s; }
        .stat-info h3 { font-size: 14px; color: #7f8c8d; margin-bottom: 10px; }
        .stat-number { font-size: 32px; font-weight: bold; color: #2c3e50; }
        .stat-icon { font-size: 48px; opacity: 0.7; }
        .card-blue { border-left: 4px solid #3498db; }
        .card-green { border-left: 4px solid #2ecc71; }
        .card-yellow { border-left: 4px solid #f1c40f; }
        .card-red { border-left: 4px solid #e74c3c; }

        .action-bar {
            background: white;
            padding: 15px 20px;
            margin-bottom: 20px;
            border-radius: 10px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.1);
            display: flex;
            gap: 15px;
            flex-wrap: wrap;
            align-items: center;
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
        .btn:hover { transform: translateY(-2px); opacity: 0.9; }

        .student-form-panel {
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
        
        .student-grid {
            width: 100%;
            border-collapse: collapse;
        }
        .student-grid th {
            background: #34495e;
            color: white;
            padding: 12px;
            text-align: left;
        }
        .student-grid td {
            padding: 10px 12px;
            border-bottom: 1px solid #ecf0f1;
        }
        .student-grid tr:hover { background: #f8f9fa; cursor: pointer; }
        .status-active { color: #2ecc71; font-weight: bold; }
        .status-inactive { color: #f1c40f; font-weight: bold; }
        .status-left { color: #e74c3c; font-weight: bold; }
        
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
        .modal-body { margin-bottom: 20px; line-height: 1.8; white-space: pre-line; }
        .modal-footer { display: flex; gap: 10px; justify-content: flex-end; margin-top: 20px; }

        @media (max-width: 768px) {
            .action-bar { flex-direction: column; }
            .search-box { width: 100%; }
            .btn { width: 100%; }
            .form-grid { grid-template-columns: 1fr; }
        }
    </style>

    <div class="stats-container">
        <div class="stat-card card-blue"><div class="stat-info"><h3>Total Students</h3><div class="stat-number"><asp:Label ID="lblTotalStudents" runat="server" Text="0"></asp:Label></div></div><div class="stat-icon">👥</div></div>
        <div class="stat-card card-green"><div class="stat-info"><h3>Active Students</h3><div class="stat-number"><asp:Label ID="lblActiveStudents" runat="server" Text="0"></asp:Label></div></div><div class="stat-icon">✅</div></div>
        <div class="stat-card card-yellow"><div class="stat-info"><h3>Inactive Students</h3><div class="stat-number"><asp:Label ID="lblInactiveStudents" runat="server" Text="0"></asp:Label></div></div><div class="stat-icon">⏸️</div></div>
        <div class="stat-card card-red"><div class="stat-info"><h3>Left Students</h3><div class="stat-number"><asp:Label ID="lblLeftStudents" runat="server" Text="0"></asp:Label></div></div><div class="stat-icon">🚪</div></div>
    </div>

    <div class="action-bar">
        <div class="search-box">
            <asp:TextBox ID="txtSearch" runat="server" placeholder="🔍 Search by name, mobile, email, course..." CssClass="form-control" AutoPostBack="True" OnTextChanged="txtSearch_TextChanged"></asp:TextBox>
        </div>
        <asp:Button ID="btnAddStudent" runat="server" Text="+ Add Student" CssClass="btn btn-primary" OnClick="btnAddStudent_Click" />
        <asp:Button ID="btnRefresh" runat="server" Text="🔄 Refresh" CssClass="btn btn-secondary" OnClick="btnRefresh_Click" />
    </div>

    <div id="studentFormPanel" runat="server" class="student-form-panel">
        <div class="form-title">
            <asp:Label ID="lblFormTitle" runat="server" Text="Add New Student"></asp:Label>
        </div>
        <div class="form-grid">
            <div class="form-group">
                <label>Student ID (Auto)</label>
                <asp:TextBox ID="txtStudentID" runat="server" CssClass="form-control form-control-readonly" ReadOnly="true"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Student Name *</label>
                <asp:TextBox ID="txtName" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Father's Name</label>
                <asp:TextBox ID="txtFatherName" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Mother's Name</label>
                <asp:TextBox ID="txtMotherName" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Mobile Number *</label>
                <asp:TextBox ID="txtMobile" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Email *</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Course *</label>
                <asp:TextBox ID="txtCourse" runat="server" CssClass="form-control"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Batch *</label>
                <asp:TextBox ID="txtBatch" runat="server" CssClass="form-control" placeholder="e.g., 2024-2028"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Address</label>
                <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="2"></asp:TextBox>
            </div>
            <div class="form-group">
                <label>Status</label>
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-control">
                    <asp:ListItem Value="Active">Active</asp:ListItem>
                    <asp:ListItem Value="Inactive">Inactive</asp:ListItem>
                    <asp:ListItem Value="Left">Left</asp:ListItem>
                </asp:DropDownList>
            </div>
        </div>
        <div class="form-buttons">
            <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary" OnClick="btnSave_Click" />
            <asp:Button ID="btnUpdateStudent" runat="server" Text="📝 Update" CssClass="btn btn-info" OnClick="btnUpdateStudent_Click" />
            <asp:Button ID="btnDeleteStudent" runat="server" Text="🗑️ Delete" CssClass="btn btn-danger" OnClick="btnDeleteStudent_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="❌ Cancel" CssClass="btn btn-secondary" OnClick="btnCancel_Click" />
        </div>
    </div>

    <div class="grid-container">
        <div class="grid-title">📋 Student List (Total: <asp:Label ID="lblRecordCount" runat="server" Text="0"></asp:Label> records)</div>
        <asp:GridView ID="grdStudents" runat="server" CssClass="student-grid" AutoGenerateColumns="False" 
            GridLines="None" DataKeyNames="StudentID" 
            OnRowCommand="grdStudents_RowCommand"
            OnRowDataBound="grdStudents_RowDataBound">
            <Columns>
                <asp:BoundField DataField="StudentID" HeaderText="ID" ItemStyle-Width="50px" />
                <asp:BoundField DataField="Student_Name" HeaderText="Student Name" ItemStyle-Width="180px" />
                <asp:BoundField DataField="Fathers_Name" HeaderText="Father's Name" ItemStyle-Width="150px" />
                <asp:BoundField DataField="Mothers_Name" HeaderText="Mother's Name" ItemStyle-Width="150px" />
                <asp:BoundField DataField="Mobile_Number" HeaderText="Mobile" ItemStyle-Width="120px" />
                <asp:BoundField DataField="Email" HeaderText="Email" ItemStyle-Width="180px" />
                <asp:BoundField DataField="Course" HeaderText="Course" ItemStyle-Width="100px" />
                <asp:BoundField DataField="Batch" HeaderText="Batch" ItemStyle-Width="100px" />
                <asp:BoundField DataField="Address" HeaderText="Address" />
                <asp:TemplateField HeaderText="Status" ItemStyle-Width="80px">
                    <ItemTemplate>
                        <span class='<%# Eval("Status").ToString() == "Active" ? "status-active" : (Eval("Status").ToString() == "Inactive" ? "status-inactive" : "status-left") %>'>
                            <%# Eval("Status") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="Select" ItemStyle-Width="70px">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkSelect" runat="server" CommandName="SelectStudent" 
                            CommandArgument='<%# Eval("StudentID") %>' CssClass="action-link action-select">📋 Select</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
                <asp:TemplateField HeaderText="View" ItemStyle-Width="70px">
                    <ItemTemplate>
                        <asp:LinkButton ID="lnkView" runat="server" CommandName="ViewStudent" 
                            CommandArgument='<%# Eval("StudentID") %>' CssClass="action-link action-view">👁️ View</asp:LinkButton>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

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

    <div id="viewModal" class="modal" style="display:none;">
        <div class="modal-content">
            <div class="modal-header">📋 Student Full Details</div>
            <div class="modal-body">
                <asp:Label ID="lblViewDetails" runat="server"></asp:Label>
            </div>
            <div class="modal-footer">
                <button type="button" class="btn btn-primary" onclick="closeViewModal()">Close</button>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function openDeleteModal(studentId, studentName, complaintCount, allocationCount) {
            var modal = document.getElementById('deleteModal');
            var msgLabel = document.getElementById('<%= lblDeleteMessage.ClientID %>');
            var confirmBtn = document.getElementById('<%= btnConfirmDelete.ClientID %>');
            
            var warningMsg = '';
            var canDelete = true;
            
            if (complaintCount > 0) {
                warningMsg += '⚠️ This student has ' + complaintCount + ' active complaint(s).\n';
                canDelete = false;
            }
            if (allocationCount > 0) {
                warningMsg += '⚠️ This student has ' + allocationCount + ' active room allocation(s).\n';
                canDelete = false;
            }
            
            if (!canDelete) {
                msgLabel.innerHTML = '❌ CANNOT DELETE STUDENT\n\n' + warningMsg + '\nPlease delete or resolve these first, then try again.';
                if (confirmBtn) confirmBtn.style.display = 'none';
            } else {
                msgLabel.innerHTML = 'Are you sure you want to delete student: <strong>' + studentName + '</strong>?\n\nThis action cannot be undone.';
                if (confirmBtn) confirmBtn.style.display = 'inline-block';
            }
            
            modal.style.display = 'block';
        }
        
        function closeModal() { 
            document.getElementById('deleteModal').style.display = 'none'; 
        }
        
        function openViewModal(details) {
            var modal = document.getElementById('viewModal');
            document.getElementById('<%= lblViewDetails.ClientID %>').innerHTML = details;
            modal.style.display = 'block';
        }

        function closeViewModal() {
            document.getElementById('viewModal').style.display = 'none';
        }

        function showMessage(message, isSuccess) {
            var msgBox = document.getElementById('messageBox');
            var lblMsg = document.getElementById('lblMessage');
            if (msgBox && lblMsg) {
                lblMsg.innerHTML = message;
                msgBox.style.display = 'block';
                msgBox.className = 'message-box ' + (isSuccess ? 'message-success' : 'message-error');
                setTimeout(function () { msgBox.style.display = 'none'; }, 3000);
            } else {
                alert(message);
            }
        }

        window.onclick = function (event) {
            var delModal = document.getElementById('deleteModal');
            var viewModal = document.getElementById('viewModal');
            if (event.target == delModal) delModal.style.display = 'none';
            if (event.target == viewModal) viewModal.style.display = 'none';
        }
    </script>
</asp:Content>