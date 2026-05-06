using Autodesk.Revit.ApplicationServices;
using Autodesk.Revit.UI;
using System.Collections;
using System.Globalization;
using System.Resources;
using System.Windows.Controls;
using Assembly = System.Reflection.Assembly;


namespace ETF_FLO
{
    public static class Globals
    {
        #region Inputs

        // Applications
        public static UIControlledApplication UiCtlApp { get; set; } = null!;
        public static ControlledApplication CtlApp { get; set; } = null!;
        public static UIApplication UiApp { get; set; } = null!;

        // Assembly
        public static Assembly Assembly { get; set; } = null!;
        public static string AssemblyPath { get; set; } = string.Empty;

        // Version de Revit
        public static string RevitVersion { get; set; } = string.Empty;
        public static int RevitVersionInt { get; set; }

        // Nom de l'utillisateur
        public static string NomdeUtilisateurRevit { get; set; } = string.Empty;
        public static string NomUtilisateurWindow { get; set; } = string.Empty;

        // Guid et versions
        public static string AddinNumeroVersion { get; set; } = string.Empty;
        public static string AddinNomVersion { get; set; } = string.Empty; 
        public static string AddinNom {  get; set; } = string.Empty;
        public static string AddinGuid { get; set; } = string.Empty;

        // Dictionnaires de ressources
        public static Dictionary<string, string> InfoBulles { get; set; } = new Dictionary<string, string>();
        #endregion

        #region Registres

        // Registres
        public static void RegisterProperties(UIControlledApplication uiCtlApp)
        {
            UiCtlApp = uiCtlApp;
            CtlApp = uiCtlApp.ControlledApplication;

            Assembly = Assembly.GetExecutingAssembly();
            AssemblyPath = Assembly.GetExecutingAssembly().Location;

            NomdeUtilisateurRevit = CtlApp.VersionNumber;
            RevitVersion = CtlApp.VersionNumber;
            RevitVersionInt = Int32.Parse(RevitVersion);

            // Revit username
            NomUtilisateurWindow = Environment.UserName;

            AddinNumeroVersion = "24.3";
            AddinNomVersion = "WIP";
            AddinNom = "ETF";
            AddinGuid = "731C35EE-75C6-41C3-9457-2458BD889B25";
        }

        #endregion

        // Registres des infobulles

        public static void RegisterTooltips (string ressourcePath)
        {
            var resourceManager = new ResourceManager(ressourcePath, typeof(Application).Assembly);
            var resourceSet = resourceManager.GetResourceSet(CultureInfo.CurrentCulture, true, true);

            foreach (DictionaryEntry entry in resourceSet)
            {
                var key = entry.Key.ToString();
                var value = entry.Value.ToString();

                InfoBulles[key] = value;
            }
        }
    }
}
    