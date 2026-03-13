namespace CRUD_With_2_Data_Base
{
    partial class Form1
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
            dgvData = new DataGridView();
            cmbTablas = new ComboBox();
            cmbMotorDB = new ComboBox();
            btnLoad = new Button();
            btnSave = new Button();
            btnSoftDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(12, 12);
            dgvData.Name = "dgvData";
            dgvData.RowHeadersWidth = 51;
            dgvData.Size = new Size(1385, 363);
            dgvData.TabIndex = 0;
            // 
            // cmbTablas
            // 
            cmbTablas.FormattingEnabled = true;
            cmbTablas.Items.AddRange(new object[] { "authors", "publishers", "titles", "titleauthor", "stores", "sales", "jobs", "pub_info", "employee" });
            cmbTablas.Location = new Point(549, 451);
            cmbTablas.Name = "cmbTablas";
            cmbTablas.Size = new Size(151, 28);
            cmbTablas.TabIndex = 1;
            // 
            // cmbMotorDB
            // 
            cmbMotorDB.FormattingEnabled = true;
            cmbMotorDB.Items.AddRange(new object[] { "SQL Server", "MariaDB" });
            cmbMotorDB.Location = new Point(362, 451);
            cmbMotorDB.Name = "cmbMotorDB";
            cmbMotorDB.Size = new Size(151, 28);
            cmbMotorDB.TabIndex = 5;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(812, 450);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(94, 29);
            btnLoad.TabIndex = 6;
            btnLoad.Text = "Cargar";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(938, 451);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 7;
            btnSave.Text = "Guardar";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnSoftDelete
            // 
            btnSoftDelete.Location = new Point(1062, 450);
            btnSoftDelete.Name = "btnSoftDelete";
            btnSoftDelete.Size = new Size(94, 29);
            btnSoftDelete.TabIndex = 8;
            btnSoftDelete.Text = "Borrar";
            btnSoftDelete.UseVisualStyleBackColor = true;
            btnSoftDelete.Click += btnSoftDelete_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1409, 520);
            Controls.Add(btnSoftDelete);
            Controls.Add(btnSave);
            Controls.Add(btnLoad);
            Controls.Add(cmbMotorDB);
            Controls.Add(cmbTablas);
            Controls.Add(dgvData);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button btnLoad;
        private Button btnSave;
        private DataGridView dgvData;
        private ComboBox cmbTablas;
        private ComboBox cmbMotorDB;
        private Button btnSoftDelete;
    }
}
