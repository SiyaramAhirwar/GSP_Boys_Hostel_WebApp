<%@ Page Title="Student Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="StudentDashboard.aspx.cs" Inherits="GSP_ManageApp.StudentDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    
    <style type="text/css">
        .stats-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(240px, 1fr));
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
            cursor: pointer;
        }
        .stat-card:hover { transform: translateY(-5px); }
        .stat-info h3 { font-size: 14px; opacity: 0.9; margin-bottom: 10px; }
        .stat-info .number { font-size: 32px; font-weight: bold; }
        .stat-icon { font-size: 48px; opacity: 0.8; }
        .card-blue { background: linear-gradient(135deg, #3498db, #2980b9); }
        .card-green { background: linear-gradient(135deg, #2ecc71, #27ae60); }
        .card-purple { background: linear-gradient(135deg, #9b59b6, #8e44ad); }
        .card-orange { background: linear-gradient(135deg, #e67e22, #d35400); }
        
        .charts-section { margin-top: 30px; }
        .section-title {
            font-size: 20px;
            font-weight: bold;
            color: #333;
            margin-bottom: 20px;
            padding-bottom: 10px;
            border-bottom: 2px solid #ff6b35;
            display: inline-block;
        }
        .charts-grid {
            display: grid;
            grid-template-columns: repeat(auto-fit, minmax(450px, 1fr));
            gap: 20px;
            margin-top: 20px;
        }
        .chart-card {
            background: white;
            border-radius: 10px;
            box-shadow: 0 2px 10px rgba(0,0,0,0.1);
            padding: 15px;
            transition: transform 0.3s;
            min-height: 350px;
        }
        .chart-card:hover {
            transform: translateY(-3px);
            box-shadow: 0 5px 20px rgba(0,0,0,0.15);
        }
        .chart-title {
            font-size: 16px;
            font-weight: bold;
            color: #2c3e50;
            margin-bottom: 15px;
            padding-bottom: 10px;
            border-bottom: 2px solid #ecf0f1;
            text-align: center;
        }
        .chart-container { 
            min-height: 280px; 
            position: relative;
            width: 100%;
        }
        canvas { 
            max-width: 100%; 
            height: auto;
            max-height: 250px;
        }
        
        .data-table {
            width: 100%;
            border-collapse: collapse;
            margin-top: 15px;
        }
        .data-table th {
            background: #f8f9fa;
            padding: 12px;
            text-align: left;
            font-weight: bold;
            color: #333;
            border-bottom: 2px solid #dee2e6;
        }
        .data-table td {
            padding: 12px;
            border-bottom: 1px solid #dee2e6;
            color: #666;
        }
        .data-table tr:hover { background: #f8f9fa; }
        
        .status-pending { background: #f1c40f; color: #333; padding: 4px 10px; border-radius: 20px; font-size: 12px; font-weight: bold; display: inline-block; }
        .status-resolved { background: #2ecc71; color: white; padding: 4px 10px; border-radius: 20px; font-size: 12px; font-weight: bold; display: inline-block; }
        .status-inprogress { background: #3498db; color: white; padding: 4px 10px; border-radius: 20px; font-size: 12px; font-weight: bold; display: inline-block; }
        
        .refresh-btn {
            background: #3498db;
            color: white;
            border: none;
            padding: 8px 20px;
            border-radius: 20px;
            cursor: pointer;
            margin-left: 15px;
            font-size: 14px;
        }
        .refresh-btn:hover { background: #2980b9; }
        
        .no-data {
            text-align: center;
            padding: 50px;
            color: #999;
            font-size: 16px;
        }
        
        @media (max-width: 768px) {
            .stats-grid { grid-template-columns: 1fr; }
            .charts-grid { grid-template-columns: 1fr; }
        }
    </style>

    <!-- Stats Cards -->
    <div class="stats-grid">
        <div class="stat-card card-blue">
            <div class="stat-info">
                <h3>Total Students</h3>
                <div class="number"><asp:Label ID="lblTotalStudents" runat="server" Text="0"></asp:Label></div>
            </div>
            <div class="stat-icon">👥</div>
        </div>
        <div class="stat-card card-green">
            <div class="stat-info">
                <h3>Available Rooms</h3>
                <div class="number"><asp:Label ID="lblAvailableRooms" runat="server" Text="0"></asp:Label></div>
            </div>
            <div class="stat-icon">✅</div>
        </div>
        <div class="stat-card card-purple">
            <div class="stat-info">
                <h3>Total Rooms</h3>
                <div class="number"><asp:Label ID="lblTotalRooms" runat="server" Text="0"></asp:Label></div>
            </div>
            <div class="stat-icon">🏠</div>
        </div>
        <div class="stat-card card-orange">
            <div class="stat-info">
                <h3>My Pending Complaints</h3>
                <div class="number"><asp:Label ID="lblPendingComplaints" runat="server" Text="0"></asp:Label></div>
            </div>
            <div class="stat-icon">📋</div>
        </div>
    </div>

    <!-- Charts Section -->
    <div class="charts-section">
        <div style="display: flex; align-items: center; justify-content: space-between;">
            <h3 class="section-title">📊 My Dashboard Analytics</h3>
            <asp:Button ID="btnRefresh" runat="server" Text="🔄 Refresh" CssClass="refresh-btn" OnClick="btnRefresh_Click" />
        </div>
        <div class="charts-grid">
            <div class="chart-card">
                <div class="chart-title">🏠 My Room Allocation Status</div>
                <div class="chart-container">
                    <canvas id="allocationChart" width="400" height="250"></canvas>
                </div>
            </div>
            <div class="chart-card">
                <div class="chart-title">📊 Overall Room Status Distribution</div>
                <div class="chart-container">
                    <canvas id="roomStatusChart" width="400" height="250"></canvas>
                </div>
            </div>
            <div class="chart-card">
                <div class="chart-title">🏢 Available Rooms by Type</div>
                <div class="chart-container">
                    <canvas id="availableRoomsChart" width="400" height="250"></canvas>
                </div>
            </div>
            <div class="chart-card">
                <div class="chart-title">📝 My Complaints Status</div>
                <div class="chart-container">
                    <canvas id="complaintsChart" width="400" height="250"></canvas>
                </div>
            </div>
        </div>
    </div>

    <!-- My Complaints Table -->
    <div style="margin-top: 30px;">
        <h3 class="section-title">📋 My Complaints History</h3>
        <asp:GridView ID="grdRecentStudents" runat="server" CssClass="data-table" AutoGenerateColumns="False" 
            GridLines="None" ShowHeaderWhenEmpty="True" EmptyDataText="No complaints found">
            <Columns>
                <asp:BoundField DataField="ComplaintID" HeaderText="ID" ItemStyle-Width="50px" />
                <asp:BoundField DataField="ComplaintType" HeaderText="Type" ItemStyle-Width="120px" />
                <asp:BoundField DataField="Description" HeaderText="Description" />
                <asp:BoundField DataField="ComplaintDate" HeaderText="Date" DataFormatString="{0:dd/MM/yyyy}" ItemStyle-Width="100px" />
                <asp:TemplateField HeaderText="Status" ItemStyle-Width="100px">
                    <ItemTemplate>
                        <span class='status-<%# Eval("Status").ToString().ToLower() %>'>
                            <%# Eval("Status") %>
                        </span>
                    </ItemTemplate>
                </asp:TemplateField>
            </Columns>
        </asp:GridView>
    </div>

    <!-- Chart.js Library -->
    <script src="https://cdnjs.cloudflare.com/ajax/libs/Chart.js/3.9.1/chart.min.js"></script>
    
    <script type="text/javascript">
        let allocationChart = null;
        let roomStatusChart = null;
        let availableRoomsChart = null;
        let complaintsChart = null;

        function loadCharts() {
            console.log("loadCharts() called");

            var allocationData = window.chartData ? window.chartData.allocation : null;
            var roomStatusData = window.chartData ? window.chartData.roomStatus : null;
            var availableRoomsData = window.chartData ? window.chartData.availableRooms : null;
            var complaintsData = window.chartData ? window.chartData.complaints : null;

            console.log("Complaints Data:", complaintsData);

            // Chart 1: Allocation Status
            var ctx1 = document.getElementById('allocationChart');
            if (ctx1 && allocationData && allocationData.values && allocationData.values.length > 0) {
                if (allocationChart) allocationChart.destroy();
                allocationChart = new Chart(ctx1, {
                    type: 'doughnut',
                    data: { labels: allocationData.labels, datasets: [{ data: allocationData.values, backgroundColor: ['#2ecc71', '#e74c3c'], borderWidth: 0 }] },
                    options: { responsive: true, maintainAspectRatio: true, plugins: { legend: { position: 'bottom' } } }
                });
            }

            // Chart 2: Room Status
            var ctx2 = document.getElementById('roomStatusChart');
            if (ctx2 && roomStatusData && roomStatusData.values && roomStatusData.values.length > 0) {
                if (roomStatusChart) roomStatusChart.destroy();
                roomStatusChart = new Chart(ctx2, {
                    type: 'bar',
                    data: { labels: roomStatusData.labels, datasets: [{ label: 'Number of Rooms', data: roomStatusData.values, backgroundColor: '#3498db', borderRadius: 5 }] },
                    options: { responsive: true, maintainAspectRatio: true, scales: { y: { beginAtZero: true, stepSize: 1 } } }
                });
            }

            // Chart 3: Available Rooms by Type
            var ctx3 = document.getElementById('availableRoomsChart');
            if (ctx3 && availableRoomsData && availableRoomsData.values && availableRoomsData.values.length > 0) {
                if (availableRoomsChart) availableRoomsChart.destroy();
                availableRoomsChart = new Chart(ctx3, {
                    type: 'bar',
                    data: { labels: availableRoomsData.labels, datasets: [{ label: 'Available Rooms', data: availableRoomsData.values, backgroundColor: '#2ecc71', borderRadius: 5 }] },
                    options: { responsive: true, maintainAspectRatio: true, scales: { y: { beginAtZero: true, stepSize: 1 } } }
                });
            }

            // Chart 4: Complaints Status
            var ctx4 = document.getElementById('complaintsChart');
            if (ctx4 && complaintsData && complaintsData.values && complaintsData.values.length > 0) {
                if (complaintsChart) complaintsChart.destroy();

                var filteredLabels = [];
                var filteredValues = [];
                for (var i = 0; i < complaintsData.labels.length; i++) {
                    if (complaintsData.values[i] > 0 && complaintsData.labels[i] !== 'No Complaints') {
                        filteredLabels.push(complaintsData.labels[i]);
                        filteredValues.push(complaintsData.values[i]);
                    }
                }

                if (filteredValues.length > 0) {
                    complaintsChart = new Chart(ctx4, {
                        type: 'pie',
                        data: { labels: filteredLabels, datasets: [{ data: filteredValues, backgroundColor: ['#f1c40f', '#2ecc71', '#3498db', '#e74c3c'], borderWidth: 0 }] },
                        options: { responsive: true, maintainAspectRatio: true, plugins: { legend: { position: 'bottom' } } }
                    });
                }
            }
        }

        document.addEventListener('DOMContentLoaded', function () {
            setTimeout(function () {
                if (window.chartData) loadCharts();
            }, 500);
        });
    </script>
</asp:Content>