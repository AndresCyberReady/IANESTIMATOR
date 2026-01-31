using IANESTIMATOR.Models;
using IANESTIMATOR.Services;
using IANESTIMATOR.Utilities;
using System.Text.Json;

namespace IANESTIMATOR
{
    public partial class Form1 : Form
    {
        private readonly CabinetCalculatorService _calculatorService;
        private readonly PricingService _pricingService;
        private readonly CutListService _cutListService;
        private Estimate _currentEstimate;
        private bool _isDirty = false;
        private string? _currentFilePath = null;

        public Form1()
        {
            InitializeComponent();

            _calculatorService = new CabinetCalculatorService();
            _pricingService = new PricingService();
            _cutListService = new CutListService();
            _currentEstimate = new Estimate();

            InitializeDefaults();
            SetupEventHandlers();
            UpdateUI();
        }

        private void InitializeDefaults()
        {
            var pricing = _pricingService.LoadPricing();

            // Set default values from pricing data
            numLaborRate.Value = pricing.DefaultLaborRatePerHour;
            numWasteFactor.Value = pricing.DefaultWasteFactorPercent;
            numTaxRate.Value = pricing.DefaultTaxRate * 100; // Convert to percentage

            // Set default expiration date (30 days from now)
            dtpExpirationDate.Value = DateTime.Now.AddDays(Constants.DefaultQuoteValidDays);

            // Initialize estimate with defaults
            _currentEstimate.LaborRatePerHour = pricing.DefaultLaborRatePerHour;
            _currentEstimate.WasteFactorPercent = pricing.DefaultWasteFactorPercent;
            _currentEstimate.TaxRate = pricing.DefaultTaxRate;
            _currentEstimate.ExpirationDate = dtpExpirationDate.Value;
        }

        private void SetupEventHandlers()
        {
            // Menu handlers
            newToolStripMenuItem.Click += (s, e) => NewEstimate();
            openToolStripMenuItem.Click += (s, e) => OpenEstimate();
            saveToolStripMenuItem.Click += (s, e) => SaveEstimate();
            saveAsToolStripMenuItem.Click += (s, e) => SaveEstimateAs();
            exportPDFToolStripMenuItem.Click += (s, e) => ExportToPDF();
            exitToolStripMenuItem.Click += (s, e) => Close();

            // Cabinet list buttons
            btnAddCabinet.Click += (s, e) => AddCabinet();
            btnEditCabinet.Click += (s, e) => EditCabinet();
            btnDuplicateCabinet.Click += (s, e) => DuplicateCabinet();
            btnRemoveCabinet.Click += (s, e) => RemoveCabinet();
            btnClearAll.Click += (s, e) => ClearAllCabinets();

            // DataGridView selection
            dgvCabinets.SelectionChanged += (s, e) => UpdateButtonStates();
            dgvCabinets.CellDoubleClick += (s, e) => EditCabinet();

            // Estimate tab buttons
            btnRecalculate.Click += (s, e) => RecalculateEstimate();
            btnViewCutList.Click += (s, e) => ViewCutList();
            btnGeneratePDF.Click += (s, e) => ExportToPDF();

            // Project info changes
            txtProjectName.TextChanged += OnProjectInfoChanged;
            txtCustomerName.TextChanged += OnProjectInfoChanged;
            txtCustomerAddress.TextChanged += OnProjectInfoChanged;
            txtCustomerCity.TextChanged += OnProjectInfoChanged;
            txtCustomerState.TextChanged += OnProjectInfoChanged;
            txtCustomerZip.TextChanged += OnProjectInfoChanged;
            txtCustomerPhone.TextChanged += OnProjectInfoChanged;
            txtCustomerEmail.TextChanged += OnProjectInfoChanged;
            txtNotes.TextChanged += OnProjectInfoChanged;

            // Pricing config changes
            numLaborRate.ValueChanged += OnPricingConfigChanged;
            numWasteFactor.ValueChanged += OnPricingConfigChanged;
            numTaxRate.ValueChanged += OnPricingConfigChanged;
            dtpExpirationDate.ValueChanged += OnPricingConfigChanged;

            // Form closing
            FormClosing += OnFormClosing;
        }

        private void OnProjectInfoChanged(object? sender, EventArgs e)
        {
            _isDirty = true;
            SyncProjectInfoToEstimate();
        }

        private void OnPricingConfigChanged(object? sender, EventArgs e)
        {
            _isDirty = true;
            SyncPricingConfigToEstimate();
            RecalculateEstimate();
        }

