// Revit
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;

// ETF_FLO
using ETF_FLO.Extensions;


namespace ETF_FLO
{
    // Implémentation de l'interface
    public class Application: IExternalApplication
    {

        // Private uiCtlApp
        private static UIControlledApplication _uiCtlApp= null!;

        // Exécution au démarrage
        public Result OnStartup(UIControlledApplication uiCtlApp)
        {
            #region Globals registration
            // Stock _uitCtlApp
            _uiCtlApp = uiCtlApp;

            try
            {
                _uiCtlApp.Idling += RegisterUiApp;
            }
            catch
            {
                Globals.UiApp = null!;
                Globals.NomdeUtilisateurRevit = null!;
            }

            // Variables Global
            Globals.RegisterProperties(uiCtlApp);
            Globals.RegisterTooltips("ETF_FLO_Extension.Resources.Fichiers.InfoBulles");

            #endregion

            #region Ribbon setup

            //Déploiment de l'onglet
            uiCtlApp.AddRibbonTab( Globals.AddinNom);

            // Create a panel
            var panelGeneral = uiCtlApp.Ext_AddRibbonPanel( Globals.AddinNom, "Général");

            //Doc_pulldownbutton
            var doc_pulldownbutton = panelGeneral.Ext_AddPulldownButton("Documentation", "ETF_FLO.Cmds_Documentation");

            //
            doc_pulldownbutton.Ext_AddPushButton("25000V", "ETF_FLO.Cmds_PullDown.Cmd_1Button");
            doc_pulldownbutton.Ext_AddPushButton("1500V", "ETF_FLO.Cmds_PullDown.Cmd_2Button");
            doc_pulldownbutton.Ext_AddPushButton("Matériels", "ETF_FLO.Cmds_PullDown.Cmd_3Button");

            //
            var libraryETF = panelGeneral.Ext_AddPushButton("Bibilothéque familles", "ETF_FLO.Cmds_Library");

            // Create a panel
            var panelMontage = uiCtlApp.Ext_AddRibbonPanel(Globals.AddinNom, "Montage");

            //
            var betonMatage = panelMontage.Ext_AddPushButton("Beton Matage", "ETF_FLO.Cmds_BetonMatage");

            var montage25KV = panelMontage.Ext_AddPushButton("Armements 25KV", "ETF_FLO.Cmds_25KVArmements");

            

            #endregion

            // Final return
            return Result.Succeeded;
        }

        #region On shutdown method

        // Exécution à l'arret
        public Result OnShutdown (UIControlledApplication uiCtlApp)
        { 
            return Result.Succeeded;
        }

        #endregion

        #region Use idling to register UiApp

        // Registrer UIApp
        private static void RegisterUiApp (object sender, IdlingEventArgs e)
        {
            _uiCtlApp.Idling -= RegisterUiApp;
            if (sender is UIApplication uiApp)
            {
                Globals.UiApp = uiApp;
                Globals.NomdeUtilisateurRevit = uiApp.Application.Username;
            }
        }

        #endregion
    }
}