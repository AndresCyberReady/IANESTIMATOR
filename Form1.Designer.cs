namespace IANESTIMATOR
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            // Menu Strip
            menuStrip1 = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            newToolStripMenuItem = new ToolStripMenuItem();
            openToolStripMenuItem = new ToolStripMenuItem();
            saveToolStripMenuItem = new ToolStripMenuItem();
            saveAsToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            exportPDFToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            exitToolStripMenuItem = new ToolStripMenuItem();

            // Status Strip
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();

            // Tab Control
            tabControl1 = new TabControl();
            tabProjectInfo = new TabPage();
            tabCabinets = new TabPage();
            tabEstimate = new TabPage();

            // Project Info Tab Controls
            grpCustomerInfo = new GroupBox();
            lblCustomerName = new Label();
            txtCustomerName = new TextBox();
            lblCustomerAddress = new Label();
            txtCustomerAddress = new TextBox();
            lblCustomerCity = new Label();
            txtCustomerCity = new TextBox();
            lblCustomerState = new Label();
            txtCustomerState = new TextBox();
            lblCustomerZip = new Label();
            txtCustomerZip = new TextBox();
            lblCustomerPhone = new Label();
            txtCustomerPhone = new TextBox();
            lblCustomerEmail = new Label();
            txtCustomerEmail = new TextBox();

            grpProjectDetails = new GroupBox();
            lblProjectName = new Label();
            txtProjectName = new TextBox();
            lblExpirationDate = new Label();
            dtpExpirationDate = new DateTimePicker();

            grpPricingConfig = new GroupBox();
            lblLaborRate = new Label();
            numLaborRate = new NumericUpDown();
            lblWasteFactor = new Label();
            numWasteFactor = new NumericUpDown();
            lblTaxRate = new Label();
            numTaxRate = new NumericUpDown();

            grpNotes = new GroupBox();
            txtNotes = new TextBox();

            // Cabinets Tab Controls
            dgvCabinets = new DataGridView();
            colName = new DataGridViewTextBoxColumn();
            colType = new DataGridViewTextBoxColumn();
            colDimensions = new DataGridViewTextBoxColumn();
            colDoors = new DataGridViewTextBoxColumn();
            colDrawers = new DataGridViewTextBoxColumn();
            colMaterial = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();

            panelCabinetButtons = new Panel();
            btnAddCabinet = new Button();
            btnEditCabinet = new Button();
            btnDuplicateCabinet = new Button();
            btnRemoveCabinet = new Button();
            btnClearAll = new Button();
            lblCabinetSummary = new Label();

            // Estimate Tab Controls
            panelEstimateTop = new Panel();
            btnRecalculate = new Button();

            grpMaterialsBreakdown = new GroupBox();
            dgvMaterials = new DataGridView();
            colMatDescription = new DataGridViewTextBoxColumn();
            colMatQty = new DataGridViewTextBoxColumn();
            colMatUnit = new DataGridViewTextBoxColumn();
            colMatUnitPrice = new DataGridViewTextBoxColumn();
            colMatExtPrice = new DataGridViewTextBoxColumn();

            grpHardwareBreakdown = new GroupBox();
            dgvHardware = new DataGridView();
            colHwDescription = new DataGridViewTextBoxColumn();
            colHwQty = new DataGridViewTextBoxColumn();
            colHwUnit = new DataGridViewTextBoxColumn();
            colHwUnitPrice = new DataGridViewTextBoxColumn();
            colHwExtPrice = new DataGridViewTextBoxColumn();

            grpCostSummary = new GroupBox();
            lblMaterialsLabel = new Label();
            lblMaterialsCost = new Label();
            lblHardwareLabel = new Label();
            lblHardwareCost = new Label();
            lblFinishLabel = new Label();
            lblFinishCost = new Label();
            lblLaborLabel = new Label();
            lblLaborHours = new Label();
            lblLaborCostLabel = new Label();
            lblLaborCost = new Label();
            lblSubtotalLabel = new Label();
            lblSubtotal = new Label();
            lblTaxLabel = new Label();
            lblTaxAmount = new Label();
            lblGrandTotalLabel = new Label();
            lblGrandTotal = new Label();
            lblTimelineLabel = new Label();
            lblTimeline = new Label();

            panelEstimateButtons = new Panel();
            btnViewCutList = new Button();
            btnGeneratePDF = new Button();

            // Suspend layout
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            tabControl1.SuspendLayout();
            tabProjectInfo.SuspendLayout();
            tabCabinets.SuspendLayout();
            tabEstimate.SuspendLayout();
            grpCustomerInfo.SuspendLayout();
            grpProjectDetails.SuspendLayout();
            grpPricingConfig.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numLaborRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numWasteFactor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numTaxRate).BeginInit();
            grpNotes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCabinets).BeginInit();
            panelCabinetButtons.SuspendLayout();
            panelEstimateTop.SuspendLayout();
            grpMaterialsBreakdown.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMaterials).BeginInit();
            grpHardwareBreakdown.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHardware).BeginInit();
            grpCostSummary.SuspendLayout();
            panelEstimateButtons.SuspendLayout();
            SuspendLayout();

            // menuStrip1
            menuStrip1.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1200, 24);
            menuStrip1.TabIndex = 0;

            // fileToolStripMenuItem
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] {
                newToolStripMenuItem, openToolStripMenuItem, saveToolStripMenuItem, saveAsToolStripMenuItem,
                toolStripSeparator1, exportPDFToolStripMenuItem, toolStripSeparator2, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(37, 20);
            fileToolStripMenuItem.Text = "&File";

            // newToolStripMenuItem
            newToolStripMenuItem.Name = "newToolStripMenuItem";
            newToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.N;
            newToolStripMenuItem.Size = new Size(195, 22);
            newToolStripMenuItem.Text = "&New Estimate";

            // openToolStripMenuItem
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.O;
            openToolStripMenuItem.Size = new Size(195, 22);
            openToolStripMenuItem.Text = "&Open...";

            // saveToolStripMenuItem
            saveToolStripMenuItem.Name = "saveToolStripMenuItem";
            saveToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.S;
            saveToolStripMenuItem.Size = new Size(195, 22);
            saveToolStripMenuItem.Text = "&Save";

            // saveAsToolStripMenuItem
            saveAsToolStripMenuItem.Name = "saveAsToolStripMenuItem";
            saveAsToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
            saveAsToolStripMenuItem.Size = new Size(195, 22);
            saveAsToolStripMenuItem.Text = "Save &As...";

            // exportPDFToolStripMenuItem
            exportPDFToolStripMenuItem.Name = "exportPDFToolStripMenuItem";
            exportPDFToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.P;
            exportPDFToolStripMenuItem.Size = new Size(195, 22);
            exportPDFToolStripMenuItem.Text = "Export to &PDF...";

            // exitToolStripMenuItem
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(195, 22);
            exitToolStripMenuItem.Text = "E&xit";

            // statusStrip1
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, toolStripStatusLabel2 });
            statusStrip1.Location = new Point(0, 728);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Size = new Size(1200, 22);
            statusStrip1.TabIndex = 1;

            // toolStripStatusLabel1
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(70, 17);
            toolStripStatusLabel1.Text = "0 Cabinets";

            // toolStripStatusLabel2
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(130, 17);
            toolStripStatusLabel2.Text = "Estimated Total: $0.00";
            toolStripStatusLabel2.Spring = true;
            toolStripStatusLabel2.TextAlign = ContentAlignment.MiddleRight;

            // tabControl1
            tabControl1.Controls.Add(tabProjectInfo);
            tabControl1.Controls.Add(tabCabinets);
            tabControl1.Controls.Add(tabEstimate);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 24);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1200, 704);
            tabControl1.TabIndex = 2;

            // tabProjectInfo
            tabProjectInfo.Controls.Add(grpNotes);
            tabProjectInfo.Controls.Add(grpPricingConfig);
            tabProjectInfo.Controls.Add(grpProjectDetails);
            tabProjectInfo.Controls.Add(grpCustomerInfo);
            tabProjectInfo.Location = new Point(4, 24);
            tabProjectInfo.Name = "tabProjectInfo";
            tabProjectInfo.Padding = new Padding(10);
            tabProjectInfo.Size = new Size(1192, 676);
            tabProjectInfo.TabIndex = 0;
            tabProjectInfo.Text = "Project Info";
            tabProjectInfo.UseVisualStyleBackColor = true;

            // grpCustomerInfo
            grpCustomerInfo.Location = new Point(13, 13);
            grpCustomerInfo.Name = "grpCustomerInfo";
            grpCustomerInfo.Size = new Size(560, 230);
            grpCustomerInfo.TabIndex = 0;
            grpCustomerInfo.TabStop = false;
            grpCustomerInfo.Text = "Customer Information";

            // Customer Name
            lblCustomerName.AutoSize = true;
            lblCustomerName.Location = new Point(15, 30);
            lblCustomerName.Text = "Name:";
            grpCustomerInfo.Controls.Add(lblCustomerName);

            txtCustomerName.Location = new Point(100, 27);
            txtCustomerName.Size = new Size(440, 23);
            grpCustomerInfo.Controls.Add(txtCustomerName);

            // Customer Address
            lblCustomerAddress.AutoSize = true;
            lblCustomerAddress.Location = new Point(15, 60);
            lblCustomerAddress.Text = "Address:";
            grpCustomerInfo.Controls.Add(lblCustomerAddress);

            txtCustomerAddress.Location = new Point(100, 57);
            txtCustomerAddress.Size = new Size(440, 23);
            grpCustomerInfo.Controls.Add(txtCustomerAddress);

            // City, State, Zip
            lblCustomerCity.AutoSize = true;
            lblCustomerCity.Location = new Point(15, 90);
            lblCustomerCity.Text = "City:";
            grpCustomerInfo.Controls.Add(lblCustomerCity);

            txtCustomerCity.Location = new Point(100, 87);
            txtCustomerCity.Size = new Size(200, 23);
            grpCustomerInfo.Controls.Add(txtCustomerCity);

            lblCustomerState.AutoSize = true;
            lblCustomerState.Location = new Point(310, 90);
            lblCustomerState.Text = "State:";
            grpCustomerInfo.Controls.Add(lblCustomerState);

            txtCustomerState.Location = new Point(355, 87);
            txtCustomerState.Size = new Size(50, 23);
            grpCustomerInfo.Controls.Add(txtCustomerState);

            lblCustomerZip.AutoSize = true;
            lblCustomerZip.Location = new Point(415, 90);
            lblCustomerZip.Text = "Zip:";
            grpCustomerInfo.Controls.Add(lblCustomerZip);

            txtCustomerZip.Location = new Point(450, 87);
            txtCustomerZip.Size = new Size(90, 23);
            grpCustomerInfo.Controls.Add(txtCustomerZip);

            // Phone
            lblCustomerPhone.AutoSize = true;
            lblCustomerPhone.Location = new Point(15, 120);
            lblCustomerPhone.Text = "Phone:";
            grpCustomerInfo.Controls.Add(lblCustomerPhone);

            txtCustomerPhone.Location = new Point(100, 117);
            txtCustomerPhone.Size = new Size(200, 23);
            grpCustomerInfo.Controls.Add(txtCustomerPhone);

            // Email
            lblCustomerEmail.AutoSize = true;
            lblCustomerEmail.Location = new Point(15, 150);
            lblCustomerEmail.Text = "Email:";
            grpCustomerInfo.Controls.Add(lblCustomerEmail);

            txtCustomerEmail.Location = new Point(100, 147);
            txtCustomerEmail.Size = new Size(300, 23);
            grpCustomerInfo.Controls.Add(txtCustomerEmail);

            // grpProjectDetails
            grpProjectDetails.Location = new Point(590, 13);
            grpProjectDetails.Name = "grpProjectDetails";
            grpProjectDetails.Size = new Size(400, 110);
            grpProjectDetails.TabIndex = 1;
            grpProjectDetails.TabStop = false;
            grpProjectDetails.Text = "Project Details";

            lblProjectName.AutoSize = true;
            lblProjectName.Location = new Point(15, 30);
            lblProjectName.Text = "Project Name:";
            grpProjectDetails.Controls.Add(lblProjectName);

            txtProjectName.Location = new Point(110, 27);
            txtProjectName.Size = new Size(270, 23);
            grpProjectDetails.Controls.Add(txtProjectName);

            lblExpirationDate.AutoSize = true;
            lblExpirationDate.Location = new Point(15, 60);
            lblExpirationDate.Text = "Quote Valid Until:";
            grpProjectDetails.Controls.Add(lblExpirationDate);

            dtpExpirationDate.Location = new Point(130, 57);
            dtpExpirationDate.Size = new Size(200, 23);
            grpProjectDetails.Controls.Add(dtpExpirationDate);

            // grpPricingConfig
            grpPricingConfig.Location = new Point(590, 130);
            grpPricingConfig.Name = "grpPricingConfig";
            grpPricingConfig.Size = new Size(400, 130);
            grpPricingConfig.TabIndex = 2;
            grpPricingConfig.TabStop = false;
            grpPricingConfig.Text = "Pricing Configuration";

            lblLaborRate.AutoSize = true;
            lblLaborRate.Location = new Point(15, 30);
            lblLaborRate.Text = "Labor Rate ($/hr):";
            grpPricingConfig.Controls.Add(lblLaborRate);

            numLaborRate.DecimalPlaces = 2;
            numLaborRate.Location = new Point(130, 27);
            numLaborRate.Maximum = 500;
            numLaborRate.Minimum = 10;
            numLaborRate.Size = new Size(100, 23);
            numLaborRate.Value = 65;
            grpPricingConfig.Controls.Add(numLaborRate);

            lblWasteFactor.AutoSize = true;
            lblWasteFactor.Location = new Point(15, 60);
            lblWasteFactor.Text = "Waste Factor (%):";
            grpPricingConfig.Controls.Add(lblWasteFactor);

            numWasteFactor.DecimalPlaces = 1;
            numWasteFactor.Location = new Point(130, 57);
            numWasteFactor.Maximum = 30;
            numWasteFactor.Minimum = 5;
            numWasteFactor.Size = new Size(100, 23);
            numWasteFactor.Value = 12;
            grpPricingConfig.Controls.Add(numWasteFactor);

            lblTaxRate.AutoSize = true;
            lblTaxRate.Location = new Point(15, 90);
            lblTaxRate.Text = "Tax Rate (%):";
            grpPricingConfig.Controls.Add(lblTaxRate);

            numTaxRate.DecimalPlaces = 2;
            numTaxRate.Location = new Point(130, 87);
            numTaxRate.Maximum = 20;
            numTaxRate.Size = new Size(100, 23);
            numTaxRate.Value = 8.25m;
            grpPricingConfig.Controls.Add(numTaxRate);

            // grpNotes
            grpNotes.Location = new Point(13, 250);
            grpNotes.Name = "grpNotes";
            grpNotes.Size = new Size(560, 200);
            grpNotes.TabIndex = 3;
            grpNotes.TabStop = false;
            grpNotes.Text = "Project Notes";

            txtNotes.Location = new Point(15, 25);
            txtNotes.Multiline = true;
            txtNotes.ScrollBars = ScrollBars.Vertical;
            txtNotes.Size = new Size(530, 160);
            grpNotes.Controls.Add(txtNotes);

            // tabCabinets
            tabCabinets.Controls.Add(dgvCabinets);
            tabCabinets.Controls.Add(panelCabinetButtons);
            tabCabinets.Location = new Point(4, 24);
            tabCabinets.Name = "tabCabinets";
            tabCabinets.Padding = new Padding(10);
            tabCabinets.Size = new Size(1192, 676);
            tabCabinets.TabIndex = 1;
            tabCabinets.Text = "Cabinets";
            tabCabinets.UseVisualStyleBackColor = true;

            // panelCabinetButtons
            panelCabinetButtons.Controls.Add(btnAddCabinet);
            panelCabinetButtons.Controls.Add(btnEditCabinet);
            panelCabinetButtons.Controls.Add(btnDuplicateCabinet);
            panelCabinetButtons.Controls.Add(btnRemoveCabinet);
            panelCabinetButtons.Controls.Add(btnClearAll);
            panelCabinetButtons.Controls.Add(lblCabinetSummary);
            panelCabinetButtons.Dock = DockStyle.Bottom;
            panelCabinetButtons.Location = new Point(10, 606);
            panelCabinetButtons.Name = "panelCabinetButtons";
            panelCabinetButtons.Size = new Size(1172, 60);
            panelCabinetButtons.TabIndex = 1;

            btnAddCabinet.Location = new Point(10, 15);
            btnAddCabinet.Name = "btnAddCabinet";
            btnAddCabinet.Size = new Size(100, 30);
            btnAddCabinet.TabIndex = 0;
            btnAddCabinet.Text = "Add Cabinet";
            btnAddCabinet.UseVisualStyleBackColor = true;

            btnEditCabinet.Location = new Point(120, 15);
            btnEditCabinet.Name = "btnEditCabinet";
            btnEditCabinet.Size = new Size(100, 30);
            btnEditCabinet.TabIndex = 1;
            btnEditCabinet.Text = "Edit";
            btnEditCabinet.UseVisualStyleBackColor = true;

            btnDuplicateCabinet.Location = new Point(230, 15);
            btnDuplicateCabinet.Name = "btnDuplicateCabinet";
            btnDuplicateCabinet.Size = new Size(100, 30);
            btnDuplicateCabinet.TabIndex = 2;
            btnDuplicateCabinet.Text = "Duplicate";
            btnDuplicateCabinet.UseVisualStyleBackColor = true;

            btnRemoveCabinet.Location = new Point(340, 15);
            btnRemoveCabinet.Name = "btnRemoveCabinet";
            btnRemoveCabinet.Size = new Size(100, 30);
            btnRemoveCabinet.TabIndex = 3;
            btnRemoveCabinet.Text = "Remove";
            btnRemoveCabinet.UseVisualStyleBackColor = true;

            btnClearAll.Location = new Point(450, 15);
            btnClearAll.Name = "btnClearAll";
            btnClearAll.Size = new Size(100, 30);
            btnClearAll.TabIndex = 4;
            btnClearAll.Text = "Clear All";
            btnClearAll.UseVisualStyleBackColor = true;

            lblCabinetSummary.AutoSize = true;
            lblCabinetSummary.Location = new Point(600, 22);
            lblCabinetSummary.Name = "lblCabinetSummary";
            lblCabinetSummary.Size = new Size(200, 15);
            lblCabinetSummary.Text = "Total: 0 Cabinets | 0 Doors | 0 Drawers";

            // dgvCabinets
            dgvCabinets.AllowUserToAddRows = false;
            dgvCabinets.AllowUserToDeleteRows = false;
            dgvCabinets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCabinets.Columns.AddRange(new DataGridViewColumn[] { colName, colType, colDimensions, colDoors, colDrawers, colMaterial, colQuantity });
            dgvCabinets.Dock = DockStyle.Fill;
            dgvCabinets.Location = new Point(10, 10);
            dgvCabinets.MultiSelect = false;
            dgvCabinets.Name = "dgvCabinets";
            dgvCabinets.ReadOnly = true;
            dgvCabinets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCabinets.Size = new Size(1172, 596);
            dgvCabinets.TabIndex = 0;

            // DataGridView Columns
            colName.HeaderText = "Name";
            colName.Name = "colName";
            colName.ReadOnly = true;
            colName.Width = 100;

            colType.HeaderText = "Type";
            colType.Name = "colType";
            colType.ReadOnly = true;
            colType.Width = 120;

            colDimensions.HeaderText = "Dimensions";
            colDimensions.Name = "colDimensions";
            colDimensions.ReadOnly = true;
            colDimensions.Width = 180;

            colDoors.HeaderText = "Doors";
            colDoors.Name = "colDoors";
            colDoors.ReadOnly = true;
            colDoors.Width = 60;

            colDrawers.HeaderText = "Drawers";
            colDrawers.Name = "colDrawers";
            colDrawers.ReadOnly = true;
            colDrawers.Width = 70;

            colMaterial.HeaderText = "Material";
            colMaterial.Name = "colMaterial";
            colMaterial.ReadOnly = true;
            colMaterial.Width = 150;

            colQuantity.HeaderText = "Qty";
            colQuantity.Name = "colQuantity";
            colQuantity.ReadOnly = true;
            colQuantity.Width = 50;

            // tabEstimate
            tabEstimate.Controls.Add(grpCostSummary);
            tabEstimate.Controls.Add(grpHardwareBreakdown);
            tabEstimate.Controls.Add(grpMaterialsBreakdown);
            tabEstimate.Controls.Add(panelEstimateTop);
            tabEstimate.Controls.Add(panelEstimateButtons);
            tabEstimate.Location = new Point(4, 24);
            tabEstimate.Name = "tabEstimate";
            tabEstimate.Padding = new Padding(10);
            tabEstimate.Size = new Size(1192, 676);
            tabEstimate.TabIndex = 2;
            tabEstimate.Text = "Estimate";
            tabEstimate.UseVisualStyleBackColor = true;

            // panelEstimateTop
            panelEstimateTop.Controls.Add(btnRecalculate);
            panelEstimateTop.Dock = DockStyle.Top;
            panelEstimateTop.Location = new Point(10, 10);
            panelEstimateTop.Name = "panelEstimateTop";
            panelEstimateTop.Size = new Size(1172, 40);
            panelEstimateTop.TabIndex = 0;

            btnRecalculate.Location = new Point(0, 5);
            btnRecalculate.Name = "btnRecalculate";
            btnRecalculate.Size = new Size(120, 30);
            btnRecalculate.TabIndex = 0;
            btnRecalculate.Text = "Recalculate";
            btnRecalculate.UseVisualStyleBackColor = true;

            // grpMaterialsBreakdown
            grpMaterialsBreakdown.Location = new Point(13, 55);
            grpMaterialsBreakdown.Name = "grpMaterialsBreakdown";
            grpMaterialsBreakdown.Size = new Size(700, 200);
            grpMaterialsBreakdown.TabIndex = 1;
            grpMaterialsBreakdown.TabStop = false;
            grpMaterialsBreakdown.Text = "Materials Breakdown";

            dgvMaterials.AllowUserToAddRows = false;
            dgvMaterials.AllowUserToDeleteRows = false;
            dgvMaterials.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMaterials.Columns.AddRange(new DataGridViewColumn[] { colMatDescription, colMatQty, colMatUnit, colMatUnitPrice, colMatExtPrice });
            dgvMaterials.Dock = DockStyle.Fill;
            dgvMaterials.Location = new Point(3, 19);
            dgvMaterials.Name = "dgvMaterials";
            dgvMaterials.ReadOnly = true;
            dgvMaterials.Size = new Size(694, 178);
            dgvMaterials.TabIndex = 0;
            grpMaterialsBreakdown.Controls.Add(dgvMaterials);

            colMatDescription.HeaderText = "Description";
            colMatDescription.Name = "colMatDescription";
            colMatDescription.ReadOnly = true;
            colMatDescription.Width = 250;

            colMatQty.HeaderText = "Qty";
            colMatQty.Name = "colMatQty";
            colMatQty.ReadOnly = true;
            colMatQty.Width = 60;

            colMatUnit.HeaderText = "Unit";
            colMatUnit.Name = "colMatUnit";
            colMatUnit.ReadOnly = true;
            colMatUnit.Width = 100;

            colMatUnitPrice.HeaderText = "Unit Price";
            colMatUnitPrice.Name = "colMatUnitPrice";
            colMatUnitPrice.ReadOnly = true;
            colMatUnitPrice.Width = 100;

            colMatExtPrice.HeaderText = "Extended";
            colMatExtPrice.Name = "colMatExtPrice";
            colMatExtPrice.ReadOnly = true;
            colMatExtPrice.Width = 100;

            // grpHardwareBreakdown
            grpHardwareBreakdown.Location = new Point(13, 265);
            grpHardwareBreakdown.Name = "grpHardwareBreakdown";
            grpHardwareBreakdown.Size = new Size(700, 180);
            grpHardwareBreakdown.TabIndex = 2;
            grpHardwareBreakdown.TabStop = false;
            grpHardwareBreakdown.Text = "Hardware Breakdown";

            dgvHardware.AllowUserToAddRows = false;
            dgvHardware.AllowUserToDeleteRows = false;
            dgvHardware.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvHardware.Columns.AddRange(new DataGridViewColumn[] { colHwDescription, colHwQty, colHwUnit, colHwUnitPrice, colHwExtPrice });
            dgvHardware.Dock = DockStyle.Fill;
            dgvHardware.Location = new Point(3, 19);
            dgvHardware.Name = "dgvHardware";
            dgvHardware.ReadOnly = true;
            dgvHardware.Size = new Size(694, 158);
            dgvHardware.TabIndex = 0;
            grpHardwareBreakdown.Controls.Add(dgvHardware);

            colHwDescription.HeaderText = "Description";
            colHwDescription.Name = "colHwDescription";
            colHwDescription.ReadOnly = true;
            colHwDescription.Width = 250;

            colHwQty.HeaderText = "Qty";
            colHwQty.Name = "colHwQty";
            colHwQty.ReadOnly = true;
            colHwQty.Width = 60;

            colHwUnit.HeaderText = "Unit";
            colHwUnit.Name = "colHwUnit";
            colHwUnit.ReadOnly = true;
            colHwUnit.Width = 100;

            colHwUnitPrice.HeaderText = "Unit Price";
            colHwUnitPrice.Name = "colHwUnitPrice";
            colHwUnitPrice.ReadOnly = true;
            colHwUnitPrice.Width = 100;

            colHwExtPrice.HeaderText = "Extended";
            colHwExtPrice.Name = "colHwExtPrice";
            colHwExtPrice.ReadOnly = true;
            colHwExtPrice.Width = 100;

            // grpCostSummary
            grpCostSummary.Location = new Point(730, 55);
            grpCostSummary.Name = "grpCostSummary";
            grpCostSummary.Size = new Size(280, 350);
            grpCostSummary.TabIndex = 3;
            grpCostSummary.TabStop = false;
            grpCostSummary.Text = "Cost Summary";

            int yPos = 30;
            int labelX = 15;
            int valueX = 170;
            int rowHeight = 28;

            lblMaterialsLabel.AutoSize = true;
            lblMaterialsLabel.Location = new Point(labelX, yPos);
            lblMaterialsLabel.Text = "Materials:";
            grpCostSummary.Controls.Add(lblMaterialsLabel);

            lblMaterialsCost.AutoSize = true;
            lblMaterialsCost.Location = new Point(valueX, yPos);
            lblMaterialsCost.Text = "$0.00";
            lblMaterialsCost.Font = new Font(lblMaterialsCost.Font, FontStyle.Bold);
            grpCostSummary.Controls.Add(lblMaterialsCost);

            yPos += rowHeight;
            lblHardwareLabel.AutoSize = true;
            lblHardwareLabel.Location = new Point(labelX, yPos);
            lblHardwareLabel.Text = "Hardware:";
            grpCostSummary.Controls.Add(lblHardwareLabel);

            lblHardwareCost.AutoSize = true;
            lblHardwareCost.Location = new Point(valueX, yPos);
            lblHardwareCost.Text = "$0.00";
            lblHardwareCost.Font = new Font(lblHardwareCost.Font, FontStyle.Bold);
            grpCostSummary.Controls.Add(lblHardwareCost);

            yPos += rowHeight;
            lblFinishLabel.AutoSize = true;
            lblFinishLabel.Location = new Point(labelX, yPos);
            lblFinishLabel.Text = "Finishing:";
            grpCostSummary.Controls.Add(lblFinishLabel);

            lblFinishCost.AutoSize = true;
            lblFinishCost.Location = new Point(valueX, yPos);
            lblFinishCost.Text = "$0.00";
            lblFinishCost.Font = new Font(lblFinishCost.Font, FontStyle.Bold);
            grpCostSummary.Controls.Add(lblFinishCost);

            yPos += rowHeight;
            lblLaborLabel.AutoSize = true;
            lblLaborLabel.Location = new Point(labelX, yPos);
            lblLaborLabel.Text = "Labor Hours:";
            grpCostSummary.Controls.Add(lblLaborLabel);

            lblLaborHours.AutoSize = true;
            lblLaborHours.Location = new Point(valueX, yPos);
            lblLaborHours.Text = "0 hrs";
            grpCostSummary.Controls.Add(lblLaborHours);

            yPos += rowHeight;
            lblLaborCostLabel.AutoSize = true;
            lblLaborCostLabel.Location = new Point(labelX, yPos);
            lblLaborCostLabel.Text = "Labor Cost:";
            grpCostSummary.Controls.Add(lblLaborCostLabel);

            lblLaborCost.AutoSize = true;
            lblLaborCost.Location = new Point(valueX, yPos);
            lblLaborCost.Text = "$0.00";
            lblLaborCost.Font = new Font(lblLaborCost.Font, FontStyle.Bold);
            grpCostSummary.Controls.Add(lblLaborCost);

            yPos += rowHeight + 10;
            lblSubtotalLabel.AutoSize = true;
            lblSubtotalLabel.Location = new Point(labelX, yPos);
            lblSubtotalLabel.Text = "Subtotal:";
            grpCostSummary.Controls.Add(lblSubtotalLabel);

            lblSubtotal.AutoSize = true;
            lblSubtotal.Location = new Point(valueX, yPos);
            lblSubtotal.Text = "$0.00";
            lblSubtotal.Font = new Font(lblSubtotal.Font, FontStyle.Bold);
            grpCostSummary.Controls.Add(lblSubtotal);

            yPos += rowHeight;
            lblTaxLabel.AutoSize = true;
            lblTaxLabel.Location = new Point(labelX, yPos);
            lblTaxLabel.Text = "Tax:";
            grpCostSummary.Controls.Add(lblTaxLabel);

            lblTaxAmount.AutoSize = true;
            lblTaxAmount.Location = new Point(valueX, yPos);
            lblTaxAmount.Text = "$0.00";
            grpCostSummary.Controls.Add(lblTaxAmount);

            yPos += rowHeight + 10;
            lblGrandTotalLabel.AutoSize = true;
            lblGrandTotalLabel.Location = new Point(labelX, yPos);
            lblGrandTotalLabel.Text = "GRAND TOTAL:";
            lblGrandTotalLabel.Font = new Font(lblGrandTotalLabel.Font.FontFamily, 11, FontStyle.Bold);
            grpCostSummary.Controls.Add(lblGrandTotalLabel);

            lblGrandTotal.AutoSize = true;
            lblGrandTotal.Location = new Point(valueX - 20, yPos);
            lblGrandTotal.Text = "$0.00";
            lblGrandTotal.Font = new Font(lblGrandTotal.Font.FontFamily, 11, FontStyle.Bold);
            lblGrandTotal.ForeColor = Color.DarkGreen;
            grpCostSummary.Controls.Add(lblGrandTotal);

            yPos += rowHeight + 20;
            lblTimelineLabel.AutoSize = true;
            lblTimelineLabel.Location = new Point(labelX, yPos);
            lblTimelineLabel.Text = "Timeline:";
            grpCostSummary.Controls.Add(lblTimelineLabel);

            lblTimeline.AutoSize = true;
            lblTimeline.Location = new Point(valueX - 50, yPos);
            lblTimeline.Text = "0 working days";
            grpCostSummary.Controls.Add(lblTimeline);

            // panelEstimateButtons
            panelEstimateButtons.Controls.Add(btnViewCutList);
            panelEstimateButtons.Controls.Add(btnGeneratePDF);
            panelEstimateButtons.Dock = DockStyle.Bottom;
            panelEstimateButtons.Location = new Point(10, 606);
            panelEstimateButtons.Name = "panelEstimateButtons";
            panelEstimateButtons.Size = new Size(1172, 60);
            panelEstimateButtons.TabIndex = 4;

            btnViewCutList.Location = new Point(10, 15);
            btnViewCutList.Name = "btnViewCutList";
            btnViewCutList.Size = new Size(120, 30);
            btnViewCutList.TabIndex = 0;
            btnViewCutList.Text = "View Cut List";
            btnViewCutList.UseVisualStyleBackColor = true;

            btnGeneratePDF.Location = new Point(140, 15);
            btnGeneratePDF.Name = "btnGeneratePDF";
            btnGeneratePDF.Size = new Size(140, 30);
            btnGeneratePDF.TabIndex = 1;
            btnGeneratePDF.Text = "Generate PDF Quote";
            btnGeneratePDF.UseVisualStyleBackColor = true;

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 750);
            Controls.Add(tabControl1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            MinimumSize = new Size(1000, 600);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Cabinet Estimator";

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabProjectInfo.ResumeLayout(false);
            tabCabinets.ResumeLayout(false);
            tabEstimate.ResumeLayout(false);
            grpCustomerInfo.ResumeLayout(false);
            grpCustomerInfo.PerformLayout();
            grpProjectDetails.ResumeLayout(false);
            grpProjectDetails.PerformLayout();
            grpPricingConfig.ResumeLayout(false);
            grpPricingConfig.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numLaborRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)numWasteFactor).EndInit();
            ((System.ComponentModel.ISupportInitialize)numTaxRate).EndInit();
            grpNotes.ResumeLayout(false);
            grpNotes.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCabinets).EndInit();
            panelCabinetButtons.ResumeLayout(false);
            panelCabinetButtons.PerformLayout();
            panelEstimateTop.ResumeLayout(false);
            grpMaterialsBreakdown.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvMaterials).EndInit();
            grpHardwareBreakdown.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvHardware).EndInit();
            grpCostSummary.ResumeLayout(false);
            grpCostSummary.PerformLayout();
            panelEstimateButtons.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        // Menu
        private MenuStrip menuStrip1;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem newToolStripMenuItem;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem saveToolStripMenuItem;
        private ToolStripMenuItem saveAsToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem exportPDFToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem exitToolStripMenuItem;

        // Status
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel toolStripStatusLabel2;

        // Tabs
        private TabControl tabControl1;
        private TabPage tabProjectInfo;
        private TabPage tabCabinets;
        private TabPage tabEstimate;

        // Project Info Tab
        private GroupBox grpCustomerInfo;
        private Label lblCustomerName;
        private TextBox txtCustomerName;
        private Label lblCustomerAddress;
        private TextBox txtCustomerAddress;
        private Label lblCustomerCity;
        private TextBox txtCustomerCity;
        private Label lblCustomerState;
        private TextBox txtCustomerState;
        private Label lblCustomerZip;
        private TextBox txtCustomerZip;
        private Label lblCustomerPhone;
        private TextBox txtCustomerPhone;
        private Label lblCustomerEmail;
        private TextBox txtCustomerEmail;

        private GroupBox grpProjectDetails;
        private Label lblProjectName;
        private TextBox txtProjectName;
        private Label lblExpirationDate;
        private DateTimePicker dtpExpirationDate;

        private GroupBox grpPricingConfig;
        private Label lblLaborRate;
        private NumericUpDown numLaborRate;
        private Label lblWasteFactor;
        private NumericUpDown numWasteFactor;
        private Label lblTaxRate;
        private NumericUpDown numTaxRate;

        private GroupBox grpNotes;
        private TextBox txtNotes;

        // Cabinets Tab
        private DataGridView dgvCabinets;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colType;
        private DataGridViewTextBoxColumn colDimensions;
        private DataGridViewTextBoxColumn colDoors;
        private DataGridViewTextBoxColumn colDrawers;
        private DataGridViewTextBoxColumn colMaterial;
        private DataGridViewTextBoxColumn colQuantity;

        private Panel panelCabinetButtons;
        private Button btnAddCabinet;
        private Button btnEditCabinet;
        private Button btnDuplicateCabinet;
        private Button btnRemoveCabinet;
        private Button btnClearAll;
        private Label lblCabinetSummary;

        // Estimate Tab
        private Panel panelEstimateTop;
        private Button btnRecalculate;

        private GroupBox grpMaterialsBreakdown;
        private DataGridView dgvMaterials;
        private DataGridViewTextBoxColumn colMatDescription;
        private DataGridViewTextBoxColumn colMatQty;
        private DataGridViewTextBoxColumn colMatUnit;
        private DataGridViewTextBoxColumn colMatUnitPrice;
        private DataGridViewTextBoxColumn colMatExtPrice;

        private GroupBox grpHardwareBreakdown;
        private DataGridView dgvHardware;
        private DataGridViewTextBoxColumn colHwDescription;
        private DataGridViewTextBoxColumn colHwQty;
        private DataGridViewTextBoxColumn colHwUnit;
        private DataGridViewTextBoxColumn colHwUnitPrice;
        private DataGridViewTextBoxColumn colHwExtPrice;

        private GroupBox grpCostSummary;
        private Label lblMaterialsLabel;
        private Label lblMaterialsCost;
        private Label lblHardwareLabel;
        private Label lblHardwareCost;
        private Label lblFinishLabel;
        private Label lblFinishCost;
        private Label lblLaborLabel;
        private Label lblLaborHours;
        private Label lblLaborCostLabel;
        private Label lblLaborCost;
        private Label lblSubtotalLabel;
        private Label lblSubtotal;
        private Label lblTaxLabel;
        private Label lblTaxAmount;
        private Label lblGrandTotalLabel;
        private Label lblGrandTotal;
        private Label lblTimelineLabel;
        private Label lblTimeline;

        private Panel panelEstimateButtons;
        private Button btnViewCutList;
        private Button btnGeneratePDF;
    }
}