        private void SyncProjectInfoToEstimate()
        {
            _currentEstimate.ProjectName = txtProjectName.Text;
            _currentEstimate.CustomerName = txtCustomerName.Text;
            _currentEstimate.CustomerAddress = txtCustomerAddress.Text;
            _currentEstimate.CustomerCity = txtCustomerCity.Text;
            _currentEstimate.CustomerState = txtCustomerState.Text;
            _currentEstimate.CustomerZip = txtCustomerZip.Text;
            _currentEstimate.CustomerPhone = txtCustomerPhone.Text;
            _currentEstimate.CustomerEmail = txtCustomerEmail.Text;
            _currentEstimate.Notes = txtNotes.Text;
            _currentEstimate.ExpirationDate = dtpExpirationDate.Value;
        }

        private void SyncPricingConfigToEstimate()
        {
            _currentEstimate.LaborRatePerHour = numLaborRate.Value;
            _currentEstimate.WasteFactorPercent = numWasteFactor.Value;
            _currentEstimate.TaxRate = numTaxRate.Value / 100m;
        }

        private void SyncEstimateToUI()
        {
            txtProjectName.Text = _currentEstimate.ProjectName;
            txtCustomerName.Text = _currentEstimate.CustomerName;
            txtCustomerAddress.Text = _currentEstimate.CustomerAddress;
            txtCustomerCity.Text = _currentEstimate.CustomerCity;
            txtCustomerState.Text = _currentEstimate.CustomerState;
            txtCustomerZip.Text = _currentEstimate.CustomerZip;
            txtCustomerPhone.Text = _currentEstimate.CustomerPhone;
            txtCustomerEmail.Text = _currentEstimate.CustomerEmail;
            txtNotes.Text = _currentEstimate.Notes;

            numLaborRate.Value = _currentEstimate.LaborRatePerHour;
            numWasteFactor.Value = _currentEstimate.WasteFactorPercent;
            numTaxRate.Value = _currentEstimate.TaxRate * 100;

            if (_currentEstimate.ExpirationDate.HasValue)
                dtpExpirationDate.Value = _currentEstimate.ExpirationDate.Value;

            RefreshCabinetList();
            UpdateEstimateDisplay();
        }

        private void UpdateUI()
        {
            RefreshCabinetList();
            UpdateButtonStates();
            UpdateStatusBar();
            UpdateEstimateDisplay();
        }

        private void UpdateButtonStates()
        {
            bool hasSelection = dgvCabinets.SelectedRows.Count > 0;
            bool hasCabinets = _currentEstimate.Cabinets.Count > 0;

            btnEditCabinet.Enabled = hasSelection;
            btnDuplicateCabinet.Enabled = hasSelection;
            btnRemoveCabinet.Enabled = hasSelection;
            btnClearAll.Enabled = hasCabinets;
            btnRecalculate.Enabled = hasCabinets;
            btnViewCutList.Enabled = hasCabinets;
            btnGeneratePDF.Enabled = hasCabinets;
            exportPDFToolStripMenuItem.Enabled = hasCabinets;
        }

        private void UpdateStatusBar()
        {
            int cabinetCount = _currentEstimate.TotalCabinetCount;
            decimal total = _currentEstimate.GrandTotal;

            toolStripStatusLabel1.Text = $"{cabinetCount} Cabinet{(cabinetCount != 1 ? "s" : "")}";
            toolStripStatusLabel2.Text = $"Estimated Total: {FormatHelper.ToCurrency(total)}";

            string title = "Cabinet Estimator";
            if (!string.IsNullOrEmpty(_currentEstimate.ProjectName))
                title = $"{_currentEstimate.ProjectName} - {title}";
            if (_isDirty)
                title = "*" + title;

            Text = title;
        }

        private void RefreshCabinetList()
        {
            dgvCabinets.Rows.Clear();

            foreach (var cabinet in _currentEstimate.Cabinets)
            {
                int rowIndex = dgvCabinets.Rows.Add();
                var row = dgvCabinets.Rows[rowIndex];

                row.Tag = cabinet;
                row.Cells["colName"].Value = cabinet.Name;
                row.Cells["colType"].Value = FormatHelper.GetCabinetTypeName(cabinet.CabinetType);
                row.Cells["colDimensions"].Value = cabinet.GetDimensionString();
                row.Cells["colDoors"].Value = cabinet.NumberOfDoors;
                row.Cells["colDrawers"].Value = cabinet.NumberOfDrawers;
                row.Cells["colMaterial"].Value = FormatHelper.GetMaterialName(cabinet.CarcassMaterial);
                row.Cells["colQuantity"].Value = cabinet.Quantity;
            }

            // Update summary
            lblCabinetSummary.Text = $"Total: {_currentEstimate.TotalCabinetCount} Cabinets | " +
                                     $"{_currentEstimate.TotalDoorCount} Doors | " +
                                     $"{_currentEstimate.TotalDrawerCount} Drawers";
        }

