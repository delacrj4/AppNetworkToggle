using System.Diagnostics;
using System.Text.Json;

namespace AppNetworkToggle;

public partial class MainWindow : Form
{
    private static readonly string SettingsPath = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AppNetworkToggle", "apps.json");

    private Firewall firewall = null!;
    private List<string> paths = [];
    private bool updatingRow;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void MainWindow_Load(object? sender, EventArgs e)
    {
        if (DesignMode)
            return;

        firewall = new Firewall();
        paths = File.Exists(SettingsPath)
            ? JsonSerializer.Deserialize<List<string>>(File.ReadAllText(SettingsPath)) ?? []
            : [];
        foreach (string path in paths)
            AddRow(path, firewall.IsBlocked(path));
    }

    private void Grid_CurrentCellDirtyStateChanged(object? sender, EventArgs e)
    {
        if (grid.IsCurrentCellDirty && grid.CurrentCell is DataGridViewCheckBoxCell)
            grid.CommitEdit(DataGridViewDataErrorContexts.Commit);
    }

    private void Grid_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
    {
        if (!updatingRow && e.RowIndex >= 0 && e.ColumnIndex >= 0 && grid.Columns[e.ColumnIndex] == blockedColumn)
            ApplyToggle(grid.Rows[e.RowIndex]);
    }


    private void AddButton_Click(object? sender, EventArgs e)
    {
        using var picker = new OpenFileDialog
        {
            Title = "Choose an app executable",
            Filter = "Applications (*.exe)|*.exe",
            CheckFileExists = true
        };
        if (picker.ShowDialog(this) != DialogResult.OK)
            return;

        string path = Path.GetFullPath(picker.FileName);
        try
        {
            if (!string.Equals(Path.GetExtension(path), ".exe", StringComparison.OrdinalIgnoreCase))
                throw new InvalidOperationException("Choose a Windows executable (.exe).");

            int index = paths.FindIndex(item => string.Equals(item, path, StringComparison.OrdinalIgnoreCase));
            if (index >= 0)
            {
                grid.CurrentCell = grid.Rows[index].Cells[1];
                return;
            }

            bool blocked = firewall.IsBlocked(path);
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsPath)!);
            string temporaryPath = SettingsPath + ".tmp";
            File.WriteAllText(temporaryPath, JsonSerializer.Serialize(paths.Append(path)));
            File.Move(temporaryPath, SettingsPath, overwrite: true);
            paths.Add(path);
            AddRow(path, blocked);
            grid.CurrentCell = grid.Rows[grid.Rows.Count - 1].Cells[1];
        }
        catch (Exception error)
        {
            ShowError("Could not add the app.", error);
        }
    }

    private void AddRow(string path, bool blocked)
    {
        string? description = File.Exists(path)
            ? FileVersionInfo.GetVersionInfo(path).FileDescription
            : null;
        string name = string.IsNullOrWhiteSpace(description)
            ? Path.GetFileNameWithoutExtension(path)
            : description;

        updatingRow = true;
        try
        {
            DataGridViewRow row = grid.Rows[grid.Rows.Add(name, blocked)];
            row.Tag = path;
            row.Cells[0].ToolTipText = path;
        }
        finally
        {
            updatingRow = false;
        }
    }

    private void ApplyToggle(DataGridViewRow row)
    {
        string path = (string)row.Tag!;
        bool blocked = row.Cells[1].Value is true;
        try
        {
            firewall.SetBlocked(path, blocked);
        }
        catch (Exception error)
        {
            updatingRow = true;
            try
            {
                row.Cells[1].Value = !blocked;
            }
            finally
            {
                updatingRow = false;
            }
            ShowError("Could not update the firewall rule.", error);
        }
    }

    private void ShowError(string message, Exception error) =>
        MessageBox.Show(this, $"{message}\n\n{error.Message}", Text,
            MessageBoxButtons.OK, MessageBoxIcon.Error);
}
