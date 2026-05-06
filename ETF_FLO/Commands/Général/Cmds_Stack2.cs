// Autodesk
using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;

namespace ETF_FLO.Cmds_Stack2
{

    [Transaction(TransactionMode.Manual)]

    public class Cmd_Button : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            // Collecte les infos sur le doc en cours
            var uiApp = commandData.Application;
            var uiDoc = uiApp.ActiveUIDocument;
            var doc = uiDoc.Document;

            // Code
            TaskDialog.Show("Le bouton stack 2 fonctionne!", doc.Title);

            // Return
            return Result.Succeeded;
        }
    }
}
