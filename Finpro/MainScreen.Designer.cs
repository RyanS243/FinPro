namespace Finpro
{
    partial class MainScreen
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
            this.GoToTransferButton = new System.Windows.Forms.Button();
            this.Matchsimbutton = new System.Windows.Forms.Button();
            this.Exitbutton = new System.Windows.Forms.Button();
            this.MainSaveGameButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // GoToTransferButton
            // 
            this.GoToTransferButton.Location = new System.Drawing.Point(18, 452);
            this.GoToTransferButton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.GoToTransferButton.Name = "GoToTransferButton";
            this.GoToTransferButton.Size = new System.Drawing.Size(112, 35);
            this.GoToTransferButton.TabIndex = 0;
            this.GoToTransferButton.Text = "Transfers";
            this.GoToTransferButton.UseVisualStyleBackColor = true;
            this.GoToTransferButton.Click += new System.EventHandler(this.GoToTransferButton_Click);
            // 
            // Matchsimbutton
            // 
            this.Matchsimbutton.Location = new System.Drawing.Point(18, 372);
            this.Matchsimbutton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Matchsimbutton.Name = "Matchsimbutton";
            this.Matchsimbutton.Size = new System.Drawing.Size(182, 35);
            this.Matchsimbutton.TabIndex = 1;
            this.Matchsimbutton.Text = "Go to Fixtures";
            this.Matchsimbutton.UseVisualStyleBackColor = true;
            this.Matchsimbutton.Click += new System.EventHandler(this.Matchsimbutton_Click);
            // 
            // Exitbutton
            // 
            this.Exitbutton.Location = new System.Drawing.Point(1004, 577);
            this.Exitbutton.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Exitbutton.Name = "Exitbutton";
            this.Exitbutton.Size = new System.Drawing.Size(148, 97);
            this.Exitbutton.TabIndex = 2;
            this.Exitbutton.Text = "Exit";
            this.Exitbutton.UseVisualStyleBackColor = true;
            this.Exitbutton.Click += new System.EventHandler(this.Exitbutton_Click);
            // 
            // MainSaveGameButton
            // 
            this.MainSaveGameButton.Location = new System.Drawing.Point(992, 35);
            this.MainSaveGameButton.Name = "MainSaveGameButton";
            this.MainSaveGameButton.Size = new System.Drawing.Size(193, 82);
            this.MainSaveGameButton.TabIndex = 3;
            this.MainSaveGameButton.Text = "Save";
            this.MainSaveGameButton.UseVisualStyleBackColor = true;
            this.MainSaveGameButton.Click += new System.EventHandler(this.MainSaveGameButton_Click);
            // 
            // MainScreen
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 692);
            this.Controls.Add(this.MainSaveGameButton);
            this.Controls.Add(this.Exitbutton);
            this.Controls.Add(this.Matchsimbutton);
            this.Controls.Add(this.GoToTransferButton);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "MainScreen";
            this.Text = "MainScreen";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button GoToTransferButton;
        private System.Windows.Forms.Button Matchsimbutton;
        private System.Windows.Forms.Button Exitbutton;
        private System.Windows.Forms.Button MainSaveGameButton;
    }
}