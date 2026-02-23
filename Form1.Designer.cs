namespace Mortal_Kombat
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.bt_start = new System.Windows.Forms.Button();
            this.axWMPMenu = new AxWMPLib.AxWindowsMediaPlayer();
            ((System.ComponentModel.ISupportInitialize)(this.axWMPMenu)).BeginInit();
            this.SuspendLayout();
            // 
            // bt_start
            // 
            this.bt_start.BackColor = System.Drawing.Color.Red;
            this.bt_start.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.bt_start.Location = new System.Drawing.Point(423, 107);
            this.bt_start.Name = "bt_start";
            this.bt_start.Size = new System.Drawing.Size(155, 48);
            this.bt_start.TabIndex = 0;
            this.bt_start.Text = "Start";
            this.bt_start.UseVisualStyleBackColor = false;
            this.bt_start.Click += new System.EventHandler(this.bt_start_Click);
            // 
            // axWMPMenu
            // 
            this.axWMPMenu.Enabled = true;
            this.axWMPMenu.Location = new System.Drawing.Point(57, 28);
            this.axWMPMenu.Name = "axWMPMenu";
            this.axWMPMenu.OcxState = ((System.Windows.Forms.AxHost.State)(resources.GetObject("axWMPMenu.OcxState")));
            this.axWMPMenu.Size = new System.Drawing.Size(75, 23);
            this.axWMPMenu.TabIndex = 1;
            this.axWMPMenu.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Mortal_Kombat.Properties.Resources.Mortal_background;
            this.ClientSize = new System.Drawing.Size(1000, 1172);
            this.Controls.Add(this.axWMPMenu);
            this.Controls.Add(this.bt_start);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.axWMPMenu)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button bt_start;
        private AxWMPLib.AxWindowsMediaPlayer axWMPMenu;
    }
}

