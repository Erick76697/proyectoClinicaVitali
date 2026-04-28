using APIGestionClinicaVitali.Models;
using MySql.Data.MySqlClient;
using proyectoClinicaVitali.data;
using System.Data;
using System.Text.Json;

    namespace APIGestionClinicaVitali.Data
    {
        public class citaMedicaQuery
        {

        private List<CitaMedica> citas;
        private ConexionBD conexionBD;
        public citaMedicaQuery()
        {
            citas = new List<CitaMedica>();
            conexionBD = new ConexionBD();
        }


        public List<CitaMedica> GetCitas()
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.obtenerTodasLasCitas", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            MySqlDataReader lector = comando.ExecuteReader();

            while (lector.Read())
            {
                string id = lector["id"].ToString();
                string idPaciente = lector["idPaciente"].ToString();
                string idMedico = lector["idMedico"].ToString();
                DateTime fecha = Convert.ToDateTime(lector["fecha"]);
                string hora = lector["hora"].ToString();
                string especialidad = lector["especialidad"].ToString();
                string estado = lector["estado"].ToString();

                CitaMedica cita = new CitaMedica(
                    id,
                    idPaciente,
                    idMedico,
                    fecha,
                    hora,
                    especialidad,
                    estado
                );

                citas.Add(cita);
            }
            lector.Close();
            conexionBD.CerrarConexion(conexion);
            return citas;
        }

        public CitaMedica BuscarCitaMedica(string id)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.consultarCitaPorId", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("p_id", id);

            MySqlDataReader lector = comando.ExecuteReader();

            lector.Read();

            CitaMedica cita = new CitaMedica(
                lector["id"].ToString(),
                lector["idPaciente"].ToString(),
                lector["idMedico"].ToString(),
                Convert.ToDateTime(lector["fecha"]),
                lector["hora"].ToString(),
                lector["especialidad"].ToString(),
                lector["estado"].ToString()
            );

            lector.Close();
            conexionBD.CerrarConexion(conexion);
            return cita;
        }

        public void AgregarCita(CitaMedica citaMedica)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();
            // Comprobar existencia paciente
            using var cmdCheck = new MySql.Data.MySqlClient.MySqlCommand(
                "SELECT COUNT(1) FROM paciente WHERE id = @idPaciente", conexion);
            cmdCheck.Parameters.Add(new MySql.Data.MySqlClient.MySqlParameter("@idPaciente", MySql.Data.MySqlClient.MySqlDbType.VarChar) { Value = citaMedica.IdPaciente });
            var exists = Convert.ToInt32(cmdCheck.ExecuteScalar()) > 0;
            if (!exists) throw new InvalidOperationException("Paciente no existe: " + citaMedica.IdPaciente);

            // Llamada al stored procedure con tipos explícitos
            using var comando = new MySql.Data.MySqlClient.MySqlCommand("clinicavitali.insertCita", conexion)
            {
                CommandType = CommandType.StoredProcedure
            };
            comando.Parameters.Add(new MySql.Data.MySqlClient.MySqlParameter("p_id", MySql.Data.MySqlClient.MySqlDbType.VarChar, 36) { Value = citaMedica.Id });
            comando.Parameters.Add(new MySql.Data.MySqlClient.MySqlParameter("p_idPaciente", MySql.Data.MySqlClient.MySqlDbType.VarChar, 36) { Value = citaMedica.IdPaciente });
            comando.Parameters.Add(new MySql.Data.MySqlClient.MySqlParameter("p_idMedico", MySql.Data.MySqlClient.MySqlDbType.VarChar, 36) { Value = citaMedica.IdMedico });
            comando.Parameters.Add(new MySql.Data.MySqlClient.MySqlParameter("p_fecha", MySql.Data.MySqlClient.MySqlDbType.Date) { Value = citaMedica.Fecha.Date });
            comando.Parameters.Add(new MySql.Data.MySqlClient.MySqlParameter("p_hora", MySql.Data.MySqlClient.MySqlDbType.VarChar, 10) { Value = citaMedica.Hora });
            comando.Parameters.Add(new MySql.Data.MySqlClient.MySqlParameter("p_especialidad", MySql.Data.MySqlClient.MySqlDbType.VarChar, 100) { Value = citaMedica.Especialidad });
            comando.Parameters.Add(new MySql.Data.MySqlClient.MySqlParameter("p_estado", MySql.Data.MySqlClient.MySqlDbType.VarChar, 50) { Value = citaMedica.Estado });

            comando.ExecuteNonQuery();
            conexionBD.CerrarConexion(conexion);
        }

        public void ActualizarCita(string id, CitaMedica citaMedica)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.actualizarCitaPorId", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("p_id", citaMedica.Id);
            comando.Parameters.AddWithValue("p_idPaciente", citaMedica.IdPaciente);
            comando.Parameters.AddWithValue("p_idMedico", citaMedica.IdMedico);
            comando.Parameters.AddWithValue("p_fecha", citaMedica.Fecha);
            comando.Parameters.AddWithValue("p_hora", citaMedica.Hora);
            comando.Parameters.AddWithValue("p_especialidad", citaMedica.Especialidad);
            comando.Parameters.AddWithValue("p_estado", citaMedica.Estado);

            comando.ExecuteNonQuery();
            conexionBD.CerrarConexion(conexion);
        }
        public void InactivarCita(string id)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.inactivarCitaPorId", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("p_id", id);

            comando.ExecuteNonQuery();
            conexionBD.CerrarConexion(conexion);
        }




    }
}
