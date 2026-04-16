namespace teste
{
    partial class ResponsavelForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.dataViewAssets = new System.Windows.Forms.DataGridView();
            this.btnSendEmergency = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dataViewAssets)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(39, 31);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(118, 18);
            this.label1.TabIndex = 0;
            this.label1.Text = "Avaliable Assets:";
            // 
            // dataViewAssets
            // 
            this.dataViewAssets.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataViewAssets.Location = new System.Drawing.Point(42, 61);
            this.dataViewAssets.Name = "dataViewAssets";
            this.dataViewAssets.Size = new System.Drawing.Size(711, 306);
            this.dataViewAssets.TabIndex = 1;
            // 
            // btnSendEmergency
            // 
            this.btnSendEmergency.Location = new System.Drawing.Point(42, 389);
            this.btnSendEmergency.Name = "btnSendEmergency";
            this.btnSendEmergency.Size = new System.Drawing.Size(220, 31);
            this.btnSendEmergency.TabIndex = 2;
            this.btnSendEmergency.Text = "Send Emergency Maintenance Request";
            this.btnSendEmergency.UseVisualStyleBackColor = true;
            this.btnSendEmergency.Click += new System.EventHandler(this.btnSendEmergency_Click);
            // 
            // ResponsavelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnSendEmergency);
            this.Controls.Add(this.dataViewAssets);
            this.Controls.Add(this.label1);
            this.Name = "ResponsavelForm";
            this.Text = "Emergency Maintenance Management";
            this.Load += new System.EventHandler(this.ResponsavelForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataViewAssets)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dataViewAssets;
        private System.Windows.Forms.Button btnSendEmergency;
    }
}