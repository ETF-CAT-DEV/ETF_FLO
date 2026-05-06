
using ETF_FLO_Extension.Extensions;
using etffloForm = ETF_FLO.Forms;
using View = Autodesk.Revit.DB.View;


namespace ETF_FLO.Extensions
{
    public static class Document_Ext
    {

        #region Collecte et trie les feuilles

        public static FilteredElementCollector Ext_Collector(this Document doc)
        {
            return new FilteredElementCollector(doc);
        }

        public static FilteredElementCollector Ext_Collector(this Document doc, View view)
        {
            return new FilteredElementCollector(doc, view.Id);
        }

        // Collecte et trie les feuilles du document
        public static List<ViewSheet> Ext_GetSheets(this Document doc, bool sorted = true, bool includePlaceholders = false)
        {
            // Collecte toutes les feuilles
            var sheets = doc.Ext_Collector()
                .OfClass(typeof(ViewSheet))
                .Cast<ViewSheet>()
                .ToList();

            // Enleve les placeholders si nécessaire
            if (!includePlaceholders)
            {
                sheets = sheets
                    .Where(s => !s.IsPlaceholder)
                    .ToList();
            }

            // Renvoie les elements
            if (sorted)
            {
                return sheets
                    .OrderBy(s => s.SheetNumber)
                    .ToList();
            }
            else
            {
                return sheets;
            }

        }

        #endregion


        #region Collecte et trie les revisions

        // Collecte et trie les revisions
        public static List<Revision> Ext_GetRevisions(this Document doc, bool sorted = true)
        {
            // Collecte toutes les revision
            var revisions = doc.Ext_Collector()
                .OfClass(typeof(Revision))
                .Cast<Revision>()
                .ToList();


            // Renvoie les elements
            if (sorted)
            {
                return revisions
                    .OrderBy(r => r.SequenceNumber)
                    .ToList();
            }
            else
            {
                return revisions;
            }

        }

        #endregion

        #region Formulaires Revit

        public static etffloForm.FormResult Ext_SelectRevision (this Document doc, string title = null, string message = null, bool sorted = true)
        {
            // Default values
            title ??= "Selectionner une revision";
            message ??= "Selectionner une revision en dessus";

            // Obtenir une révision
            var revision = doc.Ext_GetRevisions(sorted);

            // Process into keys and values
            var keys = revision
                .Select(r => r.Ext_ToRevisionKey())
                .ToList();
            var values = revision
                .Cast<object>()
                .ToList();

            // Return the form outcome
            return etffloForm.Custom.SelectFromDropdown(keys, values, title, message);

        }

        #endregion

    }
}
