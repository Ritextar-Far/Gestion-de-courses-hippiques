using GestionHippiqueBO;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace GestionHippiqueDAL
{
    public class ChevalDAO
    {
        private static ChevalDAO unChevalDAO;

        public static ChevalDAO GetChevalDAO()
        {
            if (unChevalDAO == null)
                unChevalDAO = new ChevalDAO();
            return unChevalDAO;
        }

        public static List<Cheval> GetChevaux()
        {
            int id,age;
            string nom, couleur, spe, sexe, mere, pere;
            Cheval unCheval;
            SqlConnection maConnexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            List<Cheval> lesChavals = new List<Cheval>();
            SqlCommand cmd = new SqlCommand();
            cmd.Connection = maConnexion;
            cmd.CommandText = " SELECT * FROM dbo.cheval";
            SqlDataReader monReader = cmd.ExecuteReader();
            while (monReader.Read())
            {
                id = Int32.Parse(monReader["id_cheval"].ToString());
                if (monReader["nom_cheval"] == DBNull.Value)
                {
                    nom = default(string);
                }
                else
                {
                    nom = monReader["nom_cheval"].ToString();
                }
                if (monReader["couleur_cheval"] == DBNull.Value)
                {
                    couleur = default(string);
                }
                else
                {
                    couleur = monReader["couleur_cheval"].ToString();
                }
                if (monReader["age_cheval"] == DBNull.Value)
                {
                    age = default(int);
                }
                else
                {
                    age = Convert.ToInt32(monReader["age_cheval"]);
                }
                if (monReader["spe_cheval"] == DBNull.Value)
                {
                    spe = default(string);
                }
                else
                {
                    spe = monReader["spe_cheval"].ToString();
                }
                if (monReader["sexe_cheval"] == DBNull.Value)
                {
                    sexe = default(string);
                }
                else
                {
                    sexe = monReader["sexe_cheval"].ToString();
                }
                if (monReader["mere_cheval"] == DBNull.Value)
                {
                    mere = default(string);
                }
                else
                {
                    mere = monReader["mere_cheval"].ToString();
                }
                if (monReader["pere_cheval"] == DBNull.Value)
                {
                    pere = default(string);
                }
                else
                {
                    pere = monReader["pere_cheval"].ToString();
                }
                unCheval = new Cheval(id, nom, couleur, age, spe, sexe, mere, pere);
                lesChavals.Add(unCheval);
            }
            maConnexion.Close();
            return lesChavals;
        }
    }
}
