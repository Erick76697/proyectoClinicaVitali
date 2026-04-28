using MySql.Data.MySqlClient;
using proyectoClinicaVitali.Models;
using System.Data;

namespace proyectoClinicaVitali.data
{
    public class MedicoQuery
    {
        private List<Medico> medicos;
        private ConexionBD conexionBD;
        public MedicoQuery() {
            medicos = new List<Medico>();
            conexionBD = new ConexionBD(); 
        }


        public List<Medico> GetMedicos()
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.obtenerTodosLosMedicos", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            MySqlDataReader lector = comando.ExecuteReader();

            while (lector.Read())
            {
                string id = lector["id"].ToString();
                string nombre = lector["nombre"].ToString();
                string cedulaProfesional = lector["cedulaProfesional"].ToString();
                string especialidad = lector["especialidad"].ToString();
                string telefono = lector["telefono"].ToString();
                string correo = lector["correo"].ToString();
                string horarioConsulta = lector["horarioConsulta"].ToString();
                string estado = lector["estado"].ToString();

                Medico medico = new Medico(
                    id,
                    nombre,
                    cedulaProfesional,
                    especialidad,
                    telefono,
                    correo,
                    horarioConsulta,
                    estado
                );

                medicos.Add(medico);
            }
            lector.Close();
            conexionBD.CerrarConexion(conexion);
            return medicos;
        }

        public Medico BuscarMedico(string id)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.consultarMedicoPorId", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("p_id", id);

            MySqlDataReader lector = comando.ExecuteReader();

            lector.Read();

            Medico medico = new Medico(
                lector["id"].ToString(),
                lector["nombre"].ToString(),
                lector["cedulaProfesional"].ToString(),
                lector["especialidad"].ToString(),
                lector["telefono"].ToString(),
                lector["correo"].ToString(),
                lector["horarioConsulta"].ToString(),
                lector["estado"].ToString()
            );

            lector.Close();
            conexionBD.CerrarConexion(conexion);
            return medico;
        }

        public void AgregarMedico(Medico medico)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.insertMedico", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("p_id", medico.Id);
            comando.Parameters.AddWithValue("p_nombre", medico.Nombre);
            comando.Parameters.AddWithValue("p_cedulaProfesional", medico.CedulaProfesional);
            comando.Parameters.AddWithValue("p_especialidad", medico.Especialidad);
            comando.Parameters.AddWithValue("p_telefono", medico.Telefono);
            comando.Parameters.AddWithValue("p_correo", medico.Correo);
            comando.Parameters.AddWithValue("p_horarioConsulta", medico.HorarioConsulta);
            comando.Parameters.AddWithValue("p_estado", medico.Estado);

            comando.ExecuteNonQuery();
            conexionBD.CerrarConexion(conexion);
        }

        public void ActualizarMedico(string cedula, Medico medico)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.actualizarMedicoPorCedulaProfesional", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("p_id", medico.Id);
            comando.Parameters.AddWithValue("p_nombre", medico.Nombre);
            comando.Parameters.AddWithValue("p_cedulaProfesional", medico.CedulaProfesional);
            comando.Parameters.AddWithValue("p_especialidad", medico.Especialidad);
            comando.Parameters.AddWithValue("p_telefono", medico.Telefono);
            comando.Parameters.AddWithValue("p_correo", medico.Correo);
            comando.Parameters.AddWithValue("p_horarioConsulta", medico.HorarioConsulta);
            comando.Parameters.AddWithValue("p_estado", medico.Estado);

            comando.ExecuteNonQuery();
            conexionBD.CerrarConexion(conexion);
        }
        public void InactivarMedico(string CedulaProfesional)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.inactivarMedicoPorCedulaProfesional", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("p_cedulaProfesional", CedulaProfesional);

            comando.ExecuteNonQuery();
            conexionBD.CerrarConexion(conexion);
        }



    }
}
