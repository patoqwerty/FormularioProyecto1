using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using System.Data;

namespace Biblioteca
{
    public class GestionarLaboratorios
    {
        SqlConnection cn = new SqlConnection("Data Source=localhost;Initial Catalog=Farmacia2;Integrated Security=True;TrustServerCertificate=True;");

        public DataTable obtenerLaboratorios()
        {
            DataTable dt = new DataTable();
            SqlCommand cmd = new SqlCommand("ConsultarLab");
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

        public void AgregarLaboratorio(string nom, string contacto, string telefono)
        {
            SqlCommand cmd = new SqlCommand("InsertLab", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@Nom", nom);
            cmd.Parameters.AddWithValue("@Cont", contacto);
            cmd.Parameters.AddWithValue("@Tel", telefono);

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

        public void ActualizarLaboratorio(int idLab, string nom, string contacto, string telefono)
        {
            SqlCommand cmd = new SqlCommand("ActualizarLab", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ID_Lab", idLab);
            cmd.Parameters.AddWithValue("@Nom", nom);
            cmd.Parameters.AddWithValue("@Cont", contacto);
            cmd.Parameters.AddWithValue("@Tel", telefono);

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

        public void EliminarLaboratorio(int idLab)
        {
            SqlCommand cmd = new SqlCommand("EliminarLab", cn);
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.AddWithValue("@ID_Lab", idLab);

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
    }
}
