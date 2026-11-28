namespace FitnessClub.Forms
{
    partial class FormDirectoryReport
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.checkBoxClients = new System.Windows.Forms.CheckBox();
            this.checkBoxTrainers = new System.Windows.Forms.CheckBox();
            this.checkBoxTypes = new System.Windows.Forms.CheckBox();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // checkBoxClients
            this.checkBoxClients.AutoSize = true;
            this.checkBoxClients.Location = new System.Drawing.Point(30, 30);
            this.checkBoxClients.Name = "checkBoxClients";
            this.checkBoxClients.Size = new System.Drawing.Size(150, 19);
            this.checkBoxClients.TabIndex = 0;
            this.checkBoxClients.Text = "Клиенты";
            this.checkBoxClients.UseVisualStyleBackColor = true;

            // checkBoxTrainers
            this.checkBoxTrainers.AutoSize = true;
            this.checkBoxTrainers.Location = new System.Drawing.Point(30, 60);
            this.checkBoxTrainers.Name = "checkBoxTrainers";
            this.checkBoxTrainers.Size = new System.Drawing.Size(150, 19);
            this.checkBoxTrainers.TabIndex = 1;
            this.checkBoxTrainers.Text = "Тренеры";
            this.checkBoxTrainers.UseVisualStyleBackColor = true;

            // checkBoxTypes
            this.checkBoxTypes.AutoSize = true;
            this.checkBoxTypes.Location = new System.Drawing.Point(30, 90);
            this.checkBoxTypes.Name = "checkBoxTypes";
            this.checkBoxTypes.Size = new System.Drawing.Size(150, 19);
            this.checkBoxTypes.TabIndex = 2;
            this.checkBoxTypes.Text = "Типы абонементов";
            this.checkBoxTypes.UseVisualStyleBackColor = true;

            // buttonSave
            this.buttonSave.Location = new System.Drawing.Point(30, 140);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(100, 35);
            this.buttonSave.TabIndex = 3;
            this.buttonSave.Text = "Сформировать";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.ButtonSave_Click);

            // buttonCancel
            this.buttonCancel.Location = new System.Drawing.Point(150, 140);
            this.buttonCancel.Name = "buttonCancel";
            this.buttonCancel.Size = new System.Drawing.Size(100, 35);
            this.buttonCancel.TabIndex = 4;
            this.buttonCancel.Text = "Отмена";
            this.buttonCancel.UseVisualStyleBackColor = true;
            this.buttonCancel.Click += new System.EventHandler(this.ButtonCancel_Click);

            // FormDirectoryReport
            this.ClientSize = new System.Drawing.Size(300, 210);
            this.Controls.Add(this.buttonCancel);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.checkBoxTypes);
            this.Controls.Add(this.checkBoxTrainers);
            this.Controls.Add(this.checkBoxClients);
            this.Name = "FormDirectoryReport";
            this.Text = "Выгрузка справочников";
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.CheckBox checkBoxClients;
        private System.Windows.Forms.CheckBox checkBoxTrainers;
        private System.Windows.Forms.CheckBox checkBoxTypes;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Button buttonCancel;
    }
}