        private void UpdateEstimateDisplay()
        {
            // Materials breakdown
            dgvMaterials.Rows.Clear();
            foreach (var item in _currentEstimate.GetLineItemsByCategory(ItemCategory.Materials))
            {
                dgvMaterials.Rows.Add(item.Description, $"{item.Quantity:0.##}", item.Unit,
                    FormatHelper.ToCurrency(item.UnitPrice), FormatHelper.ToCurrency(item.ExtendedPrice));
            }

            // Hardware breakdown
            dgvHardware.Rows.Clear();
            foreach (var item in _currentEstimate.GetLineItemsByCategory(ItemCategory.Hardware))
            {
                dgvHardware.Rows.Add(item.Description, $"{item.Quantity:0}", item.Unit,
                    FormatHelper.ToCurrency(item.UnitPrice), FormatHelper.ToCurrency(item.ExtendedPrice));
            }

            // Cost summary
            lblMaterialsCost.Text = FormatHelper.ToCurrency(_currentEstimate.MaterialsCost);
            lblHardwareCost.Text = FormatHelper.ToCurrency(_currentEstimate.HardwareCost);
            lblFinishCost.Text = FormatHelper.ToCurrency(_currentEstimate.FinishCost);
            lblLaborHours.Text = FormatHelper.ToHours(_currentEstimate.EstimatedLaborHours);
            lblLaborCost.Text = FormatHelper.ToCurrency(_currentEstimate.LaborCost);
            lblSubtotal.Text = FormatHelper.ToCurrency(_currentEstimate.SubTotal);
            lblTaxAmount.Text = FormatHelper.ToCurrency(_currentEstimate.TaxAmount);
            lblGrandTotal.Text = FormatHelper.ToCurrency(_currentEstimate.GrandTotal);
            lblTimeline.Text = FormatHelper.ToWorkingDays(_currentEstimate.EstimatedWorkingDays);

            UpdateStatusBar();
        }

        #region Cabinet Operations

        private void AddCabinet()
        {
            using var form = new CabinetInputForm(_pricingService.LoadPricing());
            if (form.ShowDialog() == DialogResult.OK && form.Cabinet != null)
            {
                _currentEstimate.Cabinets.Add(form.Cabinet);
                _isDirty = true;
                RecalculateEstimate();
            }
        }

        private void EditCabinet()
        {
            if (dgvCabinets.SelectedRows.Count == 0) return;

            var cabinet = dgvCabinets.SelectedRows[0].Tag as Cabinet;
            if (cabinet == null) return;

            using var form = new CabinetInputForm(_pricingService.LoadPricing(), cabinet);
            if (form.ShowDialog() == DialogResult.OK && form.Cabinet != null)
            {
                // Replace the cabinet in the list
                int index = _currentEstimate.Cabinets.IndexOf(cabinet);
                if (index >= 0)
                {
                    _currentEstimate.Cabinets[index] = form.Cabinet;
                }
                _isDirty = true;
                RecalculateEstimate();
            }
        }

        private void DuplicateCabinet()
        {
            if (dgvCabinets.SelectedRows.Count == 0) return;

            var cabinet = dgvCabinets.SelectedRows[0].Tag as Cabinet;
            if (cabinet == null) return;

            var clone = cabinet.Clone();
            _currentEstimate.Cabinets.Add(clone);
            _isDirty = true;
            RecalculateEstimate();
        }

        private void RemoveCabinet()
        {
            if (dgvCabinets.SelectedRows.Count == 0) return;

            var cabinet = dgvCabinets.SelectedRows[0].Tag as Cabinet;
            if (cabinet == null) return;

            var result = MessageBox.Show(
                $"Remove cabinet '{cabinet.Name}'?",
                "Confirm Remove",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                _currentEstimate.Cabinets.Remove(cabinet);
                _isDirty = true;
                RecalculateEstimate();
            }
        }

