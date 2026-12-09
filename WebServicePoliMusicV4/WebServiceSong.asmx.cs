using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using WebServicePoliMusicV4.Entities;

namespace WebServicePoliMusicV4
{
    /// <summary>
    /// Descripción breve de WebServiceSong
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // Para permitir que se llame a este servicio web desde un script, usando ASP.NET AJAX, quite la marca de comentario de la línea siguiente. 
    // [System.Web.Script.Services.ScriptService]
    public class WebServiceSong : System.Web.Services.WebService
    {
        [WebMethod]
        public DataSet ReadDataSet()
        {
            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SELECT * FROM TBL_SONG", conn))
                {
                    using (SqlDataAdapter sda = new SqlDataAdapter(cmd))
                    {
                        sda.Fill(ds);
                        return ds;
                    }
                }
            }
        }

        [WebMethod]
        public List<Song> Read()
        {
            List<Song> songs = new List<Song>();
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString))
            {
                conn.Open();
                // Se listan las columnas por nombre (no "SELECT *") para que el orden de las
                // columnas de la tabla no altere la lectura y para poder leer por ordinal.
                SqlCommand cmd = new SqlCommand("SELECT ID_SONG, SONG_NAME, SONG_PATH, PLAYS FROM TBL_SONG ORDER BY SONG_NAME", conn);
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    int iId = reader.GetOrdinal("ID_SONG");
                    int iName = reader.GetOrdinal("SONG_NAME");
                    int iPath = reader.GetOrdinal("SONG_PATH");
                    int iPlays = reader.GetOrdinal("PLAYS");
                    while (reader.Read())
                    {
                        Song song = new Song();
                        song.Id = reader.IsDBNull(iId) ? 0 : reader.GetInt32(iId);
                        song.Name = reader.IsDBNull(iName) ? string.Empty : reader.GetString(iName);
                        song.Path = reader.IsDBNull(iPath) ? string.Empty : reader.GetString(iPath);
                        // PLAYS es NULL-able en la base de datos: GetInt32 lanzaría excepción con un NULL.
                        song.Plays = reader.IsDBNull(iPlays) ? (int?)null : reader.GetInt32(iPlays);
                        songs.Add(song);
                    }
                }
            }
            return songs;
        }
        [WebMethod]
        public int Create(string name, string path)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO TBL_SONG (SONG_NAME, SONG_PATH) VALUES (@SONG_NAME, @SONG_PATH)", conn);
                cmd.Parameters.AddWithValue("@SONG_NAME", name);
                cmd.Parameters.AddWithValue("@SONG_PATH", path);
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected;
            }
        }
        [WebMethod]
        public int Update(int idSong, string name, string path)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("UPDATE TBL_SONG SET SONG_NAME = @SONG_NAME, SONG_PATH = @SONG_PATH WHERE ID_SONG = @ID_SONG", conn);
                cmd.Parameters.AddWithValue("@ID_SONG", idSong);
                cmd.Parameters.AddWithValue("@SONG_NAME", name);
                cmd.Parameters.AddWithValue("@SONG_PATH", path);
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected;
            }
        }
        [WebMethod]
        public int Delete(int idSong)
        {
            using (SqlConnection conn = new SqlConnection(ConfigurationManager.ConnectionStrings["BDD_PoliMusicConnectionString"].ConnectionString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM TBL_SONG WHERE ID_SONG = @ID_SONG", conn);
                cmd.Parameters.AddWithValue("@ID_SONG", idSong);
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected;
            }
        }

    }

}
