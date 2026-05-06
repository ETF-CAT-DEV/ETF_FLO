using System.IO;
using Form = System.Windows.Forms.Form;


namespace ETF_FLO.Utillitaires
{
    public static class File_Utils
    {
        public static void SetFormIcon(Form form,  string iconPath = null!)
        {
            iconPath ??= "ETF_FLO.Resources.Icons16.icons8-train-16.ico";

            using (Stream stream = Globals.Assembly.GetManifestResourceStream(iconPath))
            {
                if (stream is not null)
                {
                    form.Icon = new Icon(stream);
                }
            }
        }
    }
}
