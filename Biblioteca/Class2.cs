using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Biblioteca
{
    public class GestionarMedicamentos
    {
        SqlConnection cn = new SqlConnection("Data Source=localhost;Initial Catalog=Farmacia2;Integrated Security=True;TrustServerCertificate=True;");

        public DataTable obtenerMedicamentos()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("ConsultarMed");
            cmd.Connection = cn;
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);

            try
            {
                da.Fill(dt);
            }
            catch (SqlException ex)
            {
                throw ex;
            }

            return dt;
        }

        public void AgregarMedicamento(string nom, string unidad, int contenido, string presentacion, float precio, int id)
        {
            SqlCommand cmd = new SqlCommand("InsertMed", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@NombreM", nom);
            cmd.Parameters.AddWithValue("@UnidadM", unidad);
            cmd.Parameters.AddWithValue("@Contenido", contenido);
            cmd.Parameters.AddWithValue("@Presentacion", presentacion);
            cmd.Parameters.AddWithValue("@PrecioU", precio);
            cmd.Parameters.AddWithValue("@ID_Lab", id);

            try
            {
                cn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                if (cn.State == ConnectionState.Open)
                {
                    cn.Close();
                }
            }
        }

        public void ActualizarMedicamento(int idMed, string nom, string unidad, int contenido, string presentacion, float precio, int idLab)
        {
            SqlCommand cmd = new SqlCommand("ActualizarMed", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ID_Med", idMed);
            cmd.Parameters.AddWithValue("@NombreM", nom);
            cmd.Parameters.AddWithValue("@UnidadM", unidad);
            cmd.Parameters.AddWithValue("@Contenido", contenido);
            cmd.Parameters.AddWithValue("@Presentacion", presentacion);
            cmd.Parameters.AddWithValue("@ID_Lab", idLab);
            cmd.Parameters.AddWithValue("@PrecioU", precio);

            try
            {
                cn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                if (cn.State == ConnectionState.Open)
                {
                    cn.Close();
                }
            }
        }

        public void EliminarMedicamento(int idMed)
        {
            SqlCommand cmd = new SqlCommand("EliminarMed", cn);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@ID_Med", idMed);

            try
            {
                cn.Open();
                cmd.ExecuteNonQuery();
            }
            catch (SqlException ex)
            {
                throw ex;
            }
            finally
            {
                cn.Close();
             
            }
        }
    }
}
  
   