namespace NewYear
{
    partial class FormCongratulate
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormCongratulate));
            label1 = new Label();
            pictureBox1 = new PictureBox();
            labelText = new Label();
            button1 = new Button();
            labelName = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = SystemColors.ButtonHighlight;
            label1.Location = new Point(400, 53);
            label1.MaximumSize = new Size(170, 0);
            label1.Name = "label1";
            label1.Size = new Size(164, 28);
            label1.TabIndex = 0;
            label1.Text = "С новым годом";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(-56, -111);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(425, 519);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // labelText
            // 
            labelText.AutoSize = true;
            labelText.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelText.ForeColor = SystemColors.ButtonHighlight;
            labelText.Location = new Point(375, 151);
            labelText.MaximumSize = new Size(210, 0);
            labelText.Name = "labelText";
            labelText.Size = new Size(52, 25);
            labelText.TabIndex = 2;
            labelText.Text = "текст";
            labelText.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.Location = new Point(439, 362);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 3;
            button1.Text = "Закрыть";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // labelName
            // 
            labelName.AutoSize = true;
            labelName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 204);
            labelName.ForeColor = SystemColors.ButtonHighlight;
            labelName.Location = new Point(439, 81);
            labelName.Name = "labelName";
            labelName.Size = new Size(55, 28);
            labelName.TabIndex = 4;
            labelName.Text = "Имя";
            // 
            // FormCongratulate
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.LightSalmon;
            ClientSize = new Size(625, 403);
            Controls.Add(labelName);
            Controls.Add(button1);
            Controls.Add(labelText);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "FormCongratulate";
            Text = "FormCongratulate";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private PictureBox pictureBox1;
        private Label labelText;
        private Button button1;
        private Label labelName;
    }
}