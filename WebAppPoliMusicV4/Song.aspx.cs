using System;
using System.Data;
using System.IO;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using System.Web;
using System.Web.UI;
using System.Xml.Serialization;
using System.Configuration;
using WebAppPoliMusicV4.Models;

namespace WebAppPoliMusicV4
{
    public partial class Song : System.Web.UI.Page
    {
        protected async void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try { BindData(); BindDataSet(); }
                catch (Exception ex)
                {
                    Trace.Warn("PoliMusic", "Error al consumir el WebService SOAP de canciones", ex);
                    lblMessage.Text = "No se pudo consumir el WebService SOAP. Verifique que WebServicePoliMusicV4 esté activo. " + HttpUtility.HtmlEncode(ex.Message);
                }
                await LoadSongsRestXmlAsync();
            }
        }

        private async Task LoadSongsRestXmlAsync()
        {
            var apiSongUrl = ConfigurationManager.AppSettings["ApiSongUrl"];
            if (string.IsNullOrWhiteSpace(apiSongUrl)) { lblRestMessage.Text = "Configure la dirección ApiSongUrl en Web.config."; return; }
            try
            {
                using (var client = new HttpClient())
                {
                    client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/xml"));
                    using (var response = await client.GetAsync(apiSongUrl))
                    {
                        response.EnsureSuccessStatusCode();
                        using (var stream = await response.Content.ReadAsStreamAsync())
                        {
                            var serializer = new XmlSerializer(typeof(SongModel[]));
                            var songs = serializer.Deserialize(stream) as SongModel[];
                            if (songs != null && songs.Length > 0)
                            {
                                gridViewSongRestXml.DataSource = songs;
                                gridViewSongRestXml.DataBind();
                                lblRestMessage.Text = string.Empty;
                            }
                            else
                            {
                                lblRestMessage.Text = "La Web API REST + XML respondió correctamente, pero no hay canciones registradas.";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Trace.Warn("PoliMusic", "Error al consumir REST+XML", ex);
                lblRestMessage.Text = "No se pudo consumir la Web API REST + XML. Verifique que el proyecto WebApiPoliMusicRestXMLV4 esté activo en " + HttpUtility.HtmlEncode(apiSongUrl) + ". " + HttpUtility.HtmlEncode(ex.Message);
            }
        }

        private void BindData()
        {
            var songs = new ServiceReferenceSong.WebServiceSongSoapClient().Read();
            if (songs != null && songs.Length > 0) { gridViewSong.DataSource = songs; gridViewSong.DataBind(); }
        }
        private void BindDataSet()
        {
            var data = new ServiceReferenceSong.WebServiceSongSoapClient().ReadDataSet();
            if (data != null && data.Tables.Count > 0 && data.Tables[0].Rows.Count > 0) { gridViewSong1.DataSource = data.Tables[0]; gridViewSong1.DataBind(); }
        }
    }
}
