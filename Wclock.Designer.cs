namespace Wclock
{
    partial class Wclock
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
            textBoxClock = new TextBox();
            SuspendLayout();
            // 
            // textBoxClock
            // 
            textBoxClock.BackColor = Color.LightGreen;
            textBoxClock.BorderStyle = BorderStyle.None;
            textBoxClock.Font = new Font("游ゴシック", 48F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 128);
            textBoxClock.ForeColor = SystemColors.ControlLight;
            textBoxClock.Location = new Point(0, 3);
            textBoxClock.Name = "textBoxClock";
            textBoxClock.Size = new Size(350, 129);
            textBoxClock.TabIndex = 0;
            // 
            // Wclock
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Window;
            ClientSize = new Size(354, 116);
            Controls.Add(textBoxClock);
            Name = "Wclock";
            Text = "時計";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBoxClock;
    }
}
