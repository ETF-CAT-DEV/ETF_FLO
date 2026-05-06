using Autodesk.Revit.UI;
using ETF_FLO.Views;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETFflo = ETF_FLO.Utillitaires.Ribbon_Utillitaire.RibbonPanel_Ext;

namespace ETF_FLO.Extensions
{
    public static class RibbonPanel_Ext
    {
        #region Button creation

        // Création d'un boutton dans le panneau (extend)
        public static PushButton? Ext_AddPushButton(this RibbonPanel panel, string buttonName, string className)
        {
            if (panel is null)
            {
                Debug.WriteLine($"Erreur: On ne peut pas ajouter {buttonName} au panneau.");
                return null;
            }


            // Création des données de l'objet
            var pushButtonData = ETFflo.NewPushButtonData(buttonName, className);

            if (panel.AddItem(pushButtonData) is PushButton pushButton)
            {
                return pushButton;
            }

            else
            {
                Debug.WriteLine($"Erreur: On ne peut pas ajouter {buttonName} au panneau.");
                return null;
            }
        }

        public static PulldownButton? Ext_AddPulldownButton(this RibbonPanel panel, string buttonName, string className)
        {
            if (panel is null)
            {
                Debug.WriteLine($"Erreur: On ne peut pas ajouter {buttonName} au panneau.");
                return null;
            }


            // Création des données de l'objet
            var pulldownButtonData = ETFflo.NewPulldownButtonData(buttonName, className);

            if (panel.AddItem(pulldownButtonData) is PulldownButton pulldownButton)
            {
                return pulldownButton;
            }

            else
            {
                Debug.WriteLine($"Erreur: On ne peut pas ajouter {buttonName} au panneau.");
                return null;
            }
        }

        #endregion

    }
}
