<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeFile="Categories.aspx.cs" Inherits="Categories" %>

<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <div style="margin-bottom: 20px;">
        <h2 style="display: inline-block; margin: 0;">Categories</h2>
        <asp:Button ID="btnAdd" runat="server" Text="Add" CssClass="btn" style="float: right; margin-top: 5px;" OnClick="btnAdd_Click" />
        <div style="clear: both;"></div>
    </div>

    <asp:Panel ID="pnlMessage" runat="server" Visible="false" style="margin-bottom: 15px;">
        <asp:Label ID="lblMessage" runat="server" />
    </asp:Panel>

    <asp:GridView ID="gvCategories" runat="server" CssClass="table" AutoGenerateColumns="false" 
                  OnRowCommand="gvCategories_RowCommand" OnRowDataBound="gvCategories_RowDataBound">
        <Columns>
            <asp:BoundField DataField="CategoryCode" HeaderText="Category Code" />
            <asp:BoundField DataField="CategoryName" HeaderText="Category Name" />
            <asp:TemplateField HeaderText="Edit">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkEdit" runat="server" 
                                   CommandName="EditCategory" 
                                   CommandArgument='<%# Eval("CategoryCode") %>'
                                   Text="Edit" />
                </ItemTemplate>
            </asp:TemplateField>
            <asp:TemplateField HeaderText="Delete">
                <ItemTemplate>
                    <asp:LinkButton ID="lnkDelete" runat="server" 
                                   CommandName="DeleteCategory" 
                                   CommandArgument='<%# Eval("CategoryCode") %>'
                                   Text="Delete"
                                   OnClientClick="return confirm('Are you sure you want to delete this category?');" />
                </ItemTemplate>
            </asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
