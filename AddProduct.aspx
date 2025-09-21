<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="AddProduct.aspx.cs" Inherits="AddProduct" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Add Product</h2>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" style="margin-bottom: 15px;">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <div style="max-width: 500px;">
        <div class="form-group">
            <label for="ddlCategory">Category:</label>
            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvCategory" runat="server" 
                ControlToValidate="ddlCategory" 
                ErrorMessage="Category is required" 
                ForeColor="Red" 
                Display="Dynamic" />
        </div>

        <div class="form-group">
            <label for="txtProductCode">Product Code:</label>
            <asp:TextBox ID="txtProductCode" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvProductCode" runat="server" 
                ControlToValidate="txtProductCode" 
                ErrorMessage="Product Code is required" 
                ForeColor="Red" 
                Display="Dynamic" />
        </div>

        <div class="form-group">
            <label for="txtProductName">Product Name:</label>
            <asp:TextBox ID="txtProductName" runat="server" CssClass="form-control" />
            <asp:RequiredFieldValidator ID="rfvProductName" runat="server" 
                ControlToValidate="txtProductName" 
                ErrorMessage="Product Name is required" 
                ForeColor="Red" 
                Display="Dynamic" />
        </div>

        <div class="form-group">
            <label for="txtQuantity">Quantity:</label>
            <asp:TextBox ID="txtQuantity" runat="server" CssClass="form-control" style="width: 100px;" />
            <asp:RequiredFieldValidator ID="rfvQuantity" runat="server" 
                ControlToValidate="txtQuantity" 
                ErrorMessage="Quantity is required" 
                ForeColor="Red" 
                Display="Dynamic" />
            <asp:RangeValidator ID="rvQuantity" runat="server" 
                ControlToValidate="txtQuantity" 
                Type="Integer" 
                MinimumValue="0" 
                MaximumValue="9999" 
                ErrorMessage="Quantity must be a positive number" 
                ForeColor="Red" 
                Display="Dynamic" />
        </div>

        <div class="form-group">
            <label for="txtUnitPrice">Unit Price:</label>
            <asp:TextBox ID="txtUnitPrice" runat="server" CssClass="form-control" style="width: 100px;" />
            <asp:RequiredFieldValidator ID="rfvUnitPrice" runat="server" 
                ControlToValidate="txtUnitPrice" 
                ErrorMessage="Unit Price is required" 
                ForeColor="Red" 
                Display="Dynamic" />
            <asp:RangeValidator ID="rvUnitPrice" runat="server" 
                ControlToValidate="txtUnitPrice" 
                Type="Double" 
                MinimumValue="0" 
                MaximumValue="9999.99" 
                ErrorMessage="Unit Price must be a positive number" 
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
