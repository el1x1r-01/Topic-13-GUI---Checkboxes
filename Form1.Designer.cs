namespace Topic_13_GUI___Checkboxes
{
    partial class FormCheckboxDemo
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
            this.lblInstructions = new System.Windows.Forms.Label();
            this.chkStarWars = new System.Windows.Forms.CheckBox();
            this.chkStarTrek = new System.Windows.Forms.CheckBox();
            this.btnSubmit = new System.Windows.Forms.Button();
            this.lblResults = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblInstructions
            // 
            this.lblInstructions.AutoSize = true;
            this.lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInstructions.Location = new System.Drawing.Point(12, 20);
            this.lblInstructions.Name = "lblInstructions";
            this.lblInstructions.Size = new System.Drawing.Size(270, 32);
            this.lblInstructions.TabIndex = 0;
            this.lblInstructions.Text = "Select all that apply:";
            // 
            // chkStarWars
            // 
            this.chkStarWars.AutoSize = true;
            this.chkStarWars.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkStarWars.Location = new System.Drawing.Point(12, 70);
            this.chkStarWars.Name = "chkStarWars";
            this.chkStarWars.Size = new System.Drawing.Size(166, 29);
            this.chkStarWars.TabIndex = 1;
            this.chkStarWars.Text = "I like Star Wars";
            this.chkStarWars.UseVisualStyleBackColor = true;
            // 
            // chkStarTrek
            // 
            this.chkStarTrek.AutoSize = true;
            this.chkStarTrek.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chkStarTrek.Location = new System.Drawing.Point(195, 70);
            this.chkStarTrek.Name = "chkStarTrek";
            this.chkStarTrek.Size = new System.Drawing.Size(159, 29);
            this.chkStarTrek.TabIndex = 2;
            this.chkStarTrek.Text = "I like Star Trek";
            this.chkStarTrek.UseVisualStyleBackColor = true;
            // 
            // btnSubmit
            // 
            this.btnSubmit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSubmit.Location = new System.Drawing.Point(30, 117);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(291, 46);
            this.btnSubmit.TabIndex = 3;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // lblResults
            // 
            this.lblResults.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResults.Location = new System.Drawing.Point(25, 176);
            this.lblResults.Name = "lblResults";
            this.lblResults.Size = new System.Drawing.Size(310, 103);
            this.lblResults.TabIndex = 4;
            this.lblResults.Text = "Results: ";
            // 
            // FormCheckboxDemo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(371, 304);
            this.Controls.Add(this.lblResults);
            this.Controls.Add(this.btnSubmit);
            this.Controls.Add(this.chkStarTrek);
            this.Controls.Add(this.chkStarWars);
            this.Controls.Add(this.lblInstructions);
            this.Name = "FormCheckboxDemo";
            this.Text = "Checkbox Demo";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.CheckBox chkStarWars;
        private System.Windows.Forms.CheckBox chkStarTrek;
        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label lblResults;
    }
}

