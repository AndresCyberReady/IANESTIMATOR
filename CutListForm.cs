using IANESTIMATOR.Models;
using IANESTIMATOR.Utilities;

namespace IANESTIMATOR
{
    public partial class CutListForm : Form
    {
        private readonly List<CutListItem> _cutList;

        public CutListForm(List<CutListItem> cutList)
        {
            _cutList = cutList;
            InitializeComponent();
            LoadCutList();
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            ClientSize = new Size(900, 600);
            Text = "Cut List";
            StartPosition = FormStartPosition.CenterParent;
            MinimizeBox = false;

            // DataGridView
            dgvCutList = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            dgvCutList.Columns.Add("colPart", "Part Name");
            dgvCutList.Columns.Add("colCabinet", "Cabinet");
            dgvCutList.Columns.Add("colMaterial", "Material");
            dgvCutList.Columns.Add("colLength", "Length");
            dgvCutList.Columns.Add("colWidth", "Width");
            dgvCutList.Columns.Add("colThickness", "Thickness");
            dgvCutList.Columns.Add("colQty", "Qty");
            dgvCutList.Columns.Add("colEdge", "Edge Banding");
            dgvCutList.Columns.Add("colNotes", "Notes");

            dgvCutList.Columns["colPart"]!.Width = 120;
            dgvCutList.Columns["colCabinet"]!.Width = 80;
            dgvCutList.Columns["colMaterial"]!.Width = 120;
            dgvCutList.Columns["colLength"]!.Width = 70;
            dgvCutList.Columns["colWidth"]!.Width = 70;
            dgvCutList.Columns["colThickness"]!.Width = 70;
            dgvCutList.Columns["colQty"]!.Width = 40;
            dgvCutList.Columns["colEdge"]!.Width = 100;
            dgvCutList.Columns["colNotes"]!.Width = 150;

            // Bottom panel
            var panelBottom = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = 50
            };

            lblSummary = new Label
            {
                AutoSize = true,
                Location = new Point(10, 15)
            };
            panelBottom.Controls.Add(lblSummary);

            var btnClose = new Button
            {
                Text = "Close",
                Location = new Point(780, 10),
                Size = new Size(90, 30),
                DialogResult = DialogResult.OK
            };
            panelBottom.Controls.Add(btnClose);

            Controls.Add(dgvCutList);
            Controls.Add(panelBottom);

            AcceptButton = btnClose;

            ResumeLayout(false);
        }

        private void LoadCutList()
        {
            dgvCutList.Rows.Clear();

            // Group by material and sort by size
            var sortedList = _cutList
                .OrderBy(c => c.Material.ToString())
                .ThenByDescending(c => c.AreaSquareInches)
                .ToList();

            foreach (var item in sortedList)
            {
                dgvCutList.Rows.Add(
                    item.PartName,
                    item.CabinetReference,
                    FormatHelper.GetMaterialName(item.Material),
                    FormatHelper.FormatInches(item.Length),
                    FormatHelper.FormatInches(item.Width),
                    FormatHelper.FormatInches(item.Thickness),
                    item.Quantity,
                    item.EdgeBanding,
                    item.Notes
                );
            }

            // Summary
            int totalParts = _cutList.Sum(c => c.Quantity);
            decimal totalSqFt = _cutList.Sum(c => c.AreaSquareFeet);
            int materialTypes = _cutList.Select(c => c.Material).Distinct().Count();

            lblSummary.Text = $"Total: {totalParts} parts | {totalSqFt:0.#} sq ft | {materialTypes} material types";
        }

        private DataGridView dgvCutList = null!;
        private Label lblSummary = null!;
    }
}
