<%@ Page Title="My Orders"
    Language="C#"
    MasterPageFile="~/Site.Master"
    AutoEventWireup="true"
    CodeBehind="MyOrders.aspx.cs"
    Inherits="OnlineShoppingCentreWebForm.MyOrders"
    Async="true" %>


<asp:Content ID="MyOrdersContent" ContentPlaceHolderID="MainContent" runat="server">

    <div class="my-orders-page">
        <div class="orders-heading">
            <div>
                <h1>My Orders</h1>
                <p>View and track your previous purchases.</p>
            </div>
            <a href="<%= ResolveUrl("~/Products.aspx") %>" class="orders-continue-link">
                Continue Shopping
            </a>
        </div>

        <asp:Panel ID="pnlError" runat="server"
            CssClass="orders-alert orders-alert-error" Visible="false">
            <asp:Literal ID="litError" runat="server" />
        </asp:Panel>

        <asp:Panel ID="pnlEmpty" runat="server"
            CssClass="orders-empty" Visible="false">
            <div class="orders-empty-icon">
                <i class="bi bi-bag"></i>
            </div>
            <h3>No orders yet</h3>
            <p>Your orders will appear here after you complete a purchase.</p>
            <a href="<%= ResolveUrl("~/Products.aspx") %>" class="orders-primary-button">
                Start Shopping
            </a>
        </asp:Panel>

        <asp:Panel ID="pnlOrders" runat="server" Visible="false">
            <div class="orders-table-card">
                <div class="orders-table-responsive">
                    <table class="orders-table">
                        <thead>
                            <tr>
                                <th>Order Ref.</th>
                                <th>Ordered Date</th>
                                <th>Total Items</th>
                                <th>Total Amount</th>
                                <th>Status</th>
                                <th class="text-end">Action</th>
                            </tr>
                        </thead>
                        <tbody>
                            <asp:Repeater ID="rptOrders" runat="server">
                                <ItemTemplate>
                                    <tr>
                                        <td>
                                            <span class="order-reference">
                                                #<%# Eval("OrderId") %>
                                            </span>
                                        </td>
                                        <td>
                                            <span class="order-date">
                                                <%# Eval("OrderedDate", "{0:dd MMM yyyy}") %>
                                            </span>
                                            <small class="order-time">
                                                <%# Eval("OrderedDate", "{0:hh:mm tt}") %>
                                            </small>
                                        </td>
                                        <td><%# Eval("TotalItems") %></td>
                                        <td class="order-amount">
                                            <%# Eval("TotalAmount", "{0}") %>
                                        </td>
                                        <td>
                                            <span class='<%# GetStatusCss(Eval("Status")) %>'>
                                                <%# Server.HtmlEncode(Convert.ToString(Eval("Status"))) %>
                                            </span>
                                        </td>
                                        <td class="text-end">
                                            <a class="orders-view-button"
                                               href='<%# ResolveUrl("~/MyOrders/Details/" + Eval("OrderId")) %>'>
                                                View Details
                                                <i class="bi bi-arrow-right"></i>
                                            </a>
                                        </td>
                                    </tr>
                                </ItemTemplate>
                            </asp:Repeater>
                        </tbody>
                    </table>
                </div>
            </div>

            <div class="orders-pagination">
                <asp:HyperLink ID="lnkPrevious" runat="server"
                    CssClass="pagination-link">
                    <i class="bi bi-chevron-left"></i> Previous
                </asp:HyperLink>

                <asp:Label ID="lblPageInfo" runat="server"
                    CssClass="pagination-info" />

                <asp:HyperLink ID="lnkNext" runat="server"
                    CssClass="pagination-link">
                    Next <i class="bi bi-chevron-right"></i>
                </asp:HyperLink>
            </div>
        </asp:Panel>
    </div>

</asp:Content>
