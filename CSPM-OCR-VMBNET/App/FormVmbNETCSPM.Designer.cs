namespace CSPM_OCR_VMBNET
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
            label1 = new Label();
            comboBoxMode = new ComboBox();
            textBoxCameraId = new TextBox();
            label2 = new Label();
            textBoxXmlPath = new TextBox();
            label3 = new Label();
            buttonXmlPath = new Button();
            logger = new HandeyeCalibration.App.Controls.Logger();
            label4 = new Label();
            buttonImagePath = new Button();
            label5 = new Label();
            textBoxImagePath = new TextBox();
            pictureBoxImage = new PictureBox();
            buttonRun = new Button();
            label6 = new Label();
            label7 = new Label();
            textBoxOcrResult = new TextBox();
            label8 = new Label();
            textBoxPaddleResult = new TextBox();
            buttonConnect = new Button();
            buttonDisconnect = new Button();
            buttonSaveParams = new Button();
            buttonLoadParams = new Button();
            label9 = new Label();
            textBoxOdf = new TextBox();
            textBoxJsonFile = new TextBox();
            label10 = new Label();
            buttonBrowseJsonPath = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBoxImage).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(8, 8);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(41, 15);
            label1.TabIndex = 0;
            label1.Text = "MODE";
            // 
            // comboBoxMode
            // 
            comboBoxMode.FormattingEnabled = true;
            comboBoxMode.Items.AddRange(new object[] { "Offline", "Online" });
            comboBoxMode.Location = new Point(8, 25);
            comboBoxMode.Margin = new Padding(2);
            comboBoxMode.Name = "comboBoxMode";
            comboBoxMode.Size = new Size(129, 23);
            comboBoxMode.TabIndex = 1;
            comboBoxMode.SelectedIndexChanged += comboBoxMode_SelectedIndexChanged;
            // 
            // textBoxCameraId
            // 
            textBoxCameraId.Location = new Point(8, 72);
            textBoxCameraId.Margin = new Padding(2);
            textBoxCameraId.Name = "textBoxCameraId";
            textBoxCameraId.Size = new Size(129, 23);
            textBoxCameraId.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(8, 55);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(69, 15);
            label2.TabIndex = 3;
            label2.Text = "CAMERA ID";
            // 
            // textBoxXmlPath
            // 
            textBoxXmlPath.Location = new Point(145, 72);
            textBoxXmlPath.Margin = new Padding(2);
            textBoxXmlPath.Multiline = true;
            textBoxXmlPath.Name = "textBoxXmlPath";
            textBoxXmlPath.ReadOnly = true;
            textBoxXmlPath.ScrollBars = ScrollBars.Horizontal;
            textBoxXmlPath.Size = new Size(471, 23);
            textBoxXmlPath.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(145, 55);
            label3.Margin = new Padding(2, 0, 2, 0);
            label3.Name = "label3";
            label3.Size = new Size(138, 15);
            label3.TabIndex = 5;
            label3.Text = "XML PARAMETERS PATH";
            // 
            // buttonXmlPath
            // 
            buttonXmlPath.Location = new Point(620, 72);
            buttonXmlPath.Margin = new Padding(2);
            buttonXmlPath.Name = "buttonXmlPath";
            buttonXmlPath.Size = new Size(78, 23);
            buttonXmlPath.TabIndex = 6;
            buttonXmlPath.Text = "BROWSE";
            buttonXmlPath.UseVisualStyleBackColor = true;
            buttonXmlPath.Click += buttonXmlPath_Click;
            // 
            // logger
            // 
            logger.Location = new Point(766, 391);
            logger.Margin = new Padding(4, 5, 4, 5);
            logger.Name = "logger";
            logger.Size = new Size(409, 159);
            logger.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(766, 373);
            label4.Margin = new Padding(2, 0, 2, 0);
            label4.Name = "label4";
            label4.Size = new Size(51, 15);
            label4.TabIndex = 8;
            label4.Text = "LOGGER";
            // 
            // buttonImagePath
            // 
            buttonImagePath.Location = new Point(620, 25);
            buttonImagePath.Margin = new Padding(2);
            buttonImagePath.Name = "buttonImagePath";
            buttonImagePath.Size = new Size(78, 24);
            buttonImagePath.TabIndex = 11;
            buttonImagePath.Text = "BROWSE";
            buttonImagePath.UseVisualStyleBackColor = true;
            buttonImagePath.Click += buttonImagePath_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(145, 9);
            label5.Margin = new Padding(2, 0, 2, 0);
            label5.Name = "label5";
            label5.Size = new Size(99, 15);
            label5.TabIndex = 10;
            label5.Text = "IMAGE FILE PATH";
            // 
            // textBoxImagePath
            // 
            textBoxImagePath.Location = new Point(145, 26);
            textBoxImagePath.Margin = new Padding(2);
            textBoxImagePath.Multiline = true;
            textBoxImagePath.Name = "textBoxImagePath";
            textBoxImagePath.ReadOnly = true;
            textBoxImagePath.ScrollBars = ScrollBars.Horizontal;
            textBoxImagePath.Size = new Size(471, 23);
            textBoxImagePath.TabIndex = 9;
            // 
            // pictureBoxImage
            // 
            pictureBoxImage.BackColor = SystemColors.AppWorkspace;
            pictureBoxImage.BorderStyle = BorderStyle.FixedSingle;
            pictureBoxImage.Location = new Point(766, 25);
            pictureBoxImage.Margin = new Padding(2);
            pictureBoxImage.Name = "pictureBoxImage";
            pictureBoxImage.Size = new Size(409, 299);
            pictureBoxImage.TabIndex = 12;
            pictureBoxImage.TabStop = false;
            // 
            // buttonRun
            // 
            buttonRun.Location = new Point(8, 397);
            buttonRun.Margin = new Padding(2);
            buttonRun.Name = "buttonRun";
            buttonRun.Size = new Size(194, 23);
            buttonRun.TabIndex = 13;
            buttonRun.Text = "RUN OCR";
            buttonRun.UseVisualStyleBackColor = true;
            buttonRun.Click += buttonRun_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(766, 8);
            label6.Name = "label6";
            label6.Size = new Size(43, 15);
            label6.TabIndex = 14;
            label6.Text = "IMAGE";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(8, 195);
            label7.Name = "label7";
            label7.Size = new Size(137, 15);
            label7.TabIndex = 15;
            label7.Text = "TESSERACT OCR RESULT";
            // 
            // textBoxOcrResult
            // 
            textBoxOcrResult.Location = new Point(8, 213);
            textBoxOcrResult.Name = "textBoxOcrResult";
            textBoxOcrResult.ReadOnly = true;
            textBoxOcrResult.Size = new Size(490, 23);
            textBoxOcrResult.TabIndex = 16;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(8, 239);
            label8.Name = "label8";
            label8.Size = new Size(118, 15);
            label8.TabIndex = 17;
            label8.Text = "PADDLE OCR RESULT";
            // 
            // textBoxPaddleResult
            // 
            textBoxPaddleResult.Location = new Point(8, 257);
            textBoxPaddleResult.Multiline = true;
            textBoxPaddleResult.Name = "textBoxPaddleResult";
            textBoxPaddleResult.ReadOnly = true;
            textBoxPaddleResult.Size = new Size(490, 77);
            textBoxPaddleResult.TabIndex = 18;
            // 
            // buttonConnect
            // 
            buttonConnect.Location = new Point(8, 340);
            buttonConnect.Name = "buttonConnect";
            buttonConnect.Size = new Size(91, 23);
            buttonConnect.TabIndex = 19;
            buttonConnect.Text = "CONNECT";
            buttonConnect.UseVisualStyleBackColor = true;
            buttonConnect.Click += buttonConnect_Click;
            // 
            // buttonDisconnect
            // 
            buttonDisconnect.Location = new Point(8, 369);
            buttonDisconnect.Name = "buttonDisconnect";
            buttonDisconnect.Size = new Size(91, 23);
            buttonDisconnect.TabIndex = 20;
            buttonDisconnect.Text = "DISCONNECT";
            buttonDisconnect.UseVisualStyleBackColor = true;
            buttonDisconnect.Click += buttonDisconnect_Click;
            // 
            // buttonSaveParams
            // 
            buttonSaveParams.Location = new Point(105, 340);
            buttonSaveParams.Name = "buttonSaveParams";
            buttonSaveParams.Size = new Size(97, 23);
            buttonSaveParams.TabIndex = 21;
            buttonSaveParams.Text = "SAVE PARAMS";
            buttonSaveParams.UseVisualStyleBackColor = true;
            buttonSaveParams.Click += buttonSaveParams_Click;
            // 
            // buttonLoadParams
            // 
            buttonLoadParams.Location = new Point(105, 369);
            buttonLoadParams.Name = "buttonLoadParams";
            buttonLoadParams.Size = new Size(97, 23);
            buttonLoadParams.TabIndex = 22;
            buttonLoadParams.Text = "LOAD PARAMS";
            buttonLoadParams.UseVisualStyleBackColor = true;
            buttonLoadParams.Click += buttonLoadParams_Click;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(8, 151);
            label9.Name = "label9";
            label9.Size = new Size(66, 15);
            label9.TabIndex = 23;
            label9.Text = "INPUT OdF";
            // 
            // textBoxOdf
            // 
            textBoxOdf.Location = new Point(8, 169);
            textBoxOdf.Name = "textBoxOdf";
            textBoxOdf.Size = new Size(490, 23);
            textBoxOdf.TabIndex = 24;
            // 
            // textBoxJsonFile
            // 
            textBoxJsonFile.Location = new Point(145, 120);
            textBoxJsonFile.Margin = new Padding(2);
            textBoxJsonFile.Multiline = true;
            textBoxJsonFile.Name = "textBoxJsonFile";
            textBoxJsonFile.ReadOnly = true;
            textBoxJsonFile.ScrollBars = ScrollBars.Horizontal;
            textBoxJsonFile.Size = new Size(471, 23);
            textBoxJsonFile.TabIndex = 26;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(145, 103);
            label10.Name = "label10";
            label10.Size = new Size(91, 15);
            label10.TabIndex = 27;
            label10.Text = "JSON FILE PATH";
            // 
            // buttonBrowseJsonPath
            // 
            buttonBrowseJsonPath.Location = new Point(620, 120);
            buttonBrowseJsonPath.Margin = new Padding(2);
            buttonBrowseJsonPath.Name = "buttonBrowseJsonPath";
            buttonBrowseJsonPath.Size = new Size(78, 23);
            buttonBrowseJsonPath.TabIndex = 28;
            buttonBrowseJsonPath.Text = "BROWSE";
            buttonBrowseJsonPath.UseVisualStyleBackColor = true;
            buttonBrowseJsonPath.Click += buttonBrowseJsonPath_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1195, 630);
            Controls.Add(buttonBrowseJsonPath);
            Controls.Add(label10);
            Controls.Add(textBoxJsonFile);
            Controls.Add(textBoxOdf);
            Controls.Add(label9);
            Controls.Add(buttonLoadParams);
            Controls.Add(buttonSaveParams);
            Controls.Add(buttonDisconnect);
            Controls.Add(buttonConnect);
            Controls.Add(textBoxPaddleResult);
            Controls.Add(label8);
            Controls.Add(textBoxOcrResult);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(buttonRun);
            Controls.Add(pictureBoxImage);
            Controls.Add(buttonImagePath);
            Controls.Add(label5);
            Controls.Add(textBoxImagePath);
            Controls.Add(label4);
            Controls.Add(logger);
            Controls.Add(buttonXmlPath);
            Controls.Add(label3);
            Controls.Add(textBoxXmlPath);
            Controls.Add(label2);
            Controls.Add(textBoxCameraId);
            Controls.Add(comboBoxMode);
            Controls.Add(label1);
            Margin = new Padding(2);
            Name = "Form1";
            Text = "CSPM-OCR APP";
            Shown += Form1_Shown;
            ((System.ComponentModel.ISupportInitialize)pictureBoxImage).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox comboBoxMode;
        private TextBox textBoxCameraId;
        private Label label2;
        private TextBox textBoxXmlPath;
        private Label label3;
        private Button buttonXmlPath;
        private HandeyeCalibration.App.Controls.Logger logger;
        private Label label4;
        private Button buttonImagePath;
        private Label label5;
        private TextBox textBoxImagePath;
        private PictureBox pictureBoxImage;
        private Button buttonRun;
        private Label label6;
        private Label label7;
        private TextBox textBoxOcrResult;
        private Label label8;
        private TextBox textBoxPaddleResult;
        private Button buttonConnect;
        private Button buttonDisconnect;
        private Button buttonSaveParams;
        private Button buttonLoadParams;
        private Label label9;
        private TextBox textBoxOdf;
        private Button buttonSaveOcr;
        private TextBox textBoxJsonFile;
        private Label label10;
        private Button buttonBrowseJsonPath;
    }
}
