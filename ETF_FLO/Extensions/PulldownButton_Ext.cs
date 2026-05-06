using Autodesk.Revit.UI;

using System.Diagnostics;

using ETFflo = ETF_FLO.Utillitaires.Ribbon_Utillitaire.RibbonPanel_Ext;

namespace ETF_FLO.Extensions
{
    public static class PulldownButton_Ext
    {
        #region Button creation

        // Création d'un boutton dans le panneau (extend)
        public static PushButton? Ext_AddPushButton(this PulldownButton pulldownButton, string buttonName, string className)
        {
            if (pulldownButton is null)
            {
                Debug.WriteLine($"Erreur: On ne peut pas ajouter {buttonName} au pull button.");
                return null;
            }


            // Création des données de l'objet
            var pushButtonData = ETFflo.NewPushButtonData(buttonName, className);

            if (pulldownButton.AddPushButton(pushButtonData) is PushButton pushButton)
            {
                return pushButton;
            }

            else
            {
                Debug.WriteLine($"Erreur: On ne peut pas ajouter {buttonName} au pull button.");
                return null;
            }
        }

        #endregion

    }
}

