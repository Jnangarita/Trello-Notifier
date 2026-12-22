using System.Drawing;
using System.Windows.Forms;

namespace TrelloNotifier.Services;

internal sealed class TrayIconService : IDisposable
{
    private readonly Icon _icon;
    private readonly ContextMenuStrip _menu;
    private readonly NotifyIcon _notificationIcon;

    public TrayIconService(Action open, Action exit)
    {
        _icon = new Icon(App.GetAssetPath("trello-notifier.ico"));
        _menu = new ContextMenuStrip();
        _menu.Items.Add("Abrir Trello Notifier", null, (_, _) => open());
        _menu.Items.Add(new ToolStripSeparator());
        _menu.Items.Add("Salir", null, (_, _) => exit());
        _notificationIcon = new NotifyIcon
        {
            Icon = _icon,
            Text = "Trello Notifier",
            ContextMenuStrip = _menu
        };
        _notificationIcon.DoubleClick += (_, _) => open();
        _notificationIcon.Visible = true;
    }

    public void Dispose()
    {
        _notificationIcon.Visible = false;
        _notificationIcon.Dispose();
        _menu.Dispose();
        _icon.Dispose();
    }
}
