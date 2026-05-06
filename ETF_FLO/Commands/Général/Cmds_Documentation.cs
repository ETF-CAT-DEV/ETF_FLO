using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;
using Autodesk.Revit.DB;


namespace ETF_FLO.Cmds_Documentation
{
    /// <summary>
    /// Button_1
    /// </summary>

    [Transaction(TransactionMode.Manual)]
    public class Cmd_1Button : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            // Get the Document
            UIApplication uiApp = commandData.Application;
            UIDocument uiDoc = uiApp.ActiveUIDocument;
            Document doc = uiDoc.Document;
            //

            // Code
            TaskDialog.Show("Boutton 1 marche", doc.Title);

            return Result.Succeeded;
        }
    }

    /// <summary>
    /// Button_2
    /// </summary>

    [Transaction(TransactionMode.Manual)]
    public class Cmd_2Button : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            // Get the Document
            UIApplication uiApp = commandData.Application;
            UIDocument uiDoc = uiApp.ActiveUIDocument;
            Document doc = uiDoc.Document;
            //

            // Code
            TaskDialog.Show("Boutton 2 marche", doc.Title);

            return Result.Succeeded;
        }
    }

    /// <summary>
    /// Button_3
    /// </summary>

    [Transaction(TransactionMode.Manual)]
    public class Cmd_3Button : IExternalCommand
    {
        public Result Execute(ExternalCommandData commandData, ref string message, ElementSet elements)
        {
            // Get the Document
            UIApplication uiApp = commandData.Application;
            UIDocument uiDoc = uiApp.ActiveUIDocument;
            Document doc = uiDoc.Document;
            //

            // Code
            TaskDialog.Show("Boutton 3 marche", doc.Title);

            return Result.Succeeded;
        }
    }

}
