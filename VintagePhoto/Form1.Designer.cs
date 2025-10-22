namespace VintagePhoto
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
            this.label1 = new System.Windows.Forms.Label();
            this.loadedImage = new System.Windows.Forms.PictureBox();
            this.generatedImage = new System.Windows.Forms.PictureBox();
            this.optionCs = new System.Windows.Forms.RadioButton();
            this.optionAsm = new System.Windows.Forms.RadioButton();
            this.methodBox = new System.Windows.Forms.GroupBox();
            this.loadImageButton = new System.Windows.Forms.Button();
            this.saveImageButton = new System.Windows.Forms.Button();
            this.sepiaStrengthSlider = new System.Windows.Forms.TrackBar();
            this.threadSlider = new System.Windows.Forms.TrackBar();
            this.label2 = new System.Windows.Forms.Label();
            this.threadCounter = new System.Windows.Forms.Label();
            this.runButton = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.sepiaBox = new System.Windows.Forms.GroupBox();
            this.sepiaSwitch = new System.Windows.Forms.CheckBox();
            this.saltBox = new System.Windows.Forms.GroupBox();
            this.saltSwitch = new System.Windows.Forms.CheckBox();
            this.saltStrengthSlider = new System.Windows.Forms.TrackBar();
            this.label6 = new System.Windows.Forms.Label();
            this.pepperBox = new System.Windows.Forms.GroupBox();
            this.pepperSwitch = new System.Windows.Forms.CheckBox();
            this.pepperStrengthSlider = new System.Windows.Forms.TrackBar();
            this.label5 = new System.Windows.Forms.Label();
            this.testRunButton = new System.Windows.Forms.Button();
            this.timerLabel = new System.Windows.Forms.Label();
            this.timerValue = new System.Windows.Forms.Label();
            this.testLabel = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.loadedImage)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.generatedImage)).BeginInit();
            this.methodBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sepiaStrengthSlider)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.threadSlider)).BeginInit();
            this.sepiaBox.SuspendLayout();
            this.saltBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.saltStrengthSlider)).BeginInit();
            this.pepperBox.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pepperStrengthSlider)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 27.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.label1.Location = new System.Drawing.Point(366, 9);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(505, 54);
            this.label1.TabIndex = 0;
            this.label1.Text = "Postarzacz zdjęć v. 1.0";
            // 
            // loadedImage
            // 
            this.loadedImage.Location = new System.Drawing.Point(37, 95);
            this.loadedImage.Margin = new System.Windows.Forms.Padding(4);
            this.loadedImage.Name = "loadedImage";
            this.loadedImage.Size = new System.Drawing.Size(403, 341);
            this.loadedImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.loadedImage.TabIndex = 2;
            this.loadedImage.TabStop = false;
            // 
            // generatedImage
            // 
            this.generatedImage.Location = new System.Drawing.Point(448, 95);
            this.generatedImage.Margin = new System.Windows.Forms.Padding(4);
            this.generatedImage.Name = "generatedImage";
            this.generatedImage.Size = new System.Drawing.Size(403, 341);
            this.generatedImage.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.generatedImage.TabIndex = 3;
            this.generatedImage.TabStop = false;
            // 
            // optionCs
            // 
            this.optionCs.AutoSize = true;
            this.optionCs.Checked = true;
            this.optionCs.Location = new System.Drawing.Point(8, 23);
            this.optionCs.Margin = new System.Windows.Forms.Padding(4);
            this.optionCs.Name = "optionCs";
            this.optionCs.Size = new System.Drawing.Size(44, 20);
            this.optionCs.TabIndex = 4;
            this.optionCs.TabStop = true;
            this.optionCs.Text = "C#";
            this.optionCs.UseVisualStyleBackColor = true;
            // 
            // optionAsm
            // 
            this.optionAsm.AutoSize = true;
            this.optionAsm.Location = new System.Drawing.Point(8, 52);
            this.optionAsm.Margin = new System.Windows.Forms.Padding(4);
            this.optionAsm.Name = "optionAsm";
            this.optionAsm.Size = new System.Drawing.Size(57, 20);
            this.optionAsm.TabIndex = 5;
            this.optionAsm.TabStop = true;
            this.optionAsm.Text = "ASM";
            this.optionAsm.UseVisualStyleBackColor = true;
            // 
            // methodBox
            // 
            this.methodBox.Controls.Add(this.optionCs);
            this.methodBox.Controls.Add(this.optionAsm);
            this.methodBox.Location = new System.Drawing.Point(859, 95);
            this.methodBox.Margin = new System.Windows.Forms.Padding(4);
            this.methodBox.Name = "methodBox";
            this.methodBox.Padding = new System.Windows.Forms.Padding(4);
            this.methodBox.Size = new System.Drawing.Size(148, 89);
            this.methodBox.TabIndex = 6;
            this.methodBox.TabStop = false;
            this.methodBox.Text = "Metoda wykonania";
            // 
            // loadImageButton
            // 
            this.loadImageButton.Location = new System.Drawing.Point(37, 443);
            this.loadImageButton.Margin = new System.Windows.Forms.Padding(4);
            this.loadImageButton.Name = "loadImageButton";
            this.loadImageButton.Size = new System.Drawing.Size(100, 28);
            this.loadImageButton.TabIndex = 7;
            this.loadImageButton.Text = "Wczytaj";
            this.loadImageButton.UseVisualStyleBackColor = true;
            this.loadImageButton.Click += new System.EventHandler(this.button1_Click);
            // 
            // saveImageButton
            // 
            this.saveImageButton.Location = new System.Drawing.Point(448, 443);
            this.saveImageButton.Margin = new System.Windows.Forms.Padding(4);
            this.saveImageButton.Name = "saveImageButton";
            this.saveImageButton.Size = new System.Drawing.Size(100, 28);
            this.saveImageButton.TabIndex = 8;
            this.saveImageButton.Text = "Zapisz";
            this.saveImageButton.UseVisualStyleBackColor = true;
            this.saveImageButton.Click += new System.EventHandler(this.button2_Click);
            // 
            // sepiaStrengthSlider
            // 
            this.sepiaStrengthSlider.Location = new System.Drawing.Point(9, 53);
            this.sepiaStrengthSlider.Margin = new System.Windows.Forms.Padding(4);
            this.sepiaStrengthSlider.Minimum = 1;
            this.sepiaStrengthSlider.Name = "sepiaStrengthSlider";
            this.sepiaStrengthSlider.Size = new System.Drawing.Size(235, 56);
            this.sepiaStrengthSlider.TabIndex = 9;
            this.sepiaStrengthSlider.Value = 10;
            // 
            // threadSlider
            // 
            this.threadSlider.LargeChange = 4;
            this.threadSlider.Location = new System.Drawing.Point(131, 491);
            this.threadSlider.Margin = new System.Windows.Forms.Padding(4);
            this.threadSlider.Maximum = 64;
            this.threadSlider.Minimum = 1;
            this.threadSlider.Name = "threadSlider";
            this.threadSlider.Size = new System.Drawing.Size(389, 56);
            this.threadSlider.TabIndex = 11;
            this.threadSlider.TickFrequency = 4;
            this.threadSlider.Value = 1;
            this.threadSlider.Scroll += new System.EventHandler(this.threadSlider_Scroll);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(37, 502);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(93, 16);
            this.label2.TabIndex = 12;
            this.label2.Text = "Liczba wątków";
            // 
            // threadCounter
            // 
            this.threadCounter.AutoSize = true;
            this.threadCounter.Location = new System.Drawing.Point(516, 502);
            this.threadCounter.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.threadCounter.Name = "threadCounter";
            this.threadCounter.Size = new System.Drawing.Size(14, 16);
            this.threadCounter.TabIndex = 13;
            this.threadCounter.Text = "1";
            // 
            // runButton
            // 
            this.runButton.Location = new System.Drawing.Point(541, 496);
            this.runButton.Margin = new System.Windows.Forms.Padding(4);
            this.runButton.Name = "runButton";
            this.runButton.Size = new System.Drawing.Size(100, 28);
            this.runButton.TabIndex = 14;
            this.runButton.Text = "Uruchom";
            this.runButton.UseVisualStyleBackColor = true;
            this.runButton.Click += new System.EventHandler(this.button3_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(250, 53);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(72, 16);
            this.label4.TabIndex = 15;
            this.label4.Text = "Nasycenie";
            // 
            // sepiaBox
            // 
            this.sepiaBox.Controls.Add(this.sepiaSwitch);
            this.sepiaBox.Controls.Add(this.sepiaStrengthSlider);
            this.sepiaBox.Controls.Add(this.label4);
            this.sepiaBox.Location = new System.Drawing.Point(859, 191);
            this.sepiaBox.Margin = new System.Windows.Forms.Padding(4);
            this.sepiaBox.Name = "sepiaBox";
            this.sepiaBox.Padding = new System.Windows.Forms.Padding(4);
            this.sepiaBox.Size = new System.Drawing.Size(347, 123);
            this.sepiaBox.TabIndex = 17;
            this.sepiaBox.TabStop = false;
            this.sepiaBox.Text = "Sepia";
            // 
            // sepiaSwitch
            // 
            this.sepiaSwitch.AutoSize = true;
            this.sepiaSwitch.Checked = true;
            this.sepiaSwitch.CheckState = System.Windows.Forms.CheckState.Checked;
            this.sepiaSwitch.Location = new System.Drawing.Point(9, 25);
            this.sepiaSwitch.Margin = new System.Windows.Forms.Padding(4);
            this.sepiaSwitch.Name = "sepiaSwitch";
            this.sepiaSwitch.Size = new System.Drawing.Size(69, 20);
            this.sepiaSwitch.TabIndex = 16;
            this.sepiaSwitch.Text = "Włącz";
            this.sepiaSwitch.UseVisualStyleBackColor = true;
            // 
            // saltBox
            // 
            this.saltBox.Controls.Add(this.saltSwitch);
            this.saltBox.Controls.Add(this.saltStrengthSlider);
            this.saltBox.Controls.Add(this.label6);
            this.saltBox.Location = new System.Drawing.Point(859, 314);
            this.saltBox.Margin = new System.Windows.Forms.Padding(4);
            this.saltBox.Name = "saltBox";
            this.saltBox.Padding = new System.Windows.Forms.Padding(4);
            this.saltBox.Size = new System.Drawing.Size(347, 122);
            this.saltBox.TabIndex = 18;
            this.saltBox.TabStop = false;
            this.saltBox.Text = "Sól";
            // 
            // saltSwitch
            // 
            this.saltSwitch.AutoSize = true;
            this.saltSwitch.Checked = true;
            this.saltSwitch.CheckState = System.Windows.Forms.CheckState.Checked;
            this.saltSwitch.Location = new System.Drawing.Point(9, 25);
            this.saltSwitch.Margin = new System.Windows.Forms.Padding(4);
            this.saltSwitch.Name = "saltSwitch";
            this.saltSwitch.Size = new System.Drawing.Size(69, 20);
            this.saltSwitch.TabIndex = 16;
            this.saltSwitch.Text = "Włącz";
            this.saltSwitch.UseVisualStyleBackColor = true;
            // 
            // saltStrengthSlider
            // 
            this.saltStrengthSlider.Location = new System.Drawing.Point(8, 53);
            this.saltStrengthSlider.Margin = new System.Windows.Forms.Padding(4);
            this.saltStrengthSlider.Maximum = 20;
            this.saltStrengthSlider.Minimum = 1;
            this.saltStrengthSlider.Name = "saltStrengthSlider";
            this.saltStrengthSlider.Size = new System.Drawing.Size(235, 56);
            this.saltStrengthSlider.TabIndex = 9;
            this.saltStrengthSlider.Value = 5;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(248, 53);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(91, 16);
            this.label6.TabIndex = 15;
            this.label6.Text = "Zagęszczenie";
            // 
            // pepperBox
            // 
            this.pepperBox.Controls.Add(this.pepperSwitch);
            this.pepperBox.Controls.Add(this.pepperStrengthSlider);
            this.pepperBox.Controls.Add(this.label5);
            this.pepperBox.Location = new System.Drawing.Point(859, 443);
            this.pepperBox.Margin = new System.Windows.Forms.Padding(4);
            this.pepperBox.Name = "pepperBox";
            this.pepperBox.Padding = new System.Windows.Forms.Padding(4);
            this.pepperBox.Size = new System.Drawing.Size(347, 118);
            this.pepperBox.TabIndex = 19;
            this.pepperBox.TabStop = false;
            this.pepperBox.Text = "Pieprz";
            // 
            // pepperSwitch
            // 
            this.pepperSwitch.AutoSize = true;
            this.pepperSwitch.Checked = true;
            this.pepperSwitch.CheckState = System.Windows.Forms.CheckState.Checked;
            this.pepperSwitch.Location = new System.Drawing.Point(9, 25);
            this.pepperSwitch.Margin = new System.Windows.Forms.Padding(4);
            this.pepperSwitch.Name = "pepperSwitch";
            this.pepperSwitch.Size = new System.Drawing.Size(69, 20);
            this.pepperSwitch.TabIndex = 16;
            this.pepperSwitch.Text = "Włącz";
            this.pepperSwitch.UseVisualStyleBackColor = true;
            // 
            // pepperStrengthSlider
            // 
            this.pepperStrengthSlider.Location = new System.Drawing.Point(9, 59);
            this.pepperStrengthSlider.Margin = new System.Windows.Forms.Padding(4);
            this.pepperStrengthSlider.Maximum = 20;
            this.pepperStrengthSlider.Minimum = 1;
            this.pepperStrengthSlider.Name = "pepperStrengthSlider";
            this.pepperStrengthSlider.Size = new System.Drawing.Size(235, 56);
            this.pepperStrengthSlider.TabIndex = 9;
            this.pepperStrengthSlider.Value = 5;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(248, 59);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(91, 16);
            this.label5.TabIndex = 15;
            this.label5.Text = "Zagęszczenie";
            // 
            // testRunButton
            // 
            this.testRunButton.Location = new System.Drawing.Point(40, 552);
            this.testRunButton.Name = "testRunButton";
            this.testRunButton.Size = new System.Drawing.Size(90, 26);
            this.testRunButton.TabIndex = 21;
            this.testRunButton.Text = "Testuj";
            this.testRunButton.UseVisualStyleBackColor = true;
            this.testRunButton.Click += new System.EventHandler(this.testRunButton_Click);
            // 
            // timerLabel
            // 
            this.timerLabel.AutoSize = true;
            this.timerLabel.Location = new System.Drawing.Point(648, 502);
            this.timerLabel.Name = "timerLabel";
            this.timerLabel.Size = new System.Drawing.Size(125, 16);
            this.timerLabel.TabIndex = 22;
            this.timerLabel.Text = "Czas przetwarzania:";
            this.timerLabel.Visible = false;
            // 
            // timerValue
            // 
            this.timerValue.AutoSize = true;
            this.timerValue.Location = new System.Drawing.Point(770, 502);
            this.timerValue.Name = "timerValue";
            this.timerValue.Size = new System.Drawing.Size(66, 16);
            this.timerValue.TabIndex = 23;
            this.timerValue.Text = "0000.0000";
            this.timerValue.Visible = false;
            // 
            // testLabel
            // 
            this.testLabel.AutoSize = true;
            this.testLabel.Location = new System.Drawing.Point(136, 557);
            this.testLabel.Name = "testLabel";
            this.testLabel.Size = new System.Drawing.Size(57, 16);
            this.testLabel.TabIndex = 24;
            this.testLabel.Text = "Czekaj...";
            this.testLabel.Visible = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1220, 613);
            this.Controls.Add(this.testLabel);
            this.Controls.Add(this.timerValue);
            this.Controls.Add(this.timerLabel);
            this.Controls.Add(this.testRunButton);
            this.Controls.Add(this.pepperBox);
            this.Controls.Add(this.saltBox);
            this.Controls.Add(this.sepiaBox);
            this.Controls.Add(this.runButton);
            this.Controls.Add(this.threadCounter);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.threadSlider);
            this.Controls.Add(this.saveImageButton);
            this.Controls.Add(this.loadImageButton);
            this.Controls.Add(this.methodBox);
            this.Controls.Add(this.generatedImage);
            this.Controls.Add(this.loadedImage);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Postarzacz Zdjęć";
            ((System.ComponentModel.ISupportInitialize)(this.loadedImage)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.generatedImage)).EndInit();
            this.methodBox.ResumeLayout(false);
            this.methodBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sepiaStrengthSlider)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.threadSlider)).EndInit();
            this.sepiaBox.ResumeLayout(false);
            this.sepiaBox.PerformLayout();
            this.saltBox.ResumeLayout(false);
            this.saltBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.saltStrengthSlider)).EndInit();
            this.pepperBox.ResumeLayout(false);
            this.pepperBox.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pepperStrengthSlider)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox loadedImage;
        private System.Windows.Forms.PictureBox generatedImage;
        private System.Windows.Forms.RadioButton optionCs;
        private System.Windows.Forms.RadioButton optionAsm;
        private System.Windows.Forms.GroupBox methodBox;
        private System.Windows.Forms.Button loadImageButton;
        private System.Windows.Forms.Button saveImageButton;
        private System.Windows.Forms.TrackBar sepiaStrengthSlider;
        private System.Windows.Forms.TrackBar threadSlider;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label threadCounter;
        private System.Windows.Forms.Button runButton;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox sepiaBox;
        private System.Windows.Forms.CheckBox sepiaSwitch;
        private System.Windows.Forms.GroupBox saltBox;
        private System.Windows.Forms.CheckBox saltSwitch;
        private System.Windows.Forms.TrackBar saltStrengthSlider;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox pepperBox;
        private System.Windows.Forms.CheckBox pepperSwitch;
        private System.Windows.Forms.TrackBar pepperStrengthSlider;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button testRunButton;
        private System.Windows.Forms.Label timerLabel;
        private System.Windows.Forms.Label timerValue;
        private System.Windows.Forms.Label testLabel;
    }
}
