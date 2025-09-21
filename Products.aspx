<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Products.aspx.cs" Inherits="Products" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="margin-bottom: 20px;">
        <h2 style="display: inline-block; margin: 0;">Products</h2>
        <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn" style="float: right; margin-top: 5px;" OnClick="btnAdd_Click" />
        <div style="clear: both;"></div>
    </div>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" style="margin-bottom: 15px;">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <asp:GridView ID="gvProducts" runat="server" CssClass="table" AutoGenerateColumns="false" 
                  OnRowCommand="gvProducts_RowCommand" OnRowDataBound="gvProducts_RowDataBound">
        <Columns>
            <asp:BoundField DataField="ProductCode" HeaderText="Product Code" />
            <asp:BoundField DataField="CategoryCode" HeaderText="Category Code" />
            <asp:BoundField DataField="ProductName" HeaderText="Product Name" />
            <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
            <asp:BoundField DataField="UnitPrice" HeaderText="Unit Price" DataFormatString="{0:C}" />
            <asp:TemplateField HeaderText="Edit">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkEdit" runat="server" 
                                   CommandName="EditProduct" 
                                   CommandArgument='<%# Eval("ProductCode") %>'
                                   Text="Edit" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Delete">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkDelete" runat="server" 
                                   CommandName="DeleteProduct" 
                                   CommandArgument='<%# Eval("ProductCode") %>'
                                   Text="Delete"
                                   OnClientClick="return confirm('Are you sure you want to delete this product?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
