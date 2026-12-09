using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionHippiqueBO
{
    public class Cheval
    {
        private int idCheval, ageCheval; //idProrietaire,idEntraineur;
        private string nomCheval, couleurCheval, speCheval, sexeCheval,mereCheval, pereCheval;


        public Cheval(int idCheval, string nomCheval, string couleurCheval, int ageCheval, string speCheval, string sexeCheval, string mereCheval, string pereCheval)
        {
            this.idCheval = idCheval;
            //Prorietaire.idProrietaire = idProrietaire;
            //Entraineur.idEntraineur = idEntraineur;
            this.nomCheval = nomCheval;
            this.couleurCheval = couleurCheval;
            this.ageCheval = ageCheval;
            this.speCheval = speCheval;
            this.sexeCheval = sexeCheval;
            this.mereCheval = mereCheval;
            this.pereCheval = pereCheval;
        }

        public int IdCheval { get => idCheval; set => idCheval = value; }
        public string NomCheval { get => nomCheval; set => nomCheval = value; }
        public string CouleurCheval { get => couleurCheval; set => couleurCheval = value; }
        public int AgeCheval { get => ageCheval; set => ageCheval = value; }
        public string SpeCheval { get => speCheval; set => speCheval = value; }
        public string SexeCheval { get => sexeCheval; set => sexeCheval = value; }
        public string MereCheval { get => mereCheval; set => mereCheval = value; }
        public string PereCheval { get => pereCheval; set => pereCheval = value; }
        //public int IdProrietaire { get; set }
        //public int IdEntraineur { get; set }

    }
}
