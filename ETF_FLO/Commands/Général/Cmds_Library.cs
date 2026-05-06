using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using ETF_FLO.Extensions;
using ETF_FLO_Extension.Extensions;
using etffrm = ETF_FLO.Forms;

namespace ETF_FLO.Cmds_25KVArmements
{
    /// <summary>
    ///     External command entry point.
    /// </summary>
    [Transaction(TransactionMode.Manual)]
    public class Cmd_Button: IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            // Get the Document
            UIApplication uiApp = commandData.Application;
            UIDocument uiDoc = uiApp.ActiveUIDocument;
            Document doc = uiDoc.Document;


            // Selection une revision
            var revisionResult = doc.Ext_SelectRevision();
            if (revisionResult.Cancelled)
            { return Result.Cancelled; }
            var selectedRevision = revisionResult.Object as Revision;

            etffrm.Custom.Message(message: selectedRevision.Ext_ToRevisionKey());

            // Return
            return Result.Succeeded;

        }
    }
}