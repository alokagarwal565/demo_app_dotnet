<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="AddCategory.aspx.cs" Inherits="AddCategory" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Add Product Category</h2>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" style="margin-bottom: 15px;">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <div style="max-width: 500px;">
        <div class="form-group">
            <label for="txtCategoryCode">Category Code:</label>
            <asp:TextBox ID="txtCategoryCode" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvCategoryCode" runat="server" 
                ControlToValidate="txtCategoryCode" 
                ErrorMessage="Category Code is required" 
                ForeColor="Red" 
                Display="Dynamic" />
        </div>

        <div class="form-group">
            <label for="txtCategoryName">Category Name:</label>
            <asp:TextBox ID="txtCategoryName" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvCategoryName" runat="server" 
                ControlToValidate="txtCategoryName" 
                ErrorMessage="Category Name is required" 
                ForeColor="Red" 
                Display="Dynamic" />
        </div>

        <div style="margin-top: 20px;">
            <asp:Button ID="btnSubmit" runat="server" Text="Submit" CssClass="btn" OnClick="btnSubmit_Click" />
            <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn" 
                style="background-color: #6c757d; margin-left: 10px;" 
                OnClick="btnCancel_Click" CausesValidation="false" />
        </div>
    </div>
</asp:Content>
