using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebAppPoliMusicV4
{
    public partial class Song : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                try
                {
                    BindData();
                    BindDataSet();
                }
                catch (Exception ex)
                {
                    // Si el WebService no está levantado (o la BD no responde) se informa en pantalla
                    // en lugar de mostrar la pantalla amarilla de error de ASP.NET.
                    Trace.Warn("PoliMusic", "Error al consumir el WebService de canciones", ex);
                    lblMessage.Text = "No se pudo consumir el WebService de canciones. " +
                                      "Verifique que el proyecto WebServicePoliMusicV4 esté en ejecución " +
                                      "(http://localhost:61205/WebServiceSong.asmx). Detalle: " +
                                      HttpUtility.HtmlEncode(ex.Message);
                }
            }
        }

        private void BindData()
        {
            ServiceReferenceSong.Song[] songs = new ServiceReferenceSong.WebServiceSongSoapClient().Read();
            if (songs != null && songs.Length > 0)
            {
                gridViewSong.DataSource = songs;
                gridViewSong.DataBind();
            }
        }

        private void BindDataSet()
        {
            DataTable dtSong = new ServiceReferenceSong.WebServiceSongSoapClient().ReadDataSet().Tables[0];
            if (dtSong != null && dtSong.Rows.Count > 0)
            {
                gridViewSong1.DataSource = dtSong;
                gridViewSong1.DataBind();
            }
        }
    }
}
