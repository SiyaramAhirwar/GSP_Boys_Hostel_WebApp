<%@ Page Title="Reports" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs" Inherits="GSP_ManageApp.Reports" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <style type="text/css">
        /* Statistics Cards */
        .stats-container {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
            gap: 15px;
            margin-bottom: 25px;
        }

        .stat-card {
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            border-radius: 10px;
            padding: 15px;
            color: white;
            display: flex;
            justify-content: space-between;
            align-items: center;
            transition: transform 0.3s;
        }

        .stat-card:hover {
            transform: translateY(-3px);
        }

        .stat-info h4 {
            font-size: 12px;
            opacity: 0.9;
            margin-bottom: 5px;
        }

        .stat-number {
            font-size: 24px;
            font-weight: bold;
        }

        .stat-icon {
            font-size: 36px;
            opacity: 0.8;
        }

        /* Filter Panel */
        .filter-panel {
            background: white;
            border-radius: 10px;
            padding: 20px;
            margin-bottom: 25px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.05);
        }

        .filter-row {
            display: flex;
            gap: 20px;
            flex-wrap: wrap;
            align-items: flex-end;
        }

        .filter-group {
            flex: 1;
            min-width: 180px;
        }

        .filter-group label {
            display: block;
            margin-bottom: 5px;
            font-weight: 500;
            color: #555;
            font-size: 12px;
        }

        .filter-group select, .filter-group input {
            width: 100%;
            padding: 8px 12px;
            border: 1px solid #ddd;
            border-radius: 5px;
            font-size: 14px;
        }

        /* Buttons */
        .btn {
            padding: 8px 20px;
            border: none;
            border-radius: 5px;
            cursor: pointer;
            font-weight: bold;
            transition: all 0.3s;
        }

        .btn-primary { background: #3498db; color: white; }
        .btn-success { background: #2ecc71; color: white; }
        .btn-info { background: #1abc9c; color: white; }
        .btn-warning { background: #f1c40f; color: white; }
        .btn-secondary { background: #95a5a6; color: white; }

        .btn:hover {
            transform: translateY(-2px);
            opacity: 0.9;
        }

        .action-buttons {
            display: flex;
            gap: 10px;
            margin-top: 15px;
            justify-content: flex-end;
        }

        /* Report Display */
        .report-panel {
            background: white;
            border-radius: 10px;
            padding: 20px;
            box-shadow: 0 2px 5px rgba(0,0,0,0.05);
            overflow-x: auto;
        }

        .report-title {
            font-size: 18px;
            font-weight: bold;
            color: #2c3e50;
            margin-bottom: 15px;
            padding-bottom: 10px;
            border-bottom: 2px solid #3498db;
        }

        .report-grid {
            width: 100%;
            border-collapse: collapse;
        }

        .report-grid th {
            background: #34495e;
            color: white;
            padding: 10px;
            text-align: left;
            font-weight: 500;
            font-size: 13px;
        }

        .report-grid td {
            padding: 8px 10px;
            border-bottom: 1px solid #ecf0f1;
            font-size: 12px;
        }

        .report-grid tr:hover {
            background: #f8f9fa;
        }

        .report-grid tr.alternate {
            background: #f9f9f9;
        }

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
            width: 500px;
            margin: 15% auto;
            padding: 25px;
            border-radius: 10px;
            text-align: center;
        }

        .modal-footer {
            margin-top: 20px;
            display: flex;
            gap: 10px;
            justify-content: center;
        }

        /* Loading Overlay */
        .loading-overlay {
            display: none;
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background: rgba(0,0,0,0.7);
            z-index: 1002;
            justify-content: center;
            align-items: center;
        }

        .loading-spinner {
            background: white;
            padding: 30px;
            border-radius: 10px;
            text-align: center;
        }

        .spinner {
            border: 4px solid #f3f3f3;
            border-top: 4px solid #3498db;
            border-radius: 50%;
            width: 40px;
            height: 40px;
            animation: spin 1s linear infinite;
            margin: 0 auto 15px;
        }

        @keyframes spin {
            0% { transform: rotate(0deg); }
            100% { transform: rotate(360deg); }
        }

        @media (max-width: 768px) {
            .stats-container {
                grid-template-columns: repeat(2, 1fr);
            }
            .filter-row {
                flex-direction: column;
            }
            .filter-group {
                width: 100%;
            }
            .action-buttons {
                flex-wrap: wrap;
            }
        }
    </style>

    <!-- Statistics Cards -->
    <div class="stats-container" id="statsContainer" runat="server">
        <div class="stat-card" style="background: linear-gradient(135deg, #3498db, #2980b9);">
            <div class="stat-info">
                <h4>Total Students</h4>
                <div class="stat-number"><asp:Label ID="lblTotalStudents" runat="server" Text="0"></asp:Label></div>
            </div>
            <div class="stat-icon">👥</div>
        </div>
        <div class="stat-card" style="background: linear-gradient(135deg, #2ecc71, #27ae60);">
            <div class="stat-info">
                <h4>Total Wardens</h4>
                <div class="stat-number"><asp:Label ID="lblTotalWardens" runat="server" Text="0"></asp:Label></div>
            </div>
            <div class="stat-icon">👤</div>
        </div>
        <div class="stat-card" style="background: linear-gradient(135deg, #9b59b6, #8e44ad);">
            <div class="stat-info">
                <h4>Total Rooms</h4>
                <div class="stat-number"><asp:Label ID="lblTotalRooms" runat="server" Text="0"></asp:Label></div>
            </div>
            <div class="stat-icon">🏠</div>
        </div>
        <div class="stat-card" style="background: linear-gradient(135deg, #f39c12, #e67e22);">
            <div class="stat-info">
                <h4>Allocations</h4>
                <div class="stat-number"><asp:Label ID="lblTotalAllocations" runat="server" Text="0"></asp:Label></div>
            </div>
            <div class="stat-icon">📋</div>
        </div>
        <div class="stat-card" style="background: linear-gradient(135deg, #1abc9c, #16a085);">
            <div class="stat-info">
                <h4>Available Rooms</h4>
                <div class="stat-number"><asp:Label ID="lblAvailableRooms" runat="server" Text="0"></asp:Label></div>
            </div>
            <div class="stat-icon">✅</div>
        </div>
        <div class="stat-card" style="background: linear-gradient(135deg, #e74c3c, #c0392b);">
            <div class="stat-info">
                <h4>Occupied Rooms</h4>
                <div class="stat-number"><asp:Label ID="lblOccupiedRooms" runat="server" Text="0"></asp:Label></div>
            </div>
            <div class="stat-icon">🔴</div>
        </div>
        <div class="stat-card" style="background: linear-gradient(135deg, #f1c40f, #f39c12);">
            <div class="stat-info">
                <h4>Complaints</h4>
                <div class="stat-number"><asp:Label ID="lblTotalComplaints" runat="server" Text="0"></asp:Label></div>
            </div>
            <div class="stat-icon">⚠️</div>
        </div>
    </div>

    <!-- Filter Panel -->
    <div class="filter-panel">
        <div class="filter-row">
            <div class="filter-group">
                <label>Select Report</label>
                <asp:DropDownList ID="ddlReportType" runat="server" CssClass="form-control" AutoPostBack="True" OnSelectedIndexChanged="ddlReportType_SelectedIndexChanged">
                    <asp:ListItem Value="0">Student Details Report</asp:ListItem>
                    <asp:ListItem Value="1">Room Allocation Report</asp:ListItem>
                    <asp:ListItem Value="2">Room Status Report</asp:ListItem>
                    <asp:ListItem Value="3">Warden Details Report</asp:ListItem>
                    <asp:ListItem Value="4">Vacant Rooms Report</asp:ListItem>
                    <asp:ListItem Value="5">Student by Room Report</asp:ListItem>
                    <asp:ListItem Value="6">Complaints Report</asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="filter-group">
                <label>From Date</label>
                <asp:TextBox ID="txtFromDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="filter-group">
                <label>To Date</label>
                <asp:TextBox ID="txtToDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
            </div>
            <div class="filter-group">
                <label>&nbsp;</label>
                <asp:Button ID="btnGenerateReport" runat="server" Text="📊 Generate Report" CssClass="btn btn-primary" OnClick="btnGenerateReport_Click" />
            </div>
        </div>
        <div class="action-buttons">
            <asp:Button ID="btnPrintReport" runat="server" Text="🖨️ Print Report" CssClass="btn btn-info" OnClick="btnPrintReport_Click" />
            <asp:Button ID="btnExportExcel" runat="server" Text="📎 Export Excel" CssClass="btn btn-success" OnClick="btnExportExcel_Click" />
        </div>
    </div>

    <!-- Report Display Panel -->
    <div class="report-panel">
        <div class="report-title">
            <asp:Label ID="lblReportTitle" runat="server" Text="Report Details"></asp:Label>
        </div>
        <div style="overflow-x: auto;">
            <asp:GridView ID="grdReport" runat="server" CssClass="report-grid" AutoGenerateColumns="True" 
                GridLines="None" ShowHeaderWhenEmpty="True" EmptyDataText="No data found. Please generate a report."
                OnRowDataBound="grdReport_RowDataBound">
                <AlternatingRowStyle CssClass="alternate" />
            </asp:GridView>
        </div>
    </div>

    <!-- Loading Overlay -->
    <div id="loadingOverlay" class="loading-overlay">
        <div class="loading-spinner">
            <div class="spinner"></div>
            <p>Loading report...</p>
        </div>
    </div>

    <!-- Print Modal -->
    <div id="printModal" class="modal" style="display:none;">
        <div class="modal-content">
            <h3>🖨️ Print Report</h3>
            <p>Preparing report for printing...</p>
            <div class="modal-footer">
                <asp:Button ID="btnConfirmPrint" runat="server" Text="Print" CssClass="btn btn-primary" OnClick="btnConfirmPrint_Click" />
                <button type="button" class="btn btn-secondary" onclick="closePrintModal()">Cancel</button>
            </div>
        </div>
    </div>

    <script type="text/javascript">
        function showLoading() {
            document.getElementById('loadingOverlay').style.display = 'flex';
        }

        function hideLoading() {
            document.getElementById('loadingOverlay').style.display = 'none';
        }

        function openPrintModal() {
            document.getElementById('printModal').style.display = 'block';
        }

        function closePrintModal() {
            document.getElementById('printModal').style.display = 'none';
        }

        window.onclick = function(event) {
            var modal = document.getElementById('printModal');
            if (event.target == modal) {
                modal.style.display = 'none';
            }
        }
    </script>
</asp:Content>