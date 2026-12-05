namespace BTreeDbms
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            grpRecord = new GroupBox();
            lblKey = new Label();
            txtKey = new TextBox();
            lblData = new Label();
            txtData = new TextBox();
            btnSearch = new Button();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            grpResult = new GroupBox();
            lblResult = new Label();
            grpDatabase = new GroupBox();
            lblCount = new Label();
            numCount = new NumericUpDown();
            btnFillRandom = new Button();
            btnTest = new Button();
            btnClear = new Button();
            tabMain = new TabControl();
            tabTree = new TabPage();
            btnExpandAll = new Button();
            btnCollapseAll = new Button();
            lblTreeHint = new Label();
            treeView = new TreeView();
            tabTest = new TabPage();
            gridTest = new DataGridView();
            colNumber = new DataGridViewTextBoxColumn();
            colKey = new DataGridViewTextBoxColumn();
            colComparisons = new DataGridViewTextBoxColumn();
            colNodes = new DataGridViewTextBoxColumn();
            lblAverage = new Label();
            btnCopyTable = new Button();
            tabLog = new TabPage();
            lstLog = new ListBox();
            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            grpRecord.SuspendLayout();
            grpResult.SuspendLayout();
            grpDatabase.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCount).BeginInit();
            tabMain.SuspendLayout();
            tabTree.SuspendLayout();
            tabTest.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)gridTest).BeginInit();
            tabLog.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            //
            // grpRecord
            //
            grpRecord.Controls.Add(lblKey);
            grpRecord.Controls.Add(txtKey);
            grpRecord.Controls.Add(lblData);
            grpRecord.Controls.Add(txtData);
            grpRecord.Controls.Add(btnSearch);
            grpRecord.Controls.Add(btnAdd);
            grpRecord.Controls.Add(btnEdit);
            grpRecord.Controls.Add(btnDelete);
            grpRecord.Location = new Point(12, 12);
            grpRecord.Name = "grpRecord";
            grpRecord.Size = new Size(320, 235);
            grpRecord.TabIndex = 0;
            grpRecord.TabStop = false;
            grpRecord.Text = "Запис (ключ + дані)";
            //
            // lblKey
            //
            lblKey.AutoSize = true;
            lblKey.Location = new Point(15, 28);
            lblKey.Name = "lblKey";
            lblKey.Size = new Size(133, 20);
            lblKey.TabIndex = 0;
            lblKey.Text = "Ключ (ціле число):";
            //
            // txtKey
            //
            txtKey.Location = new Point(15, 50);
            txtKey.MaxLength = 11;
            txtKey.Name = "txtKey";
            txtKey.Size = new Size(290, 27);
            txtKey.TabIndex = 1;
            //
            // lblData
            //
            lblData.AutoSize = true;
            lblData.Location = new Point(15, 84);
            lblData.Name = "lblData";
            lblData.Size = new Size(165, 20);
            lblData.TabIndex = 2;
            lblData.Text = "Дані (до 20 символів):";
            //
            // txtData
            //
            txtData.Location = new Point(15, 106);
            txtData.MaxLength = 20;
            txtData.Name = "txtData";
            txtData.Size = new Size(290, 27);
            txtData.TabIndex = 3;
            //
            // btnSearch
            //
            btnSearch.Location = new Point(15, 145);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(140, 36);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Знайти";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            //
            // btnAdd
            //
            btnAdd.Location = new Point(165, 145);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 36);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Додати";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            //
            // btnEdit
            //
            btnEdit.Location = new Point(15, 189);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(140, 36);
            btnEdit.TabIndex = 6;
            btnEdit.Text = "Редагувати";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            //
            // btnDelete
            //
            btnDelete.Location = new Point(165, 189);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 36);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Видалити";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            //
            // grpResult
            //
            grpResult.Controls.Add(lblResult);
            grpResult.Location = new Point(12, 253);
            grpResult.Name = "grpResult";
            grpResult.Size = new Size(320, 150);
            grpResult.TabIndex = 1;
            grpResult.TabStop = false;
            grpResult.Text = "Результат операції";
            //
            // lblResult
            //
            lblResult.Location = new Point(10, 25);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(300, 115);
            lblResult.TabIndex = 0;
            lblResult.Text = "Введіть ключ і виберіть дію.";
            //
            // grpDatabase
            //
            grpDatabase.Controls.Add(lblCount);
            grpDatabase.Controls.Add(numCount);
            grpDatabase.Controls.Add(btnFillRandom);
            grpDatabase.Controls.Add(btnTest);
            grpDatabase.Controls.Add(btnClear);
            grpDatabase.Location = new Point(12, 409);
            grpDatabase.Name = "grpDatabase";
            grpDatabase.Size = new Size(320, 222);
            grpDatabase.TabIndex = 2;
            grpDatabase.TabStop = false;
            grpDatabase.Text = "База даних";
            //
            // lblCount
            //
            lblCount.AutoSize = true;
            lblCount.Location = new Point(15, 28);
            lblCount.Name = "lblCount";
            lblCount.Size = new Size(213, 20);
            lblCount.TabIndex = 0;
            lblCount.Text = "Кількість випадкових записів:";
            //
            // numCount
            //
            numCount.Location = new Point(15, 50);
            numCount.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCount.Name = "numCount";
            numCount.Size = new Size(290, 27);
            numCount.TabIndex = 1;
            numCount.Value = new decimal(new int[] { 10000, 0, 0, 0 });
            //
            // btnFillRandom
            //
            btnFillRandom.Location = new Point(15, 86);
            btnFillRandom.Name = "btnFillRandom";
            btnFillRandom.Size = new Size(290, 36);
            btnFillRandom.TabIndex = 2;
            btnFillRandom.Text = "Заповнити випадковими записами";
            btnFillRandom.UseVisualStyleBackColor = true;
            btnFillRandom.Click += btnFillRandom_Click;
            //
            // btnTest
            //
            btnTest.Location = new Point(15, 130);
            btnTest.Name = "btnTest";
            btnTest.Size = new Size(290, 36);
            btnTest.TabIndex = 3;
            btnTest.Text = "Тест: 25 пошуків (таблиця 3.1)";
            btnTest.UseVisualStyleBackColor = true;
            btnTest.Click += btnTest_Click;
            //
            // btnClear
            //
            btnClear.Location = new Point(15, 174);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(290, 36);
            btnClear.TabIndex = 4;
            btnClear.Text = "Очистити базу";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            //
            // tabMain
            //
            tabMain.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabMain.Controls.Add(tabTree);
            tabMain.Controls.Add(tabTest);
            tabMain.Controls.Add(tabLog);
            tabMain.Location = new Point(345, 12);
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.Size = new Size(827, 619);
            tabMain.TabIndex = 3;
            //
            // tabTree
            //
            tabTree.Controls.Add(btnExpandAll);
            tabTree.Controls.Add(btnCollapseAll);
            tabTree.Controls.Add(lblTreeHint);
            tabTree.Controls.Add(treeView);
            tabTree.Location = new Point(4, 29);
            tabTree.Name = "tabTree";
            tabTree.Padding = new Padding(3);
            tabTree.Size = new Size(819, 586);
            tabTree.TabIndex = 0;
            tabTree.Text = "Структура B-дерева";
            tabTree.UseVisualStyleBackColor = true;
            //
            // btnExpandAll
            //
            btnExpandAll.Location = new Point(6, 6);
            btnExpandAll.Name = "btnExpandAll";
            btnExpandAll.Size = new Size(150, 30);
            btnExpandAll.TabIndex = 0;
            btnExpandAll.Text = "Розгорнути все";
            btnExpandAll.UseVisualStyleBackColor = true;
            btnExpandAll.Click += btnExpandAll_Click;
            //
            // btnCollapseAll
            //
            btnCollapseAll.Location = new Point(162, 6);
            btnCollapseAll.Name = "btnCollapseAll";
            btnCollapseAll.Size = new Size(150, 30);
            btnCollapseAll.TabIndex = 1;
            btnCollapseAll.Text = "Згорнути все";
            btnCollapseAll.UseVisualStyleBackColor = true;
            btnCollapseAll.Click += btnCollapseAll_Click;
            //
            // lblTreeHint
            //
            lblTreeHint.AutoSize = true;
            lblTreeHint.ForeColor = Color.DimGray;
            lblTreeHint.Location = new Point(322, 11);
            lblTreeHint.Name = "lblTreeHint";
            lblTreeHint.Size = new Size(430, 20);
            lblTreeHint.TabIndex = 2;
            lblTreeHint.Text = "Вузол = список, де чергуються нащадки і ключі: C1, K1, C2, K2, ...";
            //
            // treeView
            //
            treeView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            treeView.Font = new Font("Consolas", 10F);
            treeView.HideSelection = false;
            treeView.Location = new Point(6, 42);
            treeView.Name = "treeView";
            treeView.Size = new Size(807, 538);
            treeView.TabIndex = 3;
            //
            // tabTest
            //
            tabTest.Controls.Add(gridTest);
            tabTest.Controls.Add(lblAverage);
            tabTest.Controls.Add(btnCopyTable);
            tabTest.Location = new Point(4, 29);
            tabTest.Name = "tabTest";
            tabTest.Padding = new Padding(3);
            tabTest.Size = new Size(819, 586);
            tabTest.TabIndex = 1;
            tabTest.Text = "Тест пошуку (таблиця 3.1)";
            tabTest.UseVisualStyleBackColor = true;
            //
            // gridTest
            //
            gridTest.AllowUserToAddRows = false;
            gridTest.AllowUserToDeleteRows = false;
            gridTest.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            gridTest.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            gridTest.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            gridTest.Columns.AddRange(new DataGridViewColumn[] { colNumber, colKey, colComparisons, colNodes });
            gridTest.Location = new Point(6, 6);
            gridTest.Name = "gridTest";
            gridTest.ReadOnly = true;
            gridTest.RowHeadersVisible = false;
            gridTest.RowHeadersWidth = 51;
            gridTest.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            gridTest.Size = new Size(807, 528);
            gridTest.TabIndex = 0;
            //
            // colNumber
            //
            colNumber.HeaderText = "Номер спроби пошуку";
            colNumber.MinimumWidth = 6;
            colNumber.Name = "colNumber";
            colNumber.ReadOnly = true;
            //
            // colKey
            //
            colKey.HeaderText = "Шуканий ключ";
            colKey.MinimumWidth = 6;
            colKey.Name = "colKey";
            colKey.ReadOnly = true;
            //
            // colComparisons
            //
            colComparisons.HeaderText = "Число порівнянь";
            colComparisons.MinimumWidth = 6;
            colComparisons.Name = "colComparisons";
            colComparisons.ReadOnly = true;
            //
            // colNodes
            //
            colNodes.HeaderText = "Переглянуто вузлів";
            colNodes.MinimumWidth = 6;
            colNodes.Name = "colNodes";
            colNodes.ReadOnly = true;
            //
            // lblAverage
            //
            lblAverage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lblAverage.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAverage.Location = new Point(6, 546);
            lblAverage.Name = "lblAverage";
            lblAverage.Size = new Size(600, 30);
            lblAverage.TabIndex = 1;
            lblAverage.Text = "Натисніть «Тест: 25 пошуків», щоб заповнити таблицю.";
            //
            // btnCopyTable
            //
            btnCopyTable.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCopyTable.Location = new Point(613, 542);
            btnCopyTable.Name = "btnCopyTable";
            btnCopyTable.Size = new Size(200, 34);
            btnCopyTable.TabIndex = 2;
            btnCopyTable.Text = "Копіювати таблицю";
            btnCopyTable.UseVisualStyleBackColor = true;
            btnCopyTable.Click += btnCopyTable_Click;
            //
            // tabLog
            //
            tabLog.Controls.Add(lstLog);
            tabLog.Location = new Point(4, 29);
            tabLog.Name = "tabLog";
            tabLog.Padding = new Padding(3);
            tabLog.Size = new Size(819, 586);
            tabLog.TabIndex = 2;
            tabLog.Text = "Журнал операцій";
            tabLog.UseVisualStyleBackColor = true;
            //
            // lstLog
            //
            lstLog.Dock = DockStyle.Fill;
            lstLog.Font = new Font("Consolas", 9F);
            lstLog.FormattingEnabled = true;
            lstLog.HorizontalScrollbar = true;
            lstLog.Location = new Point(3, 3);
            lstLog.Name = "lstLog";
            lstLog.Size = new Size(813, 580);
            lstLog.TabIndex = 0;
            //
            // statusStrip
            //
            statusStrip.ImageScalingSize = new Size(20, 20);
            statusStrip.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStrip.Location = new Point(0, 635);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1184, 26);
            statusStrip.TabIndex = 4;
            //
            // lblStatus
            //
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(70, 20);
            lblStatus.Text = "Записів: 0";
            //
            // MainForm
            //
            AcceptButton = btnSearch;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1184, 661);
            Controls.Add(grpRecord);
            Controls.Add(grpResult);
            Controls.Add(grpDatabase);
            Controls.Add(tabMain);
            Controls.Add(statusStrip);
            MinimumSize = new Size(1000, 700);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "СУБД на основі B-дерева (t = 25, пошук у вузлі методом Шарра)";
            Load += MainForm_Load;
            grpRecord.ResumeLayout(false);
            grpRecord.PerformLayout();
            grpResult.ResumeLayout(false);
            grpDatabase.ResumeLayout(false);
            grpDatabase.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCount).EndInit();
            tabMain.ResumeLayout(false);
            tabTree.ResumeLayout(false);
            tabTree.PerformLayout();
            tabTest.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)gridTest).EndInit();
            tabLog.ResumeLayout(false);
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox grpRecord;
        private Label lblKey;
        private TextBox txtKey;
        private Label lblData;
        private TextBox txtData;
        private Button btnSearch;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private GroupBox grpResult;
        private Label lblResult;
        private GroupBox grpDatabase;
        private Label lblCount;
        private NumericUpDown numCount;
        private Button btnFillRandom;
        private Button btnTest;
        private Button btnClear;
        private TabControl tabMain;
        private TabPage tabTree;
        private Button btnExpandAll;
        private Button btnCollapseAll;
        private Label lblTreeHint;
        private TreeView treeView;
        private TabPage tabTest;
        private DataGridView gridTest;
        private DataGridViewTextBoxColumn colNumber;
        private DataGridViewTextBoxColumn colKey;
        private DataGridViewTextBoxColumn colComparisons;
        private DataGridViewTextBoxColumn colNodes;
        private Label lblAverage;
        private Button btnCopyTable;
        private TabPage tabLog;
        private ListBox lstLog;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
    }
}
