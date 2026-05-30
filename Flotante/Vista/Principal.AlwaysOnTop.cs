using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Flotante
{
    public partial class Principal
    {
        private static readonly IntPtr HWND_TOPMOST = new(-1);
        private static readonly IntPtr HWND_NOTOPMOST = new(-2);

        private const uint EVENT_SYSTEM_FOREGROUND = 0x0003;
        private const uint WINEVENT_OUTOFCONTEXT = 0x0000;
        private const uint WINEVENT_SKIPOWNPROCESS = 0x0002;

        private const int WS_EX_TOPMOST = 0x00000008;
        private const uint SWP_NOSIZE = 0x0001;
        private const uint SWP_NOMOVE = 0x0002;
        private const uint SWP_NOACTIVATE = 0x0010;
        private const uint SWP_SHOWWINDOW = 0x0040;
        private const uint SWP_NOOWNERZORDER = 0x0200;

        private IntPtr hookVentanaActiva = IntPtr.Zero;
        private WinEventDelegate? callbackVentanaActiva;
        private int suspensionesSiempreAlFrente;

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= WS_EX_TOPMOST;
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ForzarSiempreAlFrente();
            IniciarHookVentanaActiva();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ForzarSiempreAlFrente();
            IniciarHookVentanaActiva();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            ForzarSiempreAlFrente();
        }

        protected override void OnDeactivate(EventArgs e)
        {
            base.OnDeactivate(e);
            ReforzarSiempreAlFrenteSiEsSeguro();
        }

        protected override void OnVisibleChanged(EventArgs e)
        {
            base.OnVisibleChanged(e);

            if (Visible)
            {
                if (SiempreAlFrenteSuspendido)
                {
                    return;
                }

                ForzarSiempreAlFrente();
                IniciarHookVentanaActiva();
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            DetenerHookVentanaActiva();
            base.OnFormClosed(e);
        }

        private void IniciarHookVentanaActiva()
        {
            if (hookVentanaActiva != IntPtr.Zero)
            {
                return;
            }

            callbackVentanaActiva = OnVentanaActivaCambiada;
            hookVentanaActiva = SetWinEventHook(
                EVENT_SYSTEM_FOREGROUND,
                EVENT_SYSTEM_FOREGROUND,
                IntPtr.Zero,
                callbackVentanaActiva,
                0,
                0,
                WINEVENT_OUTOFCONTEXT | WINEVENT_SKIPOWNPROCESS);
        }

        private void DetenerHookVentanaActiva()
        {
            if (hookVentanaActiva != IntPtr.Zero)
            {
                UnhookWinEvent(hookVentanaActiva);
                hookVentanaActiva = IntPtr.Zero;
            }

            callbackVentanaActiva = null;
        }

        private void OnVentanaActivaCambiada(
            IntPtr hWinEventHook,
            uint eventType,
            IntPtr hwnd,
            int idObject,
            int idChild,
            uint dwEventThread,
            uint dwmsEventTime)
        {
            ReforzarSiempreAlFrenteSiEsSeguro();
        }

        private void ReforzarSiempreAlFrenteSiEsSeguro()
        {
            if (IsDisposed || Disposing || !IsHandleCreated || SiempreAlFrenteSuspendido)
            {
                return;
            }

            try
            {
                BeginInvoke((MethodInvoker)(() =>
                {
                    if (!SiempreAlFrenteSuspendido && !HayComboDesplegado(this))
                    {
                        AplicarSiempreAlFrente();
                    }
                }));
            }
            catch (InvalidOperationException)
            {
            }
        }

        private void ForzarSiempreAlFrente()
        {
            if (SiempreAlFrenteSuspendido || HayComboDesplegado(this))
            {
                return;
            }

            AplicarSiempreAlFrente();
        }

        private bool SiempreAlFrenteSuspendido => suspensionesSiempreAlFrente > 0;

        private IDisposable SuspenderSiempreAlFrente()
        {
            suspensionesSiempreAlFrente++;
            DetenerHookVentanaActiva();

            if (IsHandleCreated && !IsDisposed && !Disposing)
            {
                TopMost = false;
                SetWindowPos(
                    Handle,
                    HWND_NOTOPMOST,
                    0,
                    0,
                    0,
                    0,
                    SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_NOOWNERZORDER);
            }

            return new AccionAlDispose(() =>
            {
                suspensionesSiempreAlFrente = Math.Max(0, suspensionesSiempreAlFrente - 1);
                if (!SiempreAlFrenteSuspendido && Visible && IsHandleCreated && !IsDisposed && !Disposing)
                {
                    IniciarHookVentanaActiva();
                    ForzarSiempreAlFrente();
                }
            });
        }

        private sealed class AccionAlDispose : IDisposable
        {
            private Action? accion;

            public AccionAlDispose(Action accion)
            {
                this.accion = accion;
            }

            public void Dispose()
            {
                accion?.Invoke();
                accion = null;
            }
        }

        private void AplicarSiempreAlFrente()
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
            {
                return;
            }

            if (!TopMost)
            {
                TopMost = true;
            }

            SetWindowPos(
                Handle,
                HWND_TOPMOST,
                0,
                0,
                0,
                0,
                SWP_NOMOVE | SWP_NOSIZE | SWP_NOACTIVATE | SWP_SHOWWINDOW | SWP_NOOWNERZORDER);
        }

        private static bool HayComboDesplegado(Control control)
        {
            foreach (Control child in control.Controls)
            {
                if (child is ComboBox combo && combo.DroppedDown)
                {
                    return true;
                }

                if (HayComboDesplegado(child))
                {
                    return true;
                }
            }

            return false;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SetWindowPos(
            IntPtr hWnd,
            IntPtr hWndInsertAfter,
            int x,
            int y,
            int cx,
            int cy,
            uint uFlags);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr SetWinEventHook(
            uint eventMin,
            uint eventMax,
            IntPtr hmodWinEventProc,
            WinEventDelegate lpfnWinEventProc,
            uint idProcess,
            uint idThread,
            uint dwFlags);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnhookWinEvent(IntPtr hWinEventHook);

        private delegate void WinEventDelegate(
            IntPtr hWinEventHook,
            uint eventType,
            IntPtr hwnd,
            int idObject,
            int idChild,
            uint dwEventThread,
            uint dwmsEventTime);
    }
}
