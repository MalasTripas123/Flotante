using System.Windows.Forms;

namespace Flotante
{
    public partial class Principal
    {
        private DialogResult MostrarDialogoModal(Form dialogo)
        {
            using (dialogo)
            {
                return MostrarDialogoModalSinDisponer(dialogo);
            }
        }

        private DialogResult MostrarDialogoModalSinDisponer(Form dialogo)
        {
            using (SuspenderSiempreAlFrente())
            {
                dialogo.ShowInTaskbar = false;
                dialogo.TopMost = true;
                return dialogo.ShowDialog(this);
            }
        }
    }
}
