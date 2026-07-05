
namespace MONITOR
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.materialCard3 = new MaterialSkin.Controls.MaterialCard();
            this.tableLayoutPanel10 = new System.Windows.Forms.TableLayoutPanel();
            this.OpenButton = new MaterialSkin.Controls.MaterialButton();
            this.RunButton = new MaterialSkin.Controls.MaterialButton();
            this.SaveButton = new MaterialSkin.Controls.MaterialButton();
            this.DeleteButton = new MaterialSkin.Controls.MaterialButton();
            this.PauseButton = new MaterialSkin.Controls.MaterialButton();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.mButtonPort = new MaterialSkin.Controls.MaterialButton();
            this.mComboBoxPort = new MaterialSkin.Controls.MaterialComboBox();
            this.materialCard1 = new MaterialSkin.Controls.MaterialCard();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.mListViewData = new MaterialSkin.Controls.MaterialListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.materialCard2 = new MaterialSkin.Controls.MaterialCard();
            this.batteryLayoutPanel = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBoxBattery = new System.Windows.Forms.PictureBox();
            this.TextBox = new MaterialSkin.Controls.MaterialMaskedTextBox();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.gmap = new GMap.NET.WindowsForms.GMapControl();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
            this.AChart = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            this.GChart = new LiveChartsCore.SkiaSharpView.WinForms.CartesianChart();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.PauseToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.SaveToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.OpenToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.StartToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.DeleteToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.BatteryToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.materialCard3.SuspendLayout();
            this.tableLayoutPanel10.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.materialCard1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.materialCard2.SuspendLayout();
            this.batteryLayoutPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBattery)).BeginInit();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            this.tableLayoutPanel8.SuspendLayout();
            this.SuspendLayout();
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.81853F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 76.18147F));
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel6, 1, 0);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 64);
            this.tableLayoutPanel2.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.Padding = new System.Windows.Forms.Padding(5);
            this.tableLayoutPanel2.RowCount = 1;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 873F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(1092, 883);
            this.tableLayoutPanel2.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 247F));
            this.tableLayoutPanel3.Controls.Add(this.materialCard3, 0, 3);
            this.tableLayoutPanel3.Controls.Add(this.tableLayoutPanel5, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.materialCard1, 0, 1);
            this.tableLayoutPanel3.Controls.Add(this.materialCard2, 0, 2);
            this.tableLayoutPanel3.Location = new System.Drawing.Point(8, 8);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 4;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 6.518905F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 93.48109F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 70F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 60F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(246, 867);
            this.tableLayoutPanel3.TabIndex = 1;
            // 
            // materialCard3
            // 
            this.materialCard3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.materialCard3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.materialCard3.Controls.Add(this.tableLayoutPanel10);
            this.materialCard3.Depth = 0;
            this.materialCard3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard3.Location = new System.Drawing.Point(5, 816);
            this.materialCard3.Margin = new System.Windows.Forms.Padding(5, 10, 5, 5);
            this.materialCard3.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard3.Name = "materialCard3";
            this.materialCard3.Padding = new System.Windows.Forms.Padding(15, 5, 5, 5);
            this.materialCard3.Size = new System.Drawing.Size(237, 46);
            this.materialCard3.TabIndex = 5;
            // 
            // tableLayoutPanel10
            // 
            this.tableLayoutPanel10.ColumnCount = 5;
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel10.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.tableLayoutPanel10.Controls.Add(this.OpenButton, 3, 0);
            this.tableLayoutPanel10.Controls.Add(this.RunButton, 0, 0);
            this.tableLayoutPanel10.Controls.Add(this.SaveButton, 2, 0);
            this.tableLayoutPanel10.Controls.Add(this.DeleteButton, 4, 0);
            this.tableLayoutPanel10.Controls.Add(this.PauseButton, 1, 0);
            this.tableLayoutPanel10.Location = new System.Drawing.Point(0, 2);
            this.tableLayoutPanel10.Name = "tableLayoutPanel10";
            this.tableLayoutPanel10.RowCount = 1;
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel10.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 36F));
            this.tableLayoutPanel10.Size = new System.Drawing.Size(237, 36);
            this.tableLayoutPanel10.TabIndex = 4;
            // 
            // OpenButton
            // 
            this.OpenButton.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.OpenButton.AutoSize = false;
            this.OpenButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.OpenButton.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.OpenButton.Depth = 0;
            this.OpenButton.HighEmphasis = true;
            this.OpenButton.Icon = global::MONITOR.Properties.Resources.folder_open_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            this.OpenButton.Location = new System.Drawing.Point(146, 4);
            this.OpenButton.Margin = new System.Windows.Forms.Padding(5, 4, 4, 4);
            this.OpenButton.MouseState = MaterialSkin.MouseState.HOVER;
            this.OpenButton.Name = "OpenButton";
            this.OpenButton.NoAccentTextColor = System.Drawing.Color.Empty;
            this.OpenButton.Size = new System.Drawing.Size(38, 28);
            this.OpenButton.TabIndex = 6;
            this.OpenToolTip.SetToolTip(this.OpenButton, "Открыть сохранённые \r\nданные");
            this.OpenButton.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.OpenButton.UseAccentColor = false;
            this.OpenButton.UseVisualStyleBackColor = true;
            this.OpenButton.Click += new System.EventHandler(this.OpenButton_Click);
            // 
            // RunButton
            // 
            this.RunButton.AllowDrop = true;
            this.RunButton.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.RunButton.AutoSize = false;
            this.RunButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.RunButton.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.RunButton.Depth = 0;
            this.RunButton.HighEmphasis = true;
            this.RunButton.Icon = global::MONITOR.Properties.Resources.motion_play_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            this.RunButton.Location = new System.Drawing.Point(7, 4);
            this.RunButton.Margin = new System.Windows.Forms.Padding(7, 4, 4, 4);
            this.RunButton.MouseState = MaterialSkin.MouseState.HOVER;
            this.RunButton.Name = "RunButton";
            this.RunButton.NoAccentTextColor = System.Drawing.Color.Empty;
            this.RunButton.Size = new System.Drawing.Size(36, 28);
            this.RunButton.TabIndex = 5;
            this.StartToolTip.SetToolTip(this.RunButton, "Запуск отрисовки\r\nграфиков");
            this.RunButton.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.RunButton.UseAccentColor = false;
            this.RunButton.UseVisualStyleBackColor = true;
            this.RunButton.Click += new System.EventHandler(this.RunButton_Click);
            // 
            // SaveButton
            // 
            this.SaveButton.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.SaveButton.AutoSize = false;
            this.SaveButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.SaveButton.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.SaveButton.Depth = 0;
            this.SaveButton.HighEmphasis = true;
            this.SaveButton.Icon = global::MONITOR.Properties.Resources.file_save_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            this.SaveButton.Location = new System.Drawing.Point(99, 4);
            this.SaveButton.Margin = new System.Windows.Forms.Padding(5, 4, 4, 4);
            this.SaveButton.MouseState = MaterialSkin.MouseState.HOVER;
            this.SaveButton.Name = "SaveButton";
            this.SaveButton.NoAccentTextColor = System.Drawing.Color.Empty;
            this.SaveButton.Size = new System.Drawing.Size(38, 28);
            this.SaveButton.TabIndex = 5;
            this.SaveToolTip.SetToolTip(this.SaveButton, "Сохранить данные");
            this.SaveButton.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.SaveButton.UseAccentColor = false;
            this.SaveButton.UseVisualStyleBackColor = true;
            this.SaveButton.Click += new System.EventHandler(this.SaveButton_Click);
            // 
            // DeleteButton
            // 
            this.DeleteButton.AccessibleRole = System.Windows.Forms.AccessibleRole.Grip;
            this.DeleteButton.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DeleteButton.AutoSize = false;
            this.DeleteButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.DeleteButton.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.DeleteButton.Depth = 0;
            this.DeleteButton.HighEmphasis = true;
            this.DeleteButton.Icon = global::MONITOR.Properties.Resources.delete_forever_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            this.DeleteButton.Location = new System.Drawing.Point(193, 4);
            this.DeleteButton.Margin = new System.Windows.Forms.Padding(5, 4, 6, 4);
            this.DeleteButton.MouseState = MaterialSkin.MouseState.HOVER;
            this.DeleteButton.Name = "DeleteButton";
            this.DeleteButton.NoAccentTextColor = System.Drawing.Color.Empty;
            this.DeleteButton.Size = new System.Drawing.Size(38, 28);
            this.DeleteButton.TabIndex = 7;
            this.DeleteToolTip.SetToolTip(this.DeleteButton, "Очистить данные ");
            this.DeleteButton.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.DeleteButton.UseAccentColor = false;
            this.DeleteButton.UseVisualStyleBackColor = true;
            this.DeleteButton.Click += new System.EventHandler(this.DeleteButton_Click);
            // 
            // PauseButton
            // 
            this.PauseButton.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.PauseButton.AutoSize = false;
            this.PauseButton.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.PauseButton.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.PauseButton.Depth = 0;
            this.PauseButton.HighEmphasis = true;
            this.PauseButton.Icon = global::MONITOR.Properties.Resources.pause_circle_24dp_E3E3E3_FILL0_wght400_GRAD0_opsz24;
            this.PauseButton.Location = new System.Drawing.Point(52, 4);
            this.PauseButton.Margin = new System.Windows.Forms.Padding(5, 4, 4, 4);
            this.PauseButton.MouseState = MaterialSkin.MouseState.HOVER;
            this.PauseButton.Name = "PauseButton";
            this.PauseButton.NoAccentTextColor = System.Drawing.Color.Empty;
            this.PauseButton.Size = new System.Drawing.Size(38, 28);
            this.PauseButton.TabIndex = 4;
            this.PauseToolTip.SetToolTip(this.PauseButton, "Остановить отрисовку \r\nграфиков");
            this.PauseButton.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.PauseButton.UseAccentColor = false;
            this.PauseButton.UseVisualStyleBackColor = true;
            this.PauseButton.Click += new System.EventHandler(this.PauseButton_Click);
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 2;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Controls.Add(this.mButtonPort, 1, 0);
            this.tableLayoutPanel5.Controls.Add(this.mComboBoxPort, 0, 0);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel5.Margin = new System.Windows.Forms.Padding(0);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 1;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(247, 48);
            this.tableLayoutPanel5.TabIndex = 1;
            // 
            // mButtonPort
            // 
            this.mButtonPort.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mButtonPort.AutoSize = false;
            this.mButtonPort.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.mButtonPort.Density = MaterialSkin.Controls.MaterialButton.MaterialButtonDensity.Default;
            this.mButtonPort.Depth = 0;
            this.mButtonPort.HighEmphasis = true;
            this.mButtonPort.Icon = null;
            this.mButtonPort.Location = new System.Drawing.Point(123, 4);
            this.mButtonPort.Margin = new System.Windows.Forms.Padding(0, 4, 4, 1);
            this.mButtonPort.MouseState = MaterialSkin.MouseState.HOVER;
            this.mButtonPort.Name = "mButtonPort";
            this.mButtonPort.NoAccentTextColor = System.Drawing.Color.Empty;
            this.mButtonPort.Size = new System.Drawing.Size(120, 43);
            this.mButtonPort.TabIndex = 3;
            this.mButtonPort.Text = "Открыть";
            this.mButtonPort.Type = MaterialSkin.Controls.MaterialButton.MaterialButtonType.Contained;
            this.mButtonPort.UseAccentColor = false;
            this.mButtonPort.UseVisualStyleBackColor = true;
            this.mButtonPort.Click += new System.EventHandler(this.mButtonPort_Click);
            // 
            // mComboBoxPort
            // 
            this.mComboBoxPort.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.mComboBoxPort.AutoResize = false;
            this.mComboBoxPort.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.mComboBoxPort.Depth = 0;
            this.mComboBoxPort.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.mComboBoxPort.DropDownHeight = 174;
            this.mComboBoxPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.mComboBoxPort.DropDownWidth = 121;
            this.mComboBoxPort.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            this.mComboBoxPort.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.mComboBoxPort.FormattingEnabled = true;
            this.mComboBoxPort.Hint = "COM Порт";
            this.mComboBoxPort.IntegralHeight = false;
            this.mComboBoxPort.ItemHeight = 43;
            this.mComboBoxPort.Location = new System.Drawing.Point(3, 3);
            this.mComboBoxPort.MaxDropDownItems = 4;
            this.mComboBoxPort.MouseState = MaterialSkin.MouseState.OUT;
            this.mComboBoxPort.Name = "mComboBoxPort";
            this.mComboBoxPort.Size = new System.Drawing.Size(117, 49);
            this.mComboBoxPort.StartIndex = 0;
            this.mComboBoxPort.TabIndex = 3;
            this.BatteryToolTip.SetToolTip(this.mComboBoxPort, "Выбери COM-порт");
            // 
            // materialCard1
            // 
            this.materialCard1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.materialCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.materialCard1.Controls.Add(this.tableLayoutPanel1);
            this.materialCard1.Depth = 0;
            this.materialCard1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard1.Location = new System.Drawing.Point(5, 58);
            this.materialCard1.Margin = new System.Windows.Forms.Padding(5, 10, 5, 5);
            this.materialCard1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard1.Name = "materialCard1";
            this.materialCard1.Padding = new System.Windows.Forms.Padding(10);
            this.materialCard1.Size = new System.Drawing.Size(237, 673);
            this.materialCard1.TabIndex = 2;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 1;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 238F));
            this.tableLayoutPanel1.Controls.Add(this.mListViewData, 0, 0);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Margin = new System.Windows.Forms.Padding(10);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(231, 666);
            this.tableLayoutPanel1.TabIndex = 0;
            this.BatteryToolTip.SetToolTip(this.tableLayoutPanel1, "Параметры полета");
            // 
            // mListViewData
            // 
            this.mListViewData.AutoSizeTable = true;
            this.mListViewData.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.mListViewData.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.mListViewData.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2});
            this.mListViewData.Depth = 0;
            this.mListViewData.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mListViewData.Font = new System.Drawing.Font("Microsoft Sans Serif", 22F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.mListViewData.FullRowSelect = true;
            this.mListViewData.HideSelection = false;
            this.mListViewData.Location = new System.Drawing.Point(3, 3);
            this.mListViewData.MinimumSize = new System.Drawing.Size(200, 100);
            this.mListViewData.MouseLocation = new System.Drawing.Point(-1, -1);
            this.mListViewData.MouseState = MaterialSkin.MouseState.OUT;
            this.mListViewData.MultiSelect = false;
            this.mListViewData.Name = "mListViewData";
            this.mListViewData.OwnerDraw = true;
            this.mListViewData.Scrollable = false;
            this.mListViewData.Size = new System.Drawing.Size(240, 100);
            this.mListViewData.TabIndex = 11;
            this.BatteryToolTip.SetToolTip(this.mListViewData, "Параметры полета");
            this.mListViewData.UseCompatibleStateImageBehavior = false;
            this.mListViewData.View = System.Windows.Forms.View.Details;
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Параметр";
            this.columnHeader1.Width = 120;
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "Значение";
            this.columnHeader2.Width = 120;
            // 
            // materialCard2
            // 
            this.materialCard2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.materialCard2.Controls.Add(this.batteryLayoutPanel);
            this.materialCard2.Depth = 0;
            this.materialCard2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.materialCard2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard2.Location = new System.Drawing.Point(5, 746);
            this.materialCard2.Margin = new System.Windows.Forms.Padding(5, 10, 5, 5);
            this.materialCard2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard2.Name = "materialCard2";
            this.materialCard2.Padding = new System.Windows.Forms.Padding(8, 5, 8, 5);
            this.materialCard2.Size = new System.Drawing.Size(237, 55);
            this.materialCard2.TabIndex = 4;
            this.BatteryToolTip.SetToolTip(this.materialCard2, "Заряд батареи");
            // 
            // batteryLayoutPanel
            // 
            this.batteryLayoutPanel.AutoSize = true;
            this.batteryLayoutPanel.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.batteryLayoutPanel.ColumnCount = 2;
            this.batteryLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 40F));
            this.batteryLayoutPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.batteryLayoutPanel.Controls.Add(this.pictureBoxBattery, 0, 0);
            this.batteryLayoutPanel.Controls.Add(this.TextBox, 1, 0);
            this.batteryLayoutPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.batteryLayoutPanel.Location = new System.Drawing.Point(8, 2);
            this.batteryLayoutPanel.Name = "batteryLayoutPanel";
            this.batteryLayoutPanel.RowCount = 1;
            this.batteryLayoutPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 48F));
            this.batteryLayoutPanel.Size = new System.Drawing.Size(221, 48);
            this.batteryLayoutPanel.TabIndex = 1;
            // 
            // pictureBoxBattery
            // 
            this.pictureBoxBattery.BackColor = System.Drawing.Color.Transparent;
            this.pictureBoxBattery.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pictureBoxBattery.Location = new System.Drawing.Point(0, 0);
            this.pictureBoxBattery.Margin = new System.Windows.Forms.Padding(0, 0, 4, 0);
            this.pictureBoxBattery.Name = "pictureBoxBattery";
            this.pictureBoxBattery.Size = new System.Drawing.Size(36, 48);
            this.pictureBoxBattery.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBoxBattery.TabIndex = 0;
            this.pictureBoxBattery.TabStop = false;
            this.BatteryToolTip.SetToolTip(this.pictureBoxBattery, "Заряд батареи\r\n");
            // 
            // TextBox
            // 
            this.TextBox.AllowPromptAsInput = true;
            this.TextBox.AnimateReadOnly = false;
            this.TextBox.AsciiOnly = false;
            this.TextBox.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.TextBox.BeepOnError = false;
            this.TextBox.CutCopyMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.TextBox.Depth = 0;
            this.TextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.TextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.TextBox.HidePromptOnLeave = false;
            this.TextBox.HideSelection = true;
            this.TextBox.InsertKeyMode = System.Windows.Forms.InsertKeyMode.Default;
            this.TextBox.LeadingIcon = null;
            this.TextBox.Location = new System.Drawing.Point(43, 3);
            this.TextBox.Mask = "";
            this.TextBox.MaxLength = 32767;
            this.TextBox.MouseState = MaterialSkin.MouseState.OUT;
            this.TextBox.Name = "TextBox";
            this.TextBox.PasswordChar = '\0';
            this.TextBox.PrefixSuffixText = "Заряд: ";
            this.TextBox.PromptChar = '_';
            this.TextBox.ReadOnly = true;
            this.TextBox.RejectInputOnFirstFailure = false;
            this.TextBox.ResetOnPrompt = true;
            this.TextBox.ResetOnSpace = true;
            this.TextBox.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.TextBox.SelectedText = "";
            this.TextBox.SelectionLength = 0;
            this.TextBox.SelectionStart = 0;
            this.TextBox.ShortcutsEnabled = true;
            this.TextBox.Size = new System.Drawing.Size(175, 48);
            this.TextBox.SkipLiterals = true;
            this.TextBox.TabIndex = 0;
            this.TextBox.TabStop = false;
            this.TextBox.Text = "—";
            this.TextBox.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.TextBox.TextMaskFormat = System.Windows.Forms.MaskFormat.IncludeLiterals;
            this.BatteryToolTip.SetToolTip(this.TextBox, "Заряд батареи");
            this.TextBox.TrailingIcon = null;
            this.TextBox.UseSystemPasswordChar = false;
            this.TextBox.ValidatingType = null;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 1;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle());
            this.tableLayoutPanel6.Controls.Add(this.tableLayoutPanel7, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.tableLayoutPanel8, 0, 1);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(265, 8);
            this.tableLayoutPanel6.Margin = new System.Windows.Forms.Padding(3, 3, 0, 0);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 2;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 48.2509F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 51.7491F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(822, 870);
            this.tableLayoutPanel6.TabIndex = 4;
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 2;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 23.91827F));
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 76.08173F));
            this.tableLayoutPanel7.Controls.Add(this.gmap, 1, 0);
            this.tableLayoutPanel7.Controls.Add(this.tableLayoutPanel4, 0, 0);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel7.Margin = new System.Windows.Forms.Padding(0, 0, 3, 3);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 1;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(842, 416);
            this.tableLayoutPanel7.TabIndex = 7;
            // 
            // gmap
            // 
            this.gmap.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gmap.AutoSize = true;
            this.gmap.Bearing = 0F;
            this.gmap.CanDragMap = true;
            this.gmap.EmptyTileColor = System.Drawing.Color.Navy;
            this.gmap.GrayScaleMode = false;
            this.gmap.HelperLineOption = GMap.NET.WindowsForms.HelperLineOptions.DontShow;
            this.gmap.LevelsKeepInMemory = 5;
            this.gmap.Location = new System.Drawing.Point(211, 5);
            this.gmap.Margin = new System.Windows.Forms.Padding(10, 5, 30, 15);
            this.gmap.MarkersEnabled = true;
            this.gmap.MaxZoom = 2;
            this.gmap.MinZoom = 2;
            this.gmap.MouseWheelZoomEnabled = true;
            this.gmap.MouseWheelZoomType = GMap.NET.MouseWheelZoomType.MousePositionAndCenter;
            this.gmap.Name = "gmap";
            this.gmap.NegativeMode = false;
            this.gmap.PolygonsEnabled = true;
            this.gmap.RetryLoadTile = 0;
            this.gmap.RoutesEnabled = true;
            this.gmap.ScaleMode = GMap.NET.WindowsForms.ScaleModes.Integer;
            this.gmap.SelectedAreaFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(65)))), ((int)(((byte)(105)))), ((int)(((byte)(225)))));
            this.gmap.ShowTileGridLines = false;
            this.gmap.Size = new System.Drawing.Size(601, 396);
            this.gmap.TabIndex = 7;
            this.gmap.Zoom = 0D;
            this.gmap.Load += new System.EventHandler(this.gmap_Load);
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 1;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel4.Controls.Add(this.pictureBox2, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.pictureBox3, 0, 1);
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(193, 391);
            this.tableLayoutPanel4.TabIndex = 3;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(0, 0, 3, 3);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(190, 192);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox2.TabIndex = 1;
            this.pictureBox2.TabStop = false;
            this.BatteryToolTip.SetToolTip(this.pictureBox2, "Авиагоризонт");
            this.pictureBox2.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox2_Paint);
            // 
            // pictureBox3
            // 
            this.pictureBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox3.Location = new System.Drawing.Point(0, 198);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(0, 3, 3, 0);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(190, 193);
            this.pictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox3.TabIndex = 2;
            this.pictureBox3.TabStop = false;
            this.BatteryToolTip.SetToolTip(this.pictureBox3, "Компас");
            this.pictureBox3.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox3_Paint);
            // 
            // tableLayoutPanel8
            // 
            this.tableLayoutPanel8.ColumnCount = 1;
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel8.Controls.Add(this.AChart, 0, 0);
            this.tableLayoutPanel8.Controls.Add(this.GChart, 0, 1);
            this.tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel8.Location = new System.Drawing.Point(3, 419);
            this.tableLayoutPanel8.Margin = new System.Windows.Forms.Padding(3, 0, 0, 0);
            this.tableLayoutPanel8.Name = "tableLayoutPanel8";
            this.tableLayoutPanel8.RowCount = 2;
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50.74627F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 49.25373F));
            this.tableLayoutPanel8.Size = new System.Drawing.Size(842, 451);
            this.tableLayoutPanel8.TabIndex = 8;
            // 
            // AChart
            // 
            this.AChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.AChart.AutoSize = true;
            this.AChart.Location = new System.Drawing.Point(3, 3);
            this.AChart.Margin = new System.Windows.Forms.Padding(3, 3, 0, 0);
            this.AChart.MatchAxesScreenDataRatio = false;
            this.AChart.Name = "AChart";
            this.AChart.Size = new System.Drawing.Size(839, 225);
            this.AChart.TabIndex = 0;
            this.BatteryToolTip.SetToolTip(this.AChart, "График ускорений");
            // 
            // GChart
            // 
            this.GChart.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.GChart.AutoSize = true;
            this.GChart.Location = new System.Drawing.Point(3, 231);
            this.GChart.Margin = new System.Windows.Forms.Padding(3, 3, 0, 0);
            this.GChart.MatchAxesScreenDataRatio = false;
            this.GChart.Name = "GChart";
            this.GChart.Size = new System.Drawing.Size(839, 220);
            this.GChart.TabIndex = 1;
            this.StartToolTip.SetToolTip(this.GChart, "График угловых скоростей");
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(1098, 950);
            this.Controls.Add(this.tableLayoutPanel2);
            this.Name = "Form1";
            this.Text = "Монитор";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel3.ResumeLayout(false);
            this.materialCard3.ResumeLayout(false);
            this.tableLayoutPanel10.ResumeLayout(false);
            this.tableLayoutPanel5.ResumeLayout(false);
            this.materialCard1.ResumeLayout(false);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.materialCard2.ResumeLayout(false);
            this.materialCard2.PerformLayout();
            this.batteryLayoutPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxBattery)).EndInit();
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel7.ResumeLayout(false);
            this.tableLayoutPanel7.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            this.tableLayoutPanel8.ResumeLayout(false);
            this.tableLayoutPanel8.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel3;
        public System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel6;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel7;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel4;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel8;
        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart AChart;
        private LiveChartsCore.SkiaSharpView.WinForms.CartesianChart GChart;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel5;
        public MaterialSkin.Controls.MaterialButton mButtonPort;
        public MaterialSkin.Controls.MaterialComboBox mComboBoxPort;
        private MaterialSkin.Controls.MaterialCard materialCard1;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        public MaterialSkin.Controls.MaterialListView mListViewData;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private MaterialSkin.Controls.MaterialCard materialCard2;
        private System.Windows.Forms.TableLayoutPanel batteryLayoutPanel;
        private System.Windows.Forms.PictureBox pictureBoxBattery;
        private System.Windows.Forms.ToolTip PauseToolTip;
        private System.Windows.Forms.ToolTip SaveToolTip;
        private System.Windows.Forms.ToolTip OpenToolTip;
        private System.Windows.Forms.ToolTip StartToolTip;
        private System.Windows.Forms.ToolTip DeleteToolTip;
        public GMap.NET.WindowsForms.GMapControl gmap;
        private MaterialSkin.Controls.MaterialCard materialCard3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel10;
        public MaterialSkin.Controls.MaterialButton OpenButton;
        public MaterialSkin.Controls.MaterialButton RunButton;
        public MaterialSkin.Controls.MaterialButton SaveButton;
        public MaterialSkin.Controls.MaterialButton DeleteButton;
        public MaterialSkin.Controls.MaterialButton PauseButton;
        private MaterialSkin.Controls.MaterialMaskedTextBox TextBox;
        private System.Windows.Forms.ToolTip BatteryToolTip;
    }
}

