using System.Data;
using System.Data.SqlClient;

namespace GestionHippiqueDAL
{
    public class ConnexionBD
    {
        private SqlConnection maConnexion;
        private static ConnexionBD uneConnexionBD;
        private string chaineConnexion;

        private ConnexionBD() { }

        public static ConnexionBD GetConnexionBD()
        {
            if (uneConnexionBD == null)
                uneConnexionBD = new ConnexionBD();
            return uneConnexionBD;
        }

        public string GetchaineConnexion() { return chaineConnexion; }
        public void SetchaineConnexion(string ch) { chaineConnexion = ch; }

        public SqlConnection GetSqlConnexion()
        {
            if (maConnexion == null)
                maConnexion = new SqlConnection();
            maConnexion.ConnectionString = chaineConnexion;
            if (maConnexion.State == ConnectionState.Closed)
                maConnexion.Open();
            return maConnexion;
        }

        public void CloseConnexion()
        {
            if (maConnexion != null && maConnexion.State != ConnectionState.Closed)
                maConnexion.Close();
        }
    }
}
