namespace UtilizadorDispensador
{
    partial class AppEndUser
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
            this.buttonDispensarComida = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDownDispensarComida = new System.Windows.Forms.NumericUpDown();
            this.richTextBoxStatusENotifications = new System.Windows.Forms.RichTextBox();
            this.labelStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDispensarComida)).BeginInit();
            this.SuspendLayout();
            // 
            // buttonDispensarComida
            // 
            this.buttonDispensarComida.Location = new System.Drawing.Point(530, 72);
            this.buttonDispensarComida.Name = "buttonDispensarComida";
            this.buttonDispensarComida.Size = new System.Drawing.Size(144, 55);
            this.buttonDispensarComida.TabIndex = 0;
            this.buttonDispensarComida.Text = "Dispensar comida";
            this.buttonDispensarComida.UseVisualStyleBackColor = true;
            this.buttonDispensarComida.Click += new System.EventHandler(this.buttonDispensarComida_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(40, 89);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(238, 16);
            this.label1.TabIndex = 2;
            this.label1.Text = "Quantidade de comida para dispensar";
            // 
            // numericUpDownDispensarComida
            // 
            this.numericUpDownDispensarComida.Location = new System.Drawing.Point(316, 89);
            this.numericUpDownDispensarComida.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownDispensarComida.Name = "numericUpDownDispensarComida";
            this.numericUpDownDispensarComida.Size = new System.Drawing.Size(120, 22);
            this.numericUpDownDispensarComida.TabIndex = 3;
            this.numericUpDownDispensarComida.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // richTextBoxStatusENotifications
            // 
            this.richTextBoxStatusENotifications.Location = new System.Drawing.Point(26, 267);
            this.richTextBoxStatusENotifications.Name = "richTextBoxStatusENotifications";
            this.richTextBoxStatusENotifications.Size = new System.Drawing.Size(648, 140);
            this.richTextBoxStatusENotifications.TabIndex = 4;
            this.richTextBoxStatusENotifications.Text = "";
            // 
            // labelStatus
            // 
            this.labelStatus.AutoSize = true;
            this.labelStatus.Location = new System.Drawing.Point(23, 234);
            this.labelStatus.Name = "labelStatus";
            this.labelStatus.Size = new System.Drawing.Size(228, 16);
            this.labelStatus.TabIndex = 5;
            this.labelStatus.Text = "Status e notificações do dispensador";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.labelStatus);
            this.Controls.Add(this.richTextBoxStatusENotifications);
            this.Controls.Add(this.numericUpDownDispensarComida);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonDispensarComida);
            this.Name = "Form1";
            this.Text = "Dispensador Utilizador";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDispensarComida)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button buttonDispensarComida;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDownDispensarComida;
        private System.Windows.Forms.RichTextBox richTextBoxStatusENotifications;
        private System.Windows.Forms.Label labelStatus;
    }
}

