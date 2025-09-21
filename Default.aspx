<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="text-align: center; margin-top: 50px;">
        <div class="dashboard-box">
            <h2>Dashboard</h2>
            <div class="dashboard-stats">
                <div class="stat-item">
                    <span class="stat-number" style="color: #3498db;">
                        <asp:Label ID="lblCategoryCount" runat="server" Text="0" />
                    </span>
                    <div class="stat-label">Product Categories</div>
                </div>
                <div class="stat-item">
                    <span class="stat-number" style="color: #27ae60;">
                        <asp:Label ID="lblProductCount" runat="server" Text="0" />
                    </span>
                    <div class="stat-label">Products</div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