        private void ClearAllCabinets()
        {
            var result = MessageBox.Show(
                "Remove all cabinets from this estimate?",
                "Confirm Clear All",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                _currentEstimate.Cabinets.Clear();
                _isDirty = true;
                RecalculateEstimate();
            }
        }

        #endregion

        #region File Operations

        private void NewEstimate()
        {
            if (!ConfirmDiscardChanges()) return;

            _currentEstimate = new Estimate();
            _currentFilePath = null;
            _isDirty = false;
            InitializeDefaults();
            SyncEstimateToUI();
            UpdateUI();
        }

        private void OpenEstimate()
        {
            if (!ConfirmDiscardChanges()) return;

            using var dialog = new OpenFileDialog
            {
                Filter = "Estimate Files (*.json)|*.json|All Files (*.*)|*.*",
                Title = "Open Estimate"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string json = File.ReadAllText(dialog.FileName);
                    var estimate = JsonSerializer.Deserialize<Estimate>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                    if (estimate != null)
                    {
                        _currentEstimate = estimate;
                        _currentFilePath = dialog.FileName;
                        _isDirty = false;
                        SyncEstimateToUI();
                        RecalculateEstimate();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error opening file: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveEstimate()
        {
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                SaveEstimateAs();
                return;
            }

            SaveToFile(_currentFilePath);
        }

        private void SaveEstimateAs()
        {
            using var dialog = new SaveFileDialog
            {
                Filter = "Estimate Files (*.json)|*.json|All Files (*.*)|*.*",
                Title = "Save Estimate",
                FileName = string.IsNullOrEmpty(_currentEstimate.ProjectName)
                    ? "estimate.json"
                    : $"{_currentEstimate.ProjectName.Replace(" ", "_")}.json"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                SaveToFile(dialog.FileName);
            }
        }

        private void SaveToFile(string filePath)
        {
            try
            {
                SyncProjectInfoToEstimate();
                var json = JsonSerializer.Serialize(_currentEstimate, new JsonSerializerOptions
                {
                    WriteIndented = true
                });
                File.WriteAllText(filePath, json);

                _currentFilePath = filePath;
                _isDirty = false;
                UpdateStatusBar();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error saving file: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool ConfirmDiscardChanges()
        {
            if (!_isDirty) return true;

            var result = MessageBox.Show(
                "You have unsaved changes. Do you want to save before continuing?",
                "Unsaved Changes",
                MessageBoxButtons.YesNoCancel,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                SaveEstimate();
                return !_isDirty; // Return true only if save succeeded
            }

            return result == DialogResult.No;
        }

        #endregion

        #region Calculations

        private void RecalculateEstimate()
        {
            SyncPricingConfigToEstimate();
            _calculatorService.CalculateEstimate(_currentEstimate);
            UpdateUI();
        }

        #endregion

        #region Export

        private void ExportToPDF()
        {
            if (_currentEstimate.Cabinets.Count == 0)
            {
                MessageBox.Show("Add some cabinets before generating a PDF.",
                    "No Cabinets", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var dialog = new SaveFileDialog
            {
                Filter = "PDF Files (*.pdf)|*.pdf",
                Title = "Export Estimate to PDF",
                FileName = string.IsNullOrEmpty(_currentEstimate.ProjectName)
                    ? $"Estimate_{DateTime.Now:yyyyMMdd}.pdf"
                    : $"{_currentEstimate.ProjectName.Replace(" ", "_")}_Estimate.pdf"
            };

            if (dialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    SyncProjectInfoToEstimate();
                    var pdfService = new PdfGeneratorService();
                    pdfService.GenerateQuotePdf(_currentEstimate, dialog.FileName);

                    var result = MessageBox.Show(
                        "PDF generated successfully. Would you like to open it?",
                        "Export Complete",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Information);

                    if (result == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                        {
                            FileName = dialog.FileName,
                            UseShellExecute = true
                        });
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error generating PDF: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ViewCutList()
        {
            if (_currentEstimate.CutList.Count == 0)
            {
                MessageBox.Show("No cut list available. Add cabinets and recalculate.",
                    "No Cut List", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            using var form = new CutListForm(_currentEstimate.CutList);
            form.ShowDialog();
        }

        #endregion

        private void OnFormClosing(object? sender, FormClosingEventArgs e)
        {
            if (!ConfirmDiscardChanges())
            {
                e.Cancel = true;
            }
        }
    }
}
