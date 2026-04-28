using API_Biblioteca.Autenticación;
using Microsoft.AspNetCore.Mvc;
using MySql.Data.MySqlClient;
using proyectoClinicaVitali.Models;
using System.Data;

namespace proyectoClinicaVitali.data
{
    public class HistorialQuery
    {
        private List<HistorialClinico> historialesClinicos;
        private ConexionBD conexionBD;
        public HistorialQuery()
        {
            historialesClinicos = new List<HistorialClinico>();
            conexionBD = new ConexionBD();
        }
        public List<HistorialClinico> GetHistorialClinicos()
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.obtenerTodosLosHistorialesClinicos", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            MySqlDataReader lector = comando.ExecuteReader();

            while (lector.Read())
            {
                string id = lector["id"].ToString();
                string idPaciente = lector["idPaciente"].ToString();
                string idMedico = lector["idMedico"].ToString();
                string diagnostico = lector["diagnostico"].ToString();
                string tratamiento = lector["tratamiento"].ToString();
                DateTime fechaConsulta = Convert.ToDateTime(lector["fechaConsulta"]);

                HistorialClinico historialClinico = new HistorialClinico(
                    id,
                    idPaciente,
                    idMedico,
                    diagnostico,
                    tratamiento,
                    fechaConsulta
                );

                historialesClinicos.Add(historialClinico);
            }

            lector.Close();
            conexionBD.CerrarConexion(conexion);

            return historialesClinicos;
        }
        public HistorialClinico BuscarHistorialClinico(string id)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.consultarHistorialClinicoPorId", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("p_id", id);

            MySqlDataReader lector = comando.ExecuteReader();

            lector.Read();

            HistorialClinico historialClinico = new HistorialClinico(
                lector["id"].ToString(),
                lector["idPaciente"].ToString(),
                lector["idMedico"].ToString(),
                lector["diagnostico"].ToString(),
                lector["tratamiento"].ToString(),
                Convert.ToDateTime(lector["fechaConsulta"]));

            lector.Close();
            conexionBD.CerrarConexion(conexion);
            return historialClinico;
        }

        public void AgregarHistorialClinico(HistorialClinico historialClinico)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.insertHistorialClinico", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("p_id", historialClinico.Id);
            comando.Parameters.AddWithValue("p_idPaciente", historialClinico.IdPaciente);
            comando.Parameters.AddWithValue("p_idMedico", historialClinico.IdMedico);
            comando.Parameters.AddWithValue("p_diagnostico", historialClinico.Diagnostico);
            comando.Parameters.AddWithValue("p_tratamiento", historialClinico.Tratamiento);
            comando.Parameters.AddWithValue("p_fechaConsulta", historialClinico.FechaConsulta);
            

            comando.ExecuteNonQuery();
            conexionBD.CerrarConexion(conexion);
        }

        public void ActualizarHistorialClinico (string id, HistorialClinico historialClinico)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.actualizarHistorialClinicoPorId", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("p_id", historialClinico.Id);
            comando.Parameters.AddWithValue("p_idPaciente", historialClinico.IdPaciente);
            comando.Parameters.AddWithValue("p_idMedico", historialClinico.IdMedico);
            comando.Parameters.AddWithValue("p_diagnostico", historialClinico.Diagnostico);
            comando.Parameters.AddWithValue("p_tratamiento", historialClinico.Tratamiento);
            comando.Parameters.AddWithValue("p_fechaConsulta", historialClinico.FechaConsulta);

            comando.ExecuteNonQuery();
            conexionBD.CerrarConexion(conexion);
        }

        public void EliminarHistoriaClinico (string id)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.eliminarHistorialClinicoPorId", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("p_id", id);

            comando.ExecuteNonQuery();
            conexionBD.CerrarConexion(conexion);
        }
    }
}
