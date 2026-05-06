using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETF_FLO.Extensions
{
    public static class UIControlledApplication_Ext
    {
        // Création de l'onglet de ruban (extend)
        public static Result AddRibbonTab(this UIControlledApplication uiApp, string tabName)
        {
            try
            {
                uiApp.CreateRibbonTab(tabName);
                return Result.Succeeded;
            }
            catch
            {
                Debug.WriteLine($"Erreur, impossible de créer l'onglet {tabName}");
                return Result.Failed;
            }
        }

        // Création du panneaux dans l'onglet de ruban (extend)
        public static RibbonPanel? Ext_AddRibbonPanel(this UIControlledApplication uiApp, string tabName, string panelName)
        {
            try
            {
                uiApp.CreateRibbonPanel(tabName, panelName);
            }
            catch
            {
                Debug.WriteLine($"Erreur, impossible de créer le panneau {panelName} et {tabName}");
                return null;
            }

            return uiApp.GetRibbonPanel( tabName, panelName);

        }

        // Obtenir un panneau (extend)
        public static RibbonPanel? GetRibbonPanel(this UIControlledApplication uiApp, string tabName, string panelName)
        {
            var panels = uiApp.GetRibbonPanels(tabName);

            foreach (var panel in panels)
            {
                if (panel.Name == panelName)
                {
                    return panel;
                }
            }
            return null;
        }
    }
}
