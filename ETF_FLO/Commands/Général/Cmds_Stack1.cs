// Autodesk
using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using ETF_FLO.Extensions;
using ETF_FLO_Extension.Extensions;
using etffloForms = ETF_FLO.Forms;

namespace ETF_FLO.Cmds_Stack1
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

            // Selection une revision
            var revisionResult = doc.Ext_SelectRevision();
            if (revisionResult.Cancelled)
            { return Result.Cancelled; }
            var selectedRevision = revisionResult.Object as Revision;

            etffloForms.Custom.Message(message: selectedRevision.Ext_ToRevisionKey());

            // Return
            return Result.Succeeded;
        }
    }
}
