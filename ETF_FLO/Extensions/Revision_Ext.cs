using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETF_FLO_Extension.Extensions
{
    public static class Revision_Ext
    {
        public static string Ext_ToRevisionKey(this Revision revision, bool includeID = false)
        {
            if (revision == null) { return "Invalid revision"; }

            if (includeID)
            {
                return $"{revision.SequenceNumber}: {revision.RevisionDate} - {revision.Description} [{revision.Id.ToString()}]";
            }
            else
            {
                return $"{revision.SequenceNumber}: {revision.RevisionDate} - {revision.Description}";
            }
        }
    }
}
