namespace ImageClassifier;

partial class MainForm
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
        picImage = new PictureBox();
        lblFile = new Label();
        btnSelectImage = new Button();
        grpResult = new GroupBox();
        lblConfidence = new Label();
        lblPrediction = new Label();
        lblScores = new Label();
        lvScores = new ListView();
        colCategory = new ColumnHeader();
        colProbability = new ColumnHeader();
        lblHistory = new Label();
        lvHistory = new ListView();
        colFile = new ColumnHeader();
        colHistoryCategory = new ColumnHeader();
        colHistoryConfidence = new ColumnHeader();
        btnPredictFolder = new Button();
        btnSaveResults = new Button();
        lblStatus = new Label();
        ((System.ComponentModel.ISupportInitialize)picImage).BeginInit();
        grpResult.SuspendLayout();
        SuspendLayout();
        //
        // picImage
        //
        picImage.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        picImage.BackColor = Color.FromArgb(40, 40, 40);
        picImage.BorderStyle = BorderStyle.FixedSingle;
        picImage.Location = new Point(12, 12);
        picImage.Name = "picImage";
        picImage.Size = new Size(520, 440);
        picImage.SizeMode = PictureBoxSizeMode.Zoom;
        picImage.TabIndex = 0;
        picImage.TabStop = false;
        //
        // lblFile
        //
        lblFile.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblFile.AutoEllipsis = true;
        lblFile.ForeColor = Color.DimGray;
        lblFile.Location = new Point(12, 458);
        lblFile.Name = "lblFile";
        lblFile.Size = new Size(520, 20);
        lblFile.TabIndex = 1;
        lblFile.Text = "Henüz görüntü seçilmedi.";
        //
        // btnSelectImage
        //
        btnSelectImage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSelectImage.Location = new Point(12, 484);
        btnSelectImage.Name = "btnSelectImage";
        btnSelectImage.Size = new Size(140, 32);
        btnSelectImage.TabIndex = 2;
        btnSelectImage.Text = "Görüntü Seç...";
        btnSelectImage.UseVisualStyleBackColor = true;
        btnSelectImage.Click += btnSelectImage_Click;
        //
        // btnPredictFolder
        //
        btnPredictFolder.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnPredictFolder.Location = new Point(158, 484);
        btnPredictFolder.Name = "btnPredictFolder";
        btnPredictFolder.Size = new Size(160, 32);
        btnPredictFolder.TabIndex = 3;
        btnPredictFolder.Text = "Klasörü Tahmin Et...";
        btnPredictFolder.UseVisualStyleBackColor = true;
        btnPredictFolder.Click += btnPredictFolder_Click;
        //
        // btnSaveResults
        //
        btnSaveResults.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
        btnSaveResults.Location = new Point(324, 484);
        btnSaveResults.Name = "btnSaveResults";
        btnSaveResults.Size = new Size(150, 32);
        btnSaveResults.TabIndex = 4;
        btnSaveResults.Text = "Sonuçları Kaydet...";
        btnSaveResults.UseVisualStyleBackColor = true;
        btnSaveResults.Click += btnSaveResults_Click;
        //
        // grpResult
        //
        grpResult.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        grpResult.Controls.Add(lvHistory);
        grpResult.Controls.Add(lblHistory);
        grpResult.Controls.Add(lvScores);
        grpResult.Controls.Add(lblScores);
        grpResult.Controls.Add(lblConfidence);
        grpResult.Controls.Add(lblPrediction);
        grpResult.Location = new Point(548, 12);
        grpResult.Name = "grpResult";
        grpResult.Size = new Size(340, 504);
        grpResult.TabIndex = 5;
        grpResult.TabStop = false;
        grpResult.Text = "Tahmin Sonucu";
        //
        // lblPrediction
        //
        lblPrediction.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblPrediction.Location = new Point(12, 28);
        lblPrediction.Name = "lblPrediction";
        lblPrediction.Size = new Size(316, 36);
        lblPrediction.TabIndex = 0;
        lblPrediction.Text = "Tahmin: -";
        //
        // lblConfidence
        //
        lblConfidence.Font = new Font("Segoe UI", 11F);
        lblConfidence.Location = new Point(12, 66);
        lblConfidence.Name = "lblConfidence";
        lblConfidence.Size = new Size(316, 26);
        lblConfidence.TabIndex = 1;
        lblConfidence.Text = "Güven: -";
        //
        // lblScores
        //
        lblScores.AutoSize = true;
        lblScores.Location = new Point(12, 104);
        lblScores.Name = "lblScores";
        lblScores.Size = new Size(160, 15);
        lblScores.TabIndex = 2;
        lblScores.Text = "Tüm kategorilerin olasılıkları:";
        //
        // lvScores
        //
        lvScores.Columns.AddRange(new ColumnHeader[] { colCategory, colProbability });
        lvScores.FullRowSelect = true;
        lvScores.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        lvScores.Location = new Point(12, 124);
        lvScores.MultiSelect = false;
        lvScores.Name = "lvScores";
        lvScores.Size = new Size(316, 130);
        lvScores.TabIndex = 3;
        lvScores.UseCompatibleStateImageBehavior = false;
        lvScores.View = View.Details;
        //
        // colCategory
        //
        colCategory.Text = "Kategori";
        colCategory.Width = 180;
        //
        // colProbability
        //
        colProbability.Text = "Olasılık";
        colProbability.TextAlign = HorizontalAlignment.Right;
        colProbability.Width = 110;
        //
        // lblHistory
        //
        lblHistory.AutoSize = true;
        lblHistory.Location = new Point(12, 266);
        lblHistory.Name = "lblHistory";
        lblHistory.Size = new Size(170, 15);
        lblHistory.TabIndex = 4;
        lblHistory.Text = "Tahmin geçmişi (seçince gösterilir):";
        //
        // lvHistory
        //
        lvHistory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
        lvHistory.Columns.AddRange(new ColumnHeader[] { colFile, colHistoryCategory, colHistoryConfidence });
        lvHistory.FullRowSelect = true;
        lvHistory.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        lvHistory.Location = new Point(12, 286);
        lvHistory.MultiSelect = false;
        lvHistory.Name = "lvHistory";
        lvHistory.Size = new Size(316, 206);
        lvHistory.TabIndex = 5;
        lvHistory.UseCompatibleStateImageBehavior = false;
        lvHistory.View = View.Details;
        lvHistory.SelectedIndexChanged += lvHistory_SelectedIndexChanged;
        //
        // colFile
        //
        colFile.Text = "Dosya";
        colFile.Width = 150;
        //
        // colHistoryCategory
        //
        colHistoryCategory.Text = "Tahmin";
        colHistoryCategory.Width = 95;
        //
        // colHistoryConfidence
        //
        colHistoryConfidence.Text = "Güven";
        colHistoryConfidence.TextAlign = HorizontalAlignment.Right;
        colHistoryConfidence.Width = 55;
        //
        // lblStatus
        //
        lblStatus.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.BorderStyle = BorderStyle.Fixed3D;
        lblStatus.Location = new Point(12, 526);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(876, 24);
        lblStatus.TabIndex = 6;
        lblStatus.Text = "Hazır";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        //
        // MainForm
        //
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(900, 560);
        Controls.Add(lblStatus);
        Controls.Add(grpResult);
        Controls.Add(btnSaveResults);
        Controls.Add(btnPredictFolder);
        Controls.Add(btnSelectImage);
        Controls.Add(lblFile);
        Controls.Add(picImage);
        MinimumSize = new Size(760, 480);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Görüntü Sınıflandırma (ML.NET)";
        Load += MainForm_Load;
        ((System.ComponentModel.ISupportInitialize)picImage).EndInit();
        grpResult.ResumeLayout(false);
        grpResult.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private PictureBox picImage;
    private Label lblFile;
    private Button btnSelectImage;
    private GroupBox grpResult;
    private Label lblConfidence;
    private Label lblPrediction;
    private Label lblScores;
    private ListView lvScores;
    private ColumnHeader colCategory;
    private ColumnHeader colProbability;
    private Label lblHistory;
    private ListView lvHistory;
    private ColumnHeader colFile;
    private ColumnHeader colHistoryCategory;
    private ColumnHeader colHistoryConfidence;
    private Button btnPredictFolder;
    private Button btnSaveResults;
    private Label lblStatus;
}
