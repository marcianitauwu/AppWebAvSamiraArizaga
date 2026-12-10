<%@ Page Title="Canciones" Async="true" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Song.aspx.cs" Inherits="WebAppPoliMusicV4.Song" %>
<asp:Content ID="Content1" ContentPlaceHolderID="MainContent" runat="server">
    <h2>Canciones de PoliMusic de Samira Arizaga</h2>
    <p>Datos obtenidos de llamada a servicio REST + XML</p>
    <asp:Label ID="lblRestMessage" runat="server" CssClass="text-danger" role="status"></asp:Label>
    <asp:GridView ID="gridViewSongRestXml" runat="server" AutoGenerateColumns="true" CssClass="table table-striped table-bordered"></asp:GridView>
    <hr />
    <p>Datos obtenidos de llamada a servicio SOAP + XML</p>
    <asp:Label ID="lblMessage" runat="server" CssClass="text-danger" role="status"></asp:Label>
    <asp:GridView ID="gridViewSong" runat="server" CssClass="table table-striped table-bordered"></asp:GridView>
    <hr />
    <asp:GridView ID="gridViewSong1" runat="server" AutoGenerateColumns="False" DataKeyNames="ID_SONG" CssClass="table table-striped table-bordered">
        <Columns>
            <asp:TemplateField HeaderText="Id" HeaderStyle-HorizontalAlign="Left"><ItemTemplate><asp:Label ID="lblId" runat="server" Text='<%# Bind("ID_SONG") %>'></asp:Label></ItemTemplate></asp:TemplateField>
            <asp:TemplateField HeaderText="Song Name" HeaderStyle-HorizontalAlign="Left"><ItemTemplate><asp:Label ID="lblName" runat="server" Text='<%# Bind("SONG_NAME") %>'></asp:Label></ItemTemplate></asp:TemplateField>
            <asp:TemplateField HeaderText="Song File" HeaderStyle-HorizontalAlign="Left"><ItemTemplate><audio id="mp3PlayerHtml5" controls="controls" preload="none" src='<%# ResolveUrl(Convert.ToString(Eval("SONG_PATH"))) %>'>Tu navegador no soporta el elemento <code>audio</code>.</audio></ItemTemplate></asp:TemplateField>
        </Columns>
    </asp:GridView>
</asp:Content>
