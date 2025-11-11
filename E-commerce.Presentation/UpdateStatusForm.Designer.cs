namespace E_commerce.Presentation
{
    partial class UpdateStatusForm
    {
        
        private System.ComponentModel.IContainer components = null;

        /// <summary>

        /// Clean up any resources being used.

        /// </summary>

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

            this.label1 = new System.Windows.Forms.Label();

            this.comboStatus = new System.Windows.Forms.ComboBox();

            this.btnSave = new System.Windows.Forms.Button();

            this.btnCancel = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // 

            // label1

            // 

            this.label1.AutoSize = true;

            this.label1.Location = new System.Drawing.Point(30, 30);

            this.label1.Name = "label1";

            this.label1.Size = new System.Drawing.Size(130, 20);

            this.label1.TabIndex = 0;

            this.label1.Text = "Select New Status:";
            this.label1.BackColor = Color.Transparent;
            this.label1.ForeColor = Color.White;


            // 

            // comboStatus

            // 

            this.comboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;

            this.comboStatus.FormattingEnabled = true;

            this.comboStatus.Location = new System.Drawing.Point(180, 27);

            this.comboStatus.Name = "comboStatus";

            this.comboStatus.Size = new System.Drawing.Size(200, 28);

            this.comboStatus.TabIndex = 1;

            // 

            // btnSave

            // 

            this.btnSave.Location = new System.Drawing.Point(180, 80);

            this.btnSave.Name = "btnSave";

            this.btnSave.Size = new System.Drawing.Size(90, 35);

            this.btnSave.TabIndex = 2;

            this.btnSave.Text = "Save";

            this.btnSave.UseVisualStyleBackColor = true;

            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // 

            // btnCancel

            // 

            this.btnCancel.Location = new System.Drawing.Point(290, 80);

            this.btnCancel.Name = "btnCancel";

            this.btnCancel.Size = new System.Drawing.Size(90, 35);

            this.btnCancel.TabIndex = 3;

            this.btnCancel.Text = "Cancel";

            this.btnCancel.UseVisualStyleBackColor = true;

            this.btnCancel.Click += (s, e) => this.Close();

            // 

            // UpdateStatusForm

            // 

            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);

            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;

            this.ClientSize = new System.Drawing.Size(420, 150);

            this.Controls.Add(this.btnCancel);

            this.Controls.Add(this.btnSave);

            this.Controls.Add(this.comboStatus);

            this.Controls.Add(this.label1);

            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;

            this.MaximizeBox = false;

            this.MinimizeBox = false;

            this.Name = "UpdateStatusForm";

            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;

            this.Text = "Update New Status";

            this.ResumeLayout(false);

            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;

        private System.Windows.Forms.ComboBox comboStatus;

        private System.Windows.Forms.Button btnSave;

        private System.Windows.Forms.Button btnCancel;

    }
}