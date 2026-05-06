using Autodesk.Revit.UI;

namespace ETF_FLO.Forms
{
    public static class Custom
    {
        #region Messages et variables
        // Création du formulaire
        public static FormResult Message(string title = null!, string message = null!, 
            bool YesNo = false, bool noCancel = false, MessageBoxIcon icon = MessageBoxIcon.None)
        {
            // Base form result
            var formResult = new FormResult(isValid : false);

            // Valeurs par défauts
            title ??= "Message";
            message ??= "No message was provided.";

            // Catch the question icon
            if (YesNo &&  icon == MessageBoxIcon.None)
            { 
                icon = MessageBoxIcon.Question; 
            }

            // Set buttons
            MessageBoxButtons buttons = MessageBoxButtons.OKCancel;

            if (noCancel)
            {
                buttons = MessageBoxButtons.OK;
            }
            else if (YesNo)
            {
                buttons = MessageBoxButtons.YesNo;
            }

            // execute le formulaire
            var dialogResult = MessageBox.Show(message, title, buttons, icon);

            //
            if (dialogResult == DialogResult.Yes | dialogResult == DialogResult.OK)
            {
                formResult.Validate();
            }

            return formResult;
        }

        // Formulaire de Fin
        public static Result Completed(string message)
        {
             Message(title: "Tache terminé", 
                message: message, 
                noCancel: true,
                icon: MessageBoxIcon.Information);

            return Result.Succeeded;
        }


        // Formulaire d'annulation
        public static Result Cancelled(string message)
        {
            Message(title: "Tache annulé",
                message: message,
                noCancel: true,
                icon: MessageBoxIcon.Warning);

            return Result.Cancelled;
        }

        // Formulaire d'erreur
        public static Result Error(string message)
        {
             Message(title: "Erreur",
                message: message,
                noCancel: true,
                icon: MessageBoxIcon.Error);

            return Result.Cancelled;
        }

        #endregion

        public static FormResult SelectFromDropdown (List<string> keys, List<object> values,
             string title = null, string message = null, int defaultIndex = -1)
        {
            // Make a new formResult
            var formResult = new FormResult(isValid: false);

            // Mettre des valeurs par défaut
            title ??= "Sélectionner à partir du menu déroulant";
            message ??= "Selectionner un objet dans le menu déroulant";

            // Process the form
            using (var form = new ETF_FLO_Extension.Forms.Base.BaseDropdown(keys, values, title, message, defaultIndex))
            {
               if (form.ShowDialog() == DialogResult.OK)
                {
                    formResult.Validate(form.Tag as object);
                }
            }

            return formResult;
        }
    }


    public class FormResult
    {

        // Propriétés d'objets de la fenetre
        public object Object  { get; set; } = null!;
        public List<object> Objects { get; set; } = null!;

        // Propriétés de condition de la fenetre
        public bool Cancelled { get; set;  }
        public bool Valid { get; set; }
        public bool Affirmative {  get; set; }

        // Constructeur (défaut)
        public FormResult()
        {
            this.Object = null!;
            this.Objects = new List<object>();
            this.Cancelled = true;
            this.Valid = false;
            this.Affirmative = false;
        }

        // Constructeur (alternative)
        public FormResult(bool isValid)
        {
            this.Object = null!;
            this.Objects = new List<object>();
            this.Cancelled = !isValid;
            this.Valid = isValid;
            this.Affirmative = isValid;
        }

        // Methode pour valider
        public void Validate()
        {
            this.Cancelled = false;
            this.Valid = true;
            this.Affirmative = true;
        }

        // Methode pour valider
        public void Validate(object obj)
        {
            this.Validate();
            this.Object = obj;

        }

        // Methode pour valider
        public void Validate(List<object> objs)
        {
            this.Cancelled = false;
            this.Valid = true;
            this.Affirmative = true;
        }
    }
}
