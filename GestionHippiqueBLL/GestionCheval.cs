using System.Collections.Generic;
using System.Configuration;
using GestionHippiqueBO;
using GestionHippiqueDAL;

namespace GestionHippiqueBLL
{
    public class GestionCheval
    {
        private static GestionCheval unGestionCheval;

        public static GestionCheval GetGestionCheval()
        {
            if (unGestionCheval == null)
                unGestionCheval = new GestionCheval();
            return unGestionCheval;
        }

        public static void SetchaineConnexion(ConnectionStringSettings chset)
        {
            ConnexionBD.GetConnexionBD().SetchaineConnexion(chset.ConnectionString);
        }

        public static List<Cheval> GetChevaux()
        {
            return ChevalDAO.GetChevaux();
        }

        
    }
}
