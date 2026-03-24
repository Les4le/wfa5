namespace WinFormsApp3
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
            btnStart = new Button();
            txtPath = new TextBox();
            txtExtension = new TextBox();
            lblParallel = new Label();
            lblSequential = new Label();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Font = new Font("Ubuntu", 44.9999924F, FontStyle.Regular, GraphicsUnit.Point, 204);
            btnStart.Location = new Point(12, 12);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(346, 90);
            btnStart.TabIndex = 0;
            btnStart.Text = "Пошук.";
            btnStart.UseVisualStyleBackColor = true;
            // 
            // txtPath
            // 
            txtPath.Location = new Point(12, 108);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(346, 23);
            txtPath.TabIndex = 1;
            // 
            // txtExtension
            // 
            txtExtension.Location = new Point(12, 137);
            txtExtension.Name = "txtExtension";
            txtExtension.Size = new Size(346, 23);
            txtExtension.TabIndex = 2;
            // 
            // lblParallel
            // 
            lblParallel.AutoSize = true;
            lblParallel.Font = new Font("Segoe UI", 21F);
            lblParallel.Location = new Point(12, 201);
            lblParallel.Name = "lblParallel";
            lblParallel.Size = new Size(146, 38);
            lblParallel.TabIndex = 3;
            lblParallel.Text = "Чекаємо...";
            // 
            // lblSequential
            // 
            lblSequential.AutoSize = true;
            lblSequential.Font = new Font("Segoe UI", 21F);
            lblSequential.Location = new Point(12, 163);
            lblSequential.Name = "lblSequential";
            lblSequential.Size = new Size(146, 38);
            lblSequential.TabIndex = 4;
            lblSequential.Text = "Чекаємо...";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(370, 450);
            Controls.Add(lblSequential);
            Controls.Add(lblParallel);
            Controls.Add(txtExtension);
            Controls.Add(txtPath);
            Controls.Add(btnStart);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStart;
        private TextBox txtPath;
        private TextBox txtExtension;
        private Label lblParallel;
        private Label lblSequential;
    }
}
