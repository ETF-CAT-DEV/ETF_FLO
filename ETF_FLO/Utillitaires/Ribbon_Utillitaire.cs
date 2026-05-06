using Autodesk.Revit.UI;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ETF_FLO.Utillitaires
{
    public static class Ribbon_Utillitaire
    {
        public static class RibbonPanel_Ext
        {
            #region Données du button
            // Création d'un boutton dans le panneau (extend)
            public static PushButtonData? NewPushButtonData(string buttonName, string className)
            {


                // Obtenir le nom de base

                var baseName = CommandToBaseName(className);

                // Création des données de l'objet
                var pushButtonData = new PushButtonData(baseName, buttonName, Globals.AssemblyPath, className);

                // Obtenir les valeurs
                pushButtonData.ToolTip = LookupTooltip(baseName);
                pushButtonData.Image = GetIcon(baseName, resolution: 16);
                pushButtonData.LargeImage = GetIcon(baseName, resolution: 32);

                // Retourne à l'objet
                return pushButtonData;

            }

            #endregion

            // Création d'un boutton déroulant dans le panneau (extend)
            public static PulldownButtonData? NewPulldownButtonData(string buttonName, string className)
            {


                // Obtenir le nom de base

                var baseName = CommandToBaseName(className);

                // Création des données de l'objet
                var pulldownButtonData = new PulldownButtonData(baseName, buttonName);

                // Obtenir les valeurs
                pulldownButtonData.ToolTip = LookupTooltip(baseName);
                pulldownButtonData.Image = GetIcon(baseName, resolution: 16);
                pulldownButtonData.LargeImage = GetIcon(baseName, resolution: 32);

                // Retourne à l'objet
                return pulldownButtonData;

            }



            #region Gestion des ressources

            // Méthode pour avoir un nom de base
            public static string CommandToBaseName(string commandName)
            {
                return commandName.Replace("ETF_FLO.Cmds_", "").Replace(".Cmd_", "_");
            }

            // Méthode pour extraire une valeur du dico

            public static string LookupTooltip(string key, string failValue = null!)
            {
                failValue ??= "Aucune valeur à été trouvé.";

                if (Globals.InfoBulles.TryGetValue(key, out string value))
                {
                    return value;
                }

                return failValue;
            }

            // Methode pour obtenir une image
            public static ImageSource GetIcon(string baseName, int resolution = 32)
            {
                var ressourcesPath = $"ETF_FLO_Extension.Resources.Icons{resolution}.{baseName}{resolution}.png";

                using (var stream = Globals.Assembly.GetManifestResourceStream(ressourcesPath))
                {
                    if (stream is null) { return null!; }

                    var decoder = new PngBitmapDecoder(
                        stream, BitmapCreateOptions.PreservePixelFormat,
                        BitmapCacheOption.OnLoad);

                    if (decoder.Frames.Count > 0)
                    {
                        return decoder.Frames.First();
                    }
                    else
                    {
                        return null!;
                    }
                }
            }

            #endregion

        }
    }
}
