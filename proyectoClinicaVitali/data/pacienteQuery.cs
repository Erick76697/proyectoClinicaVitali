using APIGestionClinicaVitali.Models;
using MySql.Data.MySqlClient;
using proyectoClinicaVitali.Models;
using System.Data;
using System.Text.Json;

namespace proyectoClinicaVitali.data
{
    public class pacienteQuery
    {
        private List<Paciente> pacientes;
        private ConexionBD conexionBD;
        public pacienteQuery()
        {
            pacientes = new List<Paciente>();
            conexionBD = new ConexionBD();
        }


        public List<Paciente> GetPacientes()
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.obtenerTodosLosPacientes", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            MySqlDataReader lector = comando.ExecuteReader();

            while (lector.Read())
            {
                string id = lector["id"].ToString();
                string nombre = lector["nombre"].ToString();
                string cedula = lector["cedula"].ToString();
                //string fechaNacimiento = lector["fechaNacimiento"].ToString();
                int idxFecha = lector.GetOrdinal("fechaNacimiento");
                DateTime fechaNacimiento = lector.IsDBNull(idxFecha)
                    ? default(DateTime)
                    : lector.GetDateTime(idxFecha);
                string genero = lector["genero"].ToString();
                string direccion = lector["direccion"].ToString();
                int telefono = Convert.ToInt32(lector["telefono"]);
                string correo = lector["correo"].ToString();
                string categoria = lector["categoria"].ToString();
                //bool estadoClinico = Convert.ToBoolean(lector["estadoClinico"]);
                int idxEstado = lector.GetOrdinal("estadoClinico");
                bool estadoClinico = false;
                if (!lector.IsDBNull(idxEstado))
                {
                    object raw = lector.GetValue(idxEstado);
                    if (raw is bool b) estadoClinico = b;
                    else
                    {
                        string s = raw.ToString().Trim();
                        estadoClinico = s == "1" || s.Equals("true", StringComparison.OrdinalIgnoreCase);
                    }
                }

                Paciente paciente = new Paciente(
                    id,
                    nombre,
                    cedula,
                    fechaNacimiento,
                    genero,
                    direccion,
                    telefono,
                    correo,
                    categoria,
                    estadoClinico
                );

                pacientes.Add(paciente);
            }
            lector.Close();
            conexionBD.CerrarConexion(conexion);
            return pacientes;
        }

        public Paciente BuscarPaciente(string id)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.consultarPacientePorId", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("p_id", id);

            MySqlDataReader lector = comando.ExecuteReader(CommandBehavior.SingleRow);
            if (!lector.Read())
            {
                // No se encontró paciente
                return null;
            }

            int idxFecha = lector.GetOrdinal("fechaNacimiento");
            DateTime fechaNacimiento = lector.IsDBNull(idxFecha)
                ? default
                : lector.GetDateTime(idxFecha);

            int idxEstado = lector.GetOrdinal("estadoClinico");
            bool estadoClinico = false;
            if (!lector.IsDBNull(idxEstado))
            {
                var raw = lector.GetValue(idxEstado);
                if (raw is bool b) estadoClinico = b;
                else
                {
                    var s = raw.ToString().Trim();
                    estadoClinico = s == "1" || s.Equals("true", StringComparison.OrdinalIgnoreCase);
                }
            }

            int telefono = 0;
            int idxTel = lector.GetOrdinal("telefono");
            if (!lector.IsDBNull(idxTel)) int.TryParse(lector.GetValue(idxTel).ToString(), out telefono);


            lector.Read();

            Paciente paciente = new Paciente(
                lector["id"].ToString(),
                lector["nombre"].ToString(),
                lector["cedula"].ToString(),
                fechaNacimiento,
                lector["genero"].ToString(),
                lector["direccion"].ToString(),
                telefono,
                lector["correo"].ToString(),
                lector["categoria"].ToString(),
                estadoClinico
            );

            lector.Close();
            conexionBD.CerrarConexion(conexion);
            return paciente;
        }

        public void AgregarPaciente(Paciente paciente)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.insertPaciente", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("p_id", paciente.Id);
            comando.Parameters.AddWithValue("p_name", paciente.Nombre);
            comando.Parameters.AddWithValue("p_cedula", paciente.Cedula);
            comando.Parameters.Add("p_fechaNacimiento", MySqlDbType.Date).Value = paciente.FechaNacimiento;
            comando.Parameters.AddWithValue("p_genero", paciente.Genero);
            comando.Parameters.AddWithValue("p_direccion", paciente.Direccion);
            comando.Parameters.AddWithValue("p_telefono", paciente.Telefono);
            comando.Parameters.AddWithValue("p_correo", paciente.Correo);
            comando.Parameters.AddWithValue("p_categoria", paciente.Categoria);
            comando.Parameters.AddWithValue("p_estadoClinico", paciente.EstadoClinico);

            comando.ExecuteNonQuery();
            conexionBD.CerrarConexion(conexion);
        }

        public void ActualizarPaciente(string cedula, Paciente paciente)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.actualizarPacientePorCedula", conexion);
            comando.CommandType = CommandType.StoredProcedure;

            comando.Parameters.AddWithValue("p_id", paciente.Id);
            comando.Parameters.AddWithValue("p_name", paciente.Nombre);
            comando.Parameters.AddWithValue("p_cedula", paciente.Cedula);
            comando.Parameters.Add("p_fechaNacimiento", MySqlDbType.Date).Value = paciente.FechaNacimiento;
            comando.Parameters.AddWithValue("p_genero", paciente.Genero);
            comando.Parameters.AddWithValue("p_direccion", paciente.Direccion);
            comando.Parameters.AddWithValue("p_telefono", paciente.Telefono);
            comando.Parameters.AddWithValue("p_correo", paciente.Correo);
            comando.Parameters.AddWithValue("p_categoria", paciente.Categoria);
            comando.Parameters.AddWithValue("p_estadoClinico", paciente.EstadoClinico);

            comando.ExecuteNonQuery();
            conexionBD.CerrarConexion(conexion);
        }
        public void InactivarPaciente(string cedula)
        {
            MySqlConnection conexion = conexionBD.AbrirConexion();

            MySqlCommand comando = new MySqlCommand("clinicavitali.inactivarPacientePorCedula", conexion);
            comando.CommandType = CommandType.StoredProcedure;
            comando.Parameters.AddWithValue("p_cedula", cedula);

            comando.ExecuteNonQuery();
            conexionBD.CerrarConexion(conexion);
        }

    }




}
