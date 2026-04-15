<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="GSP_ManageApp.Login" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>GSP Hostel Management - Login</title>
    <meta charset="utf-8" />
    <meta name="viewport" content="width=device-width, initial-scale=1.0" />
    
    <style type="text/css">
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
        }

        body {
            font-family: 'Segoe UI', 'Arial', sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%); 
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
            position: relative;
        }

        body::before {
            content: "";
            position: fixed;
            top: 0;
            left: 0;
            width: 100%;
            height: 100%;
            background-image: url('Images/SSRGSP_Background.jpg');
            background-size: cover;
            background-position: center;
            background-repeat: no-repeat;
            opacity: 0.9;
            z-index: -1;
        }

        .login-container {
            display: flex;
            justify-content: center;
            align-items: center;
            min-height: 100vh;
            padding: 20px;
        }

        .login-panel {
            width: 550px;
            background: white;
            border-radius: 30px;
            box-shadow: 0 20px 40px rgba(0,0,0,0.2);
            padding: 30px;
            animation: fadeIn 0.5s ease;
        }

        @keyframes fadeIn {
            from { opacity: 0; transform: translateY(-20px); }
            to { opacity: 1; transform: translateY(0); }
        }

        .login-header {
            text-align: center;
            margin-bottom: 25px;
        }

        .login-header h2 {
            font-size: 28px;
            font-weight: bold;
            color: #0066cc;
        }

        .role-buttons {
            display: flex;
            gap: 15px;
            margin-bottom: 25px;
            background: #f0f0f0;
            padding: 8px;
            border-radius: 50px;
        }

        .role-btn {
            flex: 1;
            padding: 12px;
            border: none;
            border-radius: 40px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
            transition: all 0.3s ease;
            text-align: center;
        }

        .role-btn-warden {
            background: #0066cc;
            color: white;
        }

        .role-btn-admin {
            background: #6c757d;
            color: white;
        }

        .role-btn-student {
            background: #28a745;
            color: white;
        }

        .role-btn:hover {
            transform: translateY(-2px);
            box-shadow: 0 5px 15px rgba(0,0,0,0.2);
        }

        .form-group {
            margin-bottom: 20px;
        }

        .form-group label {
            display: block;
            margin-bottom: 8px;
            font-weight: 500;
            color: #333;
        }

        .input-wrapper {
            position: relative;
        }

        .form-control {
            width: 100%;
            padding: 12px 45px 12px 15px;
            border: 1px solid #ddd;
            border-radius: 8px;
            font-size: 14px;
            transition: all 0.3s;
        }

        .form-control:focus {
            outline: none;
            border-color: #0066cc;
            box-shadow: 0 0 5px rgba(0,102,204,0.3);
        }

        .toggle-password {
            position: absolute;
            right: 12px;
            top: 50%;
            transform: translateY(-50%);
            background: none;
            border: none;
            font-size: 18px;
            cursor: pointer;
            color: #999;
        }

        .btn-login {
            width: 100%;
            padding: 14px;
            background: #0066cc;
            color: white;
            border: none;
            border-radius: 8px;
            font-size: 16px;
            font-weight: bold;
            cursor: pointer;
            margin-top: 10px;
        }

        .btn-login:hover {
            background: #0052a3;
        }

        .action-buttons {
            display: flex;
            gap: 15px;
            margin-top: 15px;
        }

        .btn-clear {
            flex: 1;
            padding: 10px;
            border: none;
            border-radius: 8px;
            font-weight: bold;
            cursor: pointer;
            background: #6c757d;
            color: white;
        }

        .forget-link, .register-link {
            text-align: center;
            margin-top: 15px;
        }

        .forget-link a, .register-link a {
            color: #0066cc;
            text-decoration: none;
            cursor: pointer;
            font-size: 13px;
        }

        .forget-link a:hover, .register-link a:hover {
            text-decoration: underline;
        }

        .back-link {
            margin-bottom: 15px;
        }

        .back-link a {
            color: #0066cc;
            text-decoration: none;
            cursor: pointer;
        }

        .panel {
            display: none;
        }

        .panel.active {
            display: block;
        }

        .info-text {
            text-align: center;
            color: #666;
            font-size: 12px;
            margin: 10px 0;
        }

        .message-box {
            position: fixed;
            top: 20px;
            right: 20px;
            padding: 12px 20px;
            border-radius: 8px;
            display: none;
            z-index: 1000;
            animation: slideIn 0.3s ease;
        }

        @keyframes slideIn {
            from { transform: translateX(100%); opacity: 0; }
            to { transform: translateX(0); opacity: 1; }
        }

        .message-success {
            background: #28a745;
            color: white;
        }

        .message-error {
            background: #dc3545;
            color: white;
        }

        @media (max-width: 600px) {
            .login-panel {
                width: 95%;
                padding: 20px;
            }
            .role-buttons {
                flex-direction: column;
                border-radius: 20px;
            }
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <asp:ScriptManager ID="ScriptManager1" runat="server"></asp:ScriptManager>
        
        <div class="login-container">
            <div class="login-panel">
                
                <div class="login-header">
                    <h2>LOGIN HERE</h2>
                </div>

                <!-- Role Buttons -->
                <div class="role-buttons">
                    <asp:Button ID="btnWarden" runat="server" Text="WARDEN" CssClass="role-btn role-btn-warden" OnClick="btnWarden_Click" />
                    <asp:Button ID="btnAdmin" runat="server" Text="ADMIN" CssClass="role-btn role-btn-admin" OnClick="btnAdmin_Click" />
                    <asp:Button ID="btnStudent" runat="server" Text="STUDENT" CssClass="role-btn role-btn-student" OnClick="btnStudent_Click" />
                </div>

                <!-- Login Panel -->
                <div id="loginPanel" runat="server" class="panel active">
                    <div class="form-group">
                        <label>Username</label>
                        <div class="input-wrapper">
                            <asp:TextBox ID="txtUsername" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    <div class="form-group">
                        <label>Password</label>
                        <div class="input-wrapper">
                            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                            <button type="button" class="toggle-password" onclick="togglePassword('txtPassword')">👁️</button>
                        </div>
                    </div>
                    
                    <asp:Button ID="btnLogin" runat="server" Text="LOG IN" CssClass="btn-login" OnClick="btnLogin_Click" />
                    
                    <!-- Action Buttons - Exit Button Removed -->
                    <div class="action-buttons">
                        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn-clear" OnClick="btnClear_Click" />
                    </div>
                    
                    <!-- Forget Password Link -->
                    <div class="forget-link">
                        <a onclick="showForgetPanel()">Forget Password?</a>
                    </div>
                    
                    <!-- Register Link (Only visible for Student role) -->
                    <div id="registerLink" runat="server" class="register-link" style="display: none;">
                        <a onclick="showRegisterPanel()">New Student? Register Here</a>
                    </div>
                </div>

                <!-- Forget Password Panel -->
                <div id="forgetPanel" runat="server" class="panel">
                    <div class="back-link">
                        <a onclick="showLoginPanel()">← Back to Login</a>
                    </div>
                    <div class="login-header">
                        <h2 style="font-size: 20px;">RESET PASSWORD</h2>
                    </div>
                    <div class="info-text">
                        Enter your Email or Mobile Number to reset password
                    </div>
                    
                    <div class="form-group">
                        <label>Email or Mobile</label>
                        <div class="input-wrapper">
                            <asp:TextBox ID="txtFPEmail" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="form-group">
                        <label>New Password</label>
                        <div class="input-wrapper">
                            <asp:TextBox ID="txtFPNewPass" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                            <button type="button" class="toggle-password" onclick="togglePassword('txtFPNewPass')">👁️</button>
                        </div>
                    </div>
                    
                    <div class="form-group">
                        <label>Confirm Password</label>
                        <div class="input-wrapper">
                            <asp:TextBox ID="txtFPConfirmPass" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                            <button type="button" class="toggle-password" onclick="togglePassword('txtFPConfirmPass')">👁️</button>
                        </div>
                    </div>
                    
                    <asp:Button ID="btnReset" runat="server" Text="Reset Password" CssClass="btn-login" OnClick="btnReset_Click" />
                    
                    <div class="action-buttons" style="margin-top: 15px;">
                        <asp:Button ID="btnClearForget" runat="server" Text="Clear" CssClass="btn-clear" OnClick="btnClearForget_Click" />
                    </div>
                </div>

                <!-- Register Panel (Student Registration) -->
                <div id="registerPanel" runat="server" class="panel">
                    <div class="back-link">
                        <a onclick="showLoginPanelFromRegister()">← Back to Login</a>
                    </div>
                    <div class="login-header">
                        <h2 style="font-size: 20px;">STUDENT REGISTRATION</h2>
                    </div>
                    
                    <div class="form-group">
                        <label>Full Name</label>
                        <div class="input-wrapper">
                            <asp:TextBox ID="txtRegName" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="form-group">
                        <label>Mobile Number</label>
                        <div class="input-wrapper">
                            <asp:TextBox ID="txtRegMobile" runat="server" CssClass="form-control" MaxLength="10"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="form-group">
                        <label>Email</label>
                        <div class="input-wrapper">
                            <asp:TextBox ID="txtRegEmail" runat="server" CssClass="form-control" TextMode="Email"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="form-group">
                        <label>Username</label>
                        <div class="input-wrapper">
                            <asp:TextBox ID="txtRegUsername" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>
                    
                    <div class="form-group">
                        <label>Password</label>
                        <div class="input-wrapper">
                            <asp:TextBox ID="txtRegPassword" runat="server" CssClass="form-control" TextMode="Password"></asp:TextBox>
                            <button type="button" class="toggle-password" onclick="togglePassword('txtRegPassword')">👁️</button>
                        </div>
                    </div>
                    
                    <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn-login" OnClick="btnRegister_Click" />
                    
                    <div class="action-buttons" style="margin-top: 15px;">
                        <asp:Button ID="btnCancelRegister" runat="server" Text="Clear" CssClass="btn-clear" OnClick="btnCancelRegister_Click" />
                    </div>
                </div>

            </div>
        </div>

        <div id="messageBox" runat="server" class="message-box">
            <asp:Label ID="lblMessage" runat="server"></asp:Label>
        </div>

        <script type="text/javascript">
            function togglePassword(textboxId) {
                var txt = document.getElementById(textboxId);
                var btn = event.currentTarget;
                if (txt.type === 'password') {
                    txt.type = 'text';
                    btn.innerHTML = '🙈';
                    btn.style.color = '#0066cc';
                } else {
                    txt.type = 'password';
                    btn.innerHTML = '👁️';
                    btn.style.color = '#999';
                }
            }

            function showForgetPanel() {
                document.getElementById('<%= loginPanel.ClientID %>').classList.remove('active');
                document.getElementById('<%= forgetPanel.ClientID %>').classList.add('active');
                document.getElementById('<%= registerPanel.ClientID %>').classList.remove('active');
            }

            function showLoginPanel() {
                document.getElementById('<%= forgetPanel.ClientID %>').classList.remove('active');
                document.getElementById('<%= registerPanel.ClientID %>').classList.remove('active');
                document.getElementById('<%= loginPanel.ClientID %>').classList.add('active');
            }

            function showRegisterPanel() {
                document.getElementById('<%= loginPanel.ClientID %>').classList.remove('active');
                document.getElementById('<%= forgetPanel.ClientID %>').classList.remove('active');
                document.getElementById('<%= registerPanel.ClientID %>').classList.add('active');
            }

            function showLoginPanelFromRegister() {
                document.getElementById('<%= registerPanel.ClientID %>').classList.remove('active');
                document.getElementById('<%= loginPanel.ClientID %>').classList.add('active');
            }

            function showMessage(message, isSuccess) {
                var msgBox = document.getElementById('<%= messageBox.ClientID %>');
                var lblMsg = document.getElementById('<%= lblMessage.ClientID %>');
                if (msgBox && lblMsg) {
                    lblMsg.innerHTML = message;
                    msgBox.style.display = 'block';
                    msgBox.className = 'message-box ' + (isSuccess ? 'message-success' : 'message-error');
                    setTimeout(function () { msgBox.style.display = 'none'; }, 3000);
                } else {
                    alert(message);
                }
            }
        </script>
    </form>
</body>
</html>