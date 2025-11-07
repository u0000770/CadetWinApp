namespace CadetWinApp
{
    partial class CadetForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            CadetdataGridView = new DataGridView();
            cadetIdDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            cadetNumberDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            firstNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            familyNameDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            dateOfBirthDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            classificationDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            rankDataGridViewTextBoxColumn = new DataGridViewTextBoxColumn();
            cadetBindingSource = new BindingSource(components);
            QualificationsdataGridView = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)CadetdataGridView).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cadetBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)QualificationsdataGridView).BeginInit();
            SuspendLayout();
            // 
            // CadetdataGridView
            // 
            CadetdataGridView.AutoGenerateColumns = false;
            CadetdataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            CadetdataGridView.Columns.AddRange(new DataGridViewColumn[] { cadetIdDataGridViewTextBoxColumn, cadetNumberDataGridViewTextBoxColumn, firstNameDataGridViewTextBoxColumn, familyNameDataGridViewTextBoxColumn, dateOfBirthDataGridViewTextBoxColumn, classificationDataGridViewTextBoxColumn, rankDataGridViewTextBoxColumn });
            CadetdataGridView.DataSource = cadetBindingSource;
            CadetdataGridView.Location = new Point(39, 32);
            CadetdataGridView.Name = "CadetdataGridView";
            CadetdataGridView.RowHeadersWidth = 102;
            CadetdataGridView.Size = new Size(1856, 951);
            CadetdataGridView.TabIndex = 0;
            CadetdataGridView.SelectionChanged += CadetdataGridView_SelectionChanged;
            // 
            // cadetIdDataGridViewTextBoxColumn
            // 
            cadetIdDataGridViewTextBoxColumn.DataPropertyName = "CadetId";
            cadetIdDataGridViewTextBoxColumn.HeaderText = "CadetId";
            cadetIdDataGridViewTextBoxColumn.MinimumWidth = 12;
            cadetIdDataGridViewTextBoxColumn.Name = "cadetIdDataGridViewTextBoxColumn";
            cadetIdDataGridViewTextBoxColumn.Width = 250;
            // 
            // cadetNumberDataGridViewTextBoxColumn
            // 
            cadetNumberDataGridViewTextBoxColumn.DataPropertyName = "CadetNumber";
            cadetNumberDataGridViewTextBoxColumn.HeaderText = "CadetNumber";
            cadetNumberDataGridViewTextBoxColumn.MinimumWidth = 12;
            cadetNumberDataGridViewTextBoxColumn.Name = "cadetNumberDataGridViewTextBoxColumn";
            cadetNumberDataGridViewTextBoxColumn.Width = 250;
            // 
            // firstNameDataGridViewTextBoxColumn
            // 
            firstNameDataGridViewTextBoxColumn.DataPropertyName = "FirstName";
            firstNameDataGridViewTextBoxColumn.HeaderText = "FirstName";
            firstNameDataGridViewTextBoxColumn.MinimumWidth = 12;
            firstNameDataGridViewTextBoxColumn.Name = "firstNameDataGridViewTextBoxColumn";
            firstNameDataGridViewTextBoxColumn.Width = 250;
            // 
            // familyNameDataGridViewTextBoxColumn
            // 
            familyNameDataGridViewTextBoxColumn.DataPropertyName = "FamilyName";
            familyNameDataGridViewTextBoxColumn.HeaderText = "FamilyName";
            familyNameDataGridViewTextBoxColumn.MinimumWidth = 12;
            familyNameDataGridViewTextBoxColumn.Name = "familyNameDataGridViewTextBoxColumn";
            familyNameDataGridViewTextBoxColumn.Width = 250;
            // 
            // dateOfBirthDataGridViewTextBoxColumn
            // 
            dateOfBirthDataGridViewTextBoxColumn.DataPropertyName = "DateOfBirth";
            dateOfBirthDataGridViewTextBoxColumn.HeaderText = "DateOfBirth";
            dateOfBirthDataGridViewTextBoxColumn.MinimumWidth = 12;
            dateOfBirthDataGridViewTextBoxColumn.Name = "dateOfBirthDataGridViewTextBoxColumn";
            dateOfBirthDataGridViewTextBoxColumn.Width = 250;
            // 
            // classificationDataGridViewTextBoxColumn
            // 
            classificationDataGridViewTextBoxColumn.DataPropertyName = "Classification";
            classificationDataGridViewTextBoxColumn.HeaderText = "Classification";
            classificationDataGridViewTextBoxColumn.MinimumWidth = 12;
            classificationDataGridViewTextBoxColumn.Name = "classificationDataGridViewTextBoxColumn";
            classificationDataGridViewTextBoxColumn.Width = 250;
            // 
            // rankDataGridViewTextBoxColumn
            // 
            rankDataGridViewTextBoxColumn.DataPropertyName = "Rank";
            rankDataGridViewTextBoxColumn.HeaderText = "Rank";
            rankDataGridViewTextBoxColumn.MinimumWidth = 12;
            rankDataGridViewTextBoxColumn.Name = "rankDataGridViewTextBoxColumn";
            rankDataGridViewTextBoxColumn.Width = 250;
            // 
            // cadetBindingSource
            // 
            cadetBindingSource.DataSource = typeof(CadetsEfModel.Cadet);
            // 
            // QualificationsdataGridView
            // 
            QualificationsdataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            QualificationsdataGridView.Location = new Point(1978, 32);
            QualificationsdataGridView.Name = "QualificationsdataGridView";
            QualificationsdataGridView.RowHeadersWidth = 102;
            QualificationsdataGridView.Size = new Size(879, 239);
            QualificationsdataGridView.TabIndex = 1;
            // 
            // CadetForm
            // 
            AutoScaleDimensions = new SizeF(17F, 41F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(3307, 995);
            Controls.Add(QualificationsdataGridView);
            Controls.Add(CadetdataGridView);
            Name = "CadetForm";
            Text = "CadetForm";
            ((System.ComponentModel.ISupportInitialize)CadetdataGridView).EndInit();
            ((System.ComponentModel.ISupportInitialize)cadetBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)QualificationsdataGridView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView CadetdataGridView;
        private BindingSource cadetBindingSource;
        private DataGridView QualificationsdataGridView;
        private DataGridViewTextBoxColumn cadetIdDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn cadetNumberDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn firstNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn familyNameDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn dateOfBirthDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn classificationDataGridViewTextBoxColumn;
        private DataGridViewTextBoxColumn rankDataGridViewTextBoxColumn;
    }
}