using IANESTIMATOR.Models;
using IANESTIMATOR.Utilities;

namespace IANESTIMATOR
{
    public partial class CabinetInputForm : Form
    {
        private readonly PricingData _pricing;
        private Cabinet? _existingCabinet;

        public Cabinet? Cabinet { get; private set; }

        public CabinetInputForm(PricingData pricing, Cabinet? existingCabinet = null)
        {
            _pricing = pricing;
            _existingCabinet = existingCabinet;

            InitializeComponent();
            PopulateDropdowns();
            SetupEventHandlers();

            if (_existingCabinet != null)
            {
                Text = "Edit Cabinet";
                LoadCabinetData(_existingCabinet);
            }
            else
            {
                Text = "Add New Cabinet";
                SetDefaultsForType(CabinetType.Base);
            }
        }

        private void InitializeComponent()
        {
            SuspendLayout();

            // Form settings
            ClientSize = new Size(500, 620);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;

            int yPos = 20;
            int labelX = 20;
            int controlX = 150;
            int controlWidth = 200;
            int rowHeight = 35;

            // Cabinet Name
            var lblName = new Label { Text = "Name/Label:", Location = new Point(labelX, yPos + 3), AutoSize = true };
            txtName = new TextBox { Location = new Point(controlX, yPos), Size = new Size(controlWidth, 23) };
            Controls.Add(lblName);
            Controls.Add(txtName);

            // Cabinet Type
            yPos += rowHeight;
            var lblType = new Label { Text = "Cabinet Type:", Location = new Point(labelX, yPos + 3), AutoSize = true };
            cboType = new ComboBox { Location = new Point(controlX, yPos), Size = new Size(controlWidth, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            Controls.Add(lblType);
            Controls.Add(cboType);

            // Quantity
            yPos += rowHeight;
            var lblQuantity = new Label { Text = "Quantity:", Location = new Point(labelX, yPos + 3), AutoSize = true };
            numQuantity = new NumericUpDown { Location = new Point(controlX, yPos), Size = new Size(80, 23), Minimum = 1, Maximum = 100, Value = 1 };
            Controls.Add(lblQuantity);
            Controls.Add(numQuantity);

            // Dimensions Group
            yPos += rowHeight + 10;
            var grpDimensions = new GroupBox { Text = "Dimensions (inches)", Location = new Point(labelX, yPos), Size = new Size(450, 80) };

            var lblWidth = new Label { Text = "Width:", Location = new Point(15, 30), AutoSize = true };
            numWidth = new NumericUpDown { Location = new Point(70, 27), Size = new Size(80, 23), DecimalPlaces = 2, Minimum = 6, Maximum = 96, Value = 24 };
            grpDimensions.Controls.Add(lblWidth);
            grpDimensions.Controls.Add(numWidth);

            var lblHeight = new Label { Text = "Height:", Location = new Point(165, 30), AutoSize = true };
            numHeight = new NumericUpDown { Location = new Point(220, 27), Size = new Size(80, 23), DecimalPlaces = 2, Minimum = 6, Maximum = 96, Value = 34.5m };
            grpDimensions.Controls.Add(lblHeight);
            grpDimensions.Controls.Add(numHeight);

            var lblDepth = new Label { Text = "Depth:", Location = new Point(315, 30), AutoSize = true };
            numDepth = new NumericUpDown { Location = new Point(365, 27), Size = new Size(70, 23), DecimalPlaces = 2, Minimum = 6, Maximum = 36, Value = 24 };
            grpDimensions.Controls.Add(lblDepth);
            grpDimensions.Controls.Add(numDepth);

            Controls.Add(grpDimensions);

            // Configuration Group
            yPos += 100;
            var grpConfig = new GroupBox { Text = "Configuration", Location = new Point(labelX, yPos), Size = new Size(450, 80) };

            var lblDoors = new Label { Text = "Doors:", Location = new Point(15, 30), AutoSize = true };
            numDoors = new NumericUpDown { Location = new Point(70, 27), Size = new Size(60, 23), Minimum = 0, Maximum = 6, Value = 2 };
            grpConfig.Controls.Add(lblDoors);
            grpConfig.Controls.Add(numDoors);

            var lblDrawers = new Label { Text = "Drawers:", Location = new Point(145, 30), AutoSize = true };
            numDrawers = new NumericUpDown { Location = new Point(210, 27), Size = new Size(60, 23), Minimum = 0, Maximum = 10, Value = 0 };
            grpConfig.Controls.Add(lblDrawers);
            grpConfig.Controls.Add(numDrawers);

            var lblShelves = new Label { Text = "Shelves:", Location = new Point(285, 30), AutoSize = true };
            numShelves = new NumericUpDown { Location = new Point(345, 27), Size = new Size(60, 23), Minimum = 0, Maximum = 10, Value = 1 };
            grpConfig.Controls.Add(lblShelves);
            grpConfig.Controls.Add(numShelves);

            chkFaceFrame = new CheckBox { Text = "Face Frame (uncheck for frameless)", Location = new Point(15, 55), AutoSize = true, Checked = true };
            grpConfig.Controls.Add(chkFaceFrame);

            Controls.Add(grpConfig);

            // Materials Group
            yPos += 100;
            var grpMaterials = new GroupBox { Text = "Materials", Location = new Point(labelX, yPos), Size = new Size(450, 110) };

            var lblCarcass = new Label { Text = "Carcass:", Location = new Point(15, 28), AutoSize = true };
            cboCarcassMaterial = new ComboBox { Location = new Point(100, 25), Size = new Size(330, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            grpMaterials.Controls.Add(lblCarcass);
            grpMaterials.Controls.Add(cboCarcassMaterial);

            var lblDoorMat = new Label { Text = "Doors:", Location = new Point(15, 58), AutoSize = true };
            cboDoorMaterial = new ComboBox { Location = new Point(100, 55), Size = new Size(330, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            grpMaterials.Controls.Add(lblDoorMat);
            grpMaterials.Controls.Add(cboDoorMaterial);

            var lblDoorStyle = new Label { Text = "Door Style:", Location = new Point(15, 88), AutoSize = true };
            cboDoorStyle = new ComboBox { Location = new Point(100, 85), Size = new Size(180, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            grpMaterials.Controls.Add(lblDoorStyle);
            grpMaterials.Controls.Add(cboDoorStyle);

            var lblFinish = new Label { Text = "Finish:", Location = new Point(290, 88), AutoSize = true };
            cboFinish = new ComboBox { Location = new Point(335, 85), Size = new Size(95, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            grpMaterials.Controls.Add(lblFinish);
            grpMaterials.Controls.Add(cboFinish);

            Controls.Add(grpMaterials);

            // Hardware Group
            yPos += 130;
            var grpHardware = new GroupBox { Text = "Hardware", Location = new Point(labelX, yPos), Size = new Size(450, 110) };

            var lblHinges = new Label { Text = "Hinges:", Location = new Point(15, 28), AutoSize = true };
            cboHinges = new ComboBox { Location = new Point(100, 25), Size = new Size(330, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            grpHardware.Controls.Add(lblHinges);
            grpHardware.Controls.Add(cboHinges);

            var lblSlides = new Label { Text = "Slides:", Location = new Point(15, 58), AutoSize = true };
            cboDrawerSlides = new ComboBox { Location = new Point(100, 55), Size = new Size(330, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            grpHardware.Controls.Add(lblSlides);
            grpHardware.Controls.Add(cboDrawerSlides);

            var lblPulls = new Label { Text = "Pulls:", Location = new Point(15, 88), AutoSize = true };
            cboPulls = new ComboBox { Location = new Point(100, 85), Size = new Size(330, 23), DropDownStyle = ComboBoxStyle.DropDownList };
            grpHardware.Controls.Add(lblPulls);
            grpHardware.Controls.Add(cboPulls);

            Controls.Add(grpHardware);

            // Buttons
            yPos += 130;
            btnCancel = new Button { Text = "Cancel", Location = new Point(270, yPos), Size = new Size(90, 30), DialogResult = DialogResult.Cancel };
            btnSave = new Button { Text = "Save Cabinet", Location = new Point(370, yPos), Size = new Size(100, 30) };
            Controls.Add(btnCancel);
            Controls.Add(btnSave);

            AcceptButton = btnSave;
            CancelButton = btnCancel;

            ResumeLayout(false);
        }

        private void PopulateDropdowns()
        {
            // Cabinet Types
            foreach (CabinetType type in Enum.GetValues(typeof(CabinetType)))
            {
                cboType.Items.Add(new ComboItem<CabinetType>(FormatHelper.GetCabinetTypeName(type), type));
            }
            cboType.SelectedIndex = 0;

            // Materials
            foreach (var mat in _pricing.Materials.Where(m => m.Category == "Sheet Goods"))
            {
                cboCarcassMaterial.Items.Add(new ComboItem<MaterialType>(mat.DisplayName, mat.Type));
                cboDoorMaterial.Items.Add(new ComboItem<MaterialType>(mat.DisplayName, mat.Type));
            }
            if (cboCarcassMaterial.Items.Count > 0)
            {
                cboCarcassMaterial.SelectedIndex = 0;
                cboDoorMaterial.SelectedIndex = 0;
            }

            // Door Styles
            foreach (DoorStyle style in Enum.GetValues(typeof(DoorStyle)))
            {
                cboDoorStyle.Items.Add(new ComboItem<DoorStyle>(FormatHelper.GetDoorStyleName(style), style));
            }
            cboDoorStyle.SelectedIndex = 1; // Default to Shaker

            // Finish Options
            foreach (FinishOption finish in Enum.GetValues(typeof(FinishOption)))
            {
                cboFinish.Items.Add(new ComboItem<FinishOption>(FormatHelper.GetFinishName(finish), finish));
            }
            cboFinish.SelectedIndex = 1; // Default to Paint Standard

            // Hardware - Hinges
            foreach (var hw in _pricing.HardwareItems.Where(h => h.Category == "Hinges"))
            {
                cboHinges.Items.Add(new ComboItem<HardwareType>(hw.DisplayName, hw.Type));
            }
            if (cboHinges.Items.Count > 0) cboHinges.SelectedIndex = 0;

            // Hardware - Drawer Slides
            foreach (var hw in _pricing.HardwareItems.Where(h => h.Category == "Drawer Slides"))
            {
                cboDrawerSlides.Items.Add(new ComboItem<HardwareType>(hw.DisplayName, hw.Type));
            }
            if (cboDrawerSlides.Items.Count > 0) cboDrawerSlides.SelectedIndex = 0;

            // Hardware - Pulls/Knobs
            foreach (var hw in _pricing.HardwareItems.Where(h => h.Category == "Pulls" || h.Category == "Knobs"))
            {
                cboPulls.Items.Add(new ComboItem<HardwareType>(hw.DisplayName, hw.Type));
            }
            if (cboPulls.Items.Count > 0) cboPulls.SelectedIndex = 0;
        }

        private void SetupEventHandlers()
        {
            cboType.SelectedIndexChanged += (s, e) =>
            {
                if (cboType.SelectedItem is ComboItem<CabinetType> item)
                {
                    SetDefaultsForType(item.Value);
                }
            };

            btnSave.Click += (s, e) => SaveCabinet();
        }

        private void SetDefaultsForType(CabinetType type)
        {
            var dims = type switch
            {
                CabinetType.Base => (24m, 34.5m, 24m),
                CabinetType.Wall => (30m, 30m, 12m),
                CabinetType.Tall => (24m, 84m, 24m),
                CabinetType.Corner => (36m, 34.5m, 36m),
                CabinetType.Island => (36m, 34.5m, 24m),
                _ => (24m, 34.5m, 24m)
            };

            numWidth.Value = dims.Item1;
            numHeight.Value = dims.Item2;
            numDepth.Value = dims.Item3;

            var config = Constants.GetDefaultConfiguration(type, dims.Item1);
            numDoors.Value = config.Doors;
            numDrawers.Value = config.Drawers;
            numShelves.Value = config.Shelves;

            // Generate default name
            string prefix = type switch
            {
                CabinetType.Base => "B",
                CabinetType.Wall => "W",
                CabinetType.Tall => "T",
                CabinetType.Corner => "C",
                CabinetType.Island => "I",
                _ => "X"
            };
            txtName.Text = $"{prefix}{dims.Item1:0}";
        }

        private void LoadCabinetData(Cabinet cabinet)
        {
            txtName.Text = cabinet.Name;
            numQuantity.Value = cabinet.Quantity;
            numWidth.Value = cabinet.Width;
            numHeight.Value = cabinet.Height;
            numDepth.Value = cabinet.Depth;
            numDoors.Value = cabinet.NumberOfDoors;
            numDrawers.Value = cabinet.NumberOfDrawers;
            numShelves.Value = cabinet.NumberOfShelves;
            chkFaceFrame.Checked = cabinet.HasFaceFrame;

            SelectComboItem(cboType, cabinet.CabinetType);
            SelectComboItem(cboCarcassMaterial, cabinet.CarcassMaterial);
            SelectComboItem(cboDoorMaterial, cabinet.DoorMaterial);
            SelectComboItem(cboDoorStyle, cabinet.DoorStyle);
            SelectComboItem(cboFinish, cabinet.Finish);
            SelectComboItem(cboHinges, cabinet.HingeType);
            SelectComboItem(cboDrawerSlides, cabinet.DrawerSlideType);
            SelectComboItem(cboPulls, cabinet.PullType);
        }

        private void SelectComboItem<T>(ComboBox combo, T value) where T : struct
        {
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (combo.Items[i] is ComboItem<T> item && item.Value.Equals(value))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }

        private void SaveCabinet()
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a cabinet name.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            Cabinet = new Cabinet
            {
                Id = _existingCabinet?.Id ?? Guid.NewGuid(),
                Name = txtName.Text.Trim(),
                Quantity = (int)numQuantity.Value,
                CabinetType = ((ComboItem<CabinetType>)cboType.SelectedItem!).Value,
                Width = numWidth.Value,
                Height = numHeight.Value,
                Depth = numDepth.Value,
                NumberOfDoors = (int)numDoors.Value,
                NumberOfDrawers = (int)numDrawers.Value,
                NumberOfShelves = (int)numShelves.Value,
                HasFaceFrame = chkFaceFrame.Checked,
                CarcassMaterial = ((ComboItem<MaterialType>)cboCarcassMaterial.SelectedItem!).Value,
                DoorMaterial = ((ComboItem<MaterialType>)cboDoorMaterial.SelectedItem!).Value,
                DoorStyle = ((ComboItem<DoorStyle>)cboDoorStyle.SelectedItem!).Value,
                Finish = ((ComboItem<FinishOption>)cboFinish.SelectedItem!).Value,
                HingeType = ((ComboItem<HardwareType>)cboHinges.SelectedItem!).Value,
                DrawerSlideType = ((ComboItem<HardwareType>)cboDrawerSlides.SelectedItem!).Value,
                PullType = ((ComboItem<HardwareType>)cboPulls.SelectedItem!).Value
            };

            DialogResult = DialogResult.OK;
            Close();
        }

        // Controls
        private TextBox txtName = null!;
        private ComboBox cboType = null!;
        private NumericUpDown numQuantity = null!;
        private NumericUpDown numWidth = null!;
        private NumericUpDown numHeight = null!;
        private NumericUpDown numDepth = null!;
        private NumericUpDown numDoors = null!;
        private NumericUpDown numDrawers = null!;
        private NumericUpDown numShelves = null!;
        private CheckBox chkFaceFrame = null!;
        private ComboBox cboCarcassMaterial = null!;
        private ComboBox cboDoorMaterial = null!;
        private ComboBox cboDoorStyle = null!;
        private ComboBox cboFinish = null!;
        private ComboBox cboHinges = null!;
        private ComboBox cboDrawerSlides = null!;
        private ComboBox cboPulls = null!;
        private Button btnCancel = null!;
        private Button btnSave = null!;
    }

    /// <summary>
    /// Helper class for combo box items with typed values
    /// </summary>
    public class ComboItem<T>
    {
        public string DisplayText { get; }
        public T Value { get; }

        public ComboItem(string displayText, T value)
        {
            DisplayText = displayText;
            Value = value;
        }

        public override string ToString() => DisplayText;
    }
}
