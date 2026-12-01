namespace AppNetworkToggle;

partial class MainWindow
{
    private TableLayoutPanel layout;
    private Button addButton;
    private DataGridView grid;
    private DataGridViewTextBoxColumn appColumn;
    private DataGridViewCheckBoxColumn blockedColumn;
    private Label statusLabel;

    private void InitializeComponent()
    {
        layout = new TableLayoutPanel();
        addButton = new Button();
        grid = new DataGridView();
        appColumn = new DataGridViewTextBoxColumn();
        blockedColumn = new DataGridViewCheckBoxColumn();
        statusLabel = new Label();
        layout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)grid).BeginInit();
        SuspendLayout();
        // layout
        layout.ColumnCount = 1;
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layout.Controls.Add(addButton, 0, 0);
        layout.Controls.Add(grid, 0, 1);
        layout.Controls.Add(statusLabel, 0, 2);
        layout.Dock = DockStyle.Fill;
        layout.Name = "layout";
        layout.Padding = new Padding(14);
        layout.RowCount = 3;
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.TabIndex = 0;
        // addButton
        addButton.AutoSize = true;
        addButton.Name = "addButton";
        addButton.TabIndex = 0;
        addButton.Text = "Add app…";
        addButton.UseVisualStyleBackColor = true;
        addButton.Click += AddButton_Click;
        // grid
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        grid.BackgroundColor = SystemColors.Window;
        grid.Columns.AddRange(new DataGridViewColumn[] { appColumn, blockedColumn });
        grid.Dock = DockStyle.Fill;
        grid.MultiSelect = false;
        grid.Name = "grid";
        grid.RowHeadersVisible = false;
        grid.TabIndex = 1;
        grid.CellValueChanged += Grid_CellValueChanged;
        grid.CurrentCellDirtyStateChanged += Grid_CurrentCellDirtyStateChanged;
        // appColumn
        appColumn.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        appColumn.HeaderText = "App";
        appColumn.Name = "appColumn";
        appColumn.ReadOnly = true;
        appColumn.SortMode = DataGridViewColumnSortMode.NotSortable;
        // blockedColumn
        blockedColumn.HeaderText = "Blocked";
        blockedColumn.Name = "blockedColumn";
        blockedColumn.Width = 78;
        // statusLabel
        statusLabel.AutoSize = true;
        statusLabel.Margin = new Padding(3, 8, 3, 0);
        statusLabel.Name = "statusLabel";
        statusLabel.TabIndex = 2;
        statusLabel.Text = "Blocked apps lose outbound access, including to local devices.";
        // MainWindow
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(480, 340);
        Controls.Add(layout);
        MinimumSize = new Size(350, 230);
        Name = "MainWindow";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "App Network Toggle";
        Load += MainWindow_Load;
        layout.ResumeLayout(false);
        layout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)grid).EndInit();
        ResumeLayout(false);
    }
}
