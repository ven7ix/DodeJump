
namespace DodeJump
{
    partial class Game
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
            components = new System.ComponentModel.Container();
            GameTimer = new System.Windows.Forms.Timer(components);
            LabelCoinsCollected = new Label();
            ButtonStart = new Button();
            LabelTotalCoinsCollected = new Label();
            LabelTotalKilledEnemies = new Label();
            LabelEnemiesKilled = new Label();
            ButtonNewBG = new Button();
            SuspendLayout();
            // 
            // GameTimer
            // 
            GameTimer.Interval = 13;
            GameTimer.Tick += GameTimer_Tick;
            // 
            // LabelCoinsCollected
            // 
            LabelCoinsCollected.AutoSize = true;
            LabelCoinsCollected.Location = new Point(12, 9);
            LabelCoinsCollected.Name = "LabelCoinsCollected";
            LabelCoinsCollected.Size = new Size(47, 15);
            LabelCoinsCollected.TabIndex = 1;
            LabelCoinsCollected.Text = "coins: 0";
            // 
            // ButtonStart
            // 
            ButtonStart.BackColor = Color.Black;
            ButtonStart.BackgroundImageLayout = ImageLayout.Center;
            ButtonStart.ForeColor = Color.Transparent;
            ButtonStart.Image = Properties.Resources.start;
            ButtonStart.Location = new Point(38, 306);
            ButtonStart.Name = "ButtonStart";
            ButtonStart.Size = new Size(299, 146);
            ButtonStart.TabIndex = 2;
            ButtonStart.UseVisualStyleBackColor = false;
            ButtonStart.Click += ButtonStart_Click;
            // 
            // LabelTotalCoinsCollected
            // 
            LabelTotalCoinsCollected.AutoSize = true;
            LabelTotalCoinsCollected.Location = new Point(136, 194);
            LabelTotalCoinsCollected.Name = "LabelTotalCoinsCollected";
            LabelTotalCoinsCollected.Size = new Size(100, 15);
            LabelTotalCoinsCollected.TabIndex = 3;
            LabelTotalCoinsCollected.Text = "Coins collected: 0";
            // 
            // LabelTotalKilledEnemies
            // 
            LabelTotalKilledEnemies.AutoSize = true;
            LabelTotalKilledEnemies.Location = new Point(136, 223);
            LabelTotalKilledEnemies.Name = "LabelTotalKilledEnemies";
            LabelTotalKilledEnemies.Size = new Size(94, 15);
            LabelTotalKilledEnemies.TabIndex = 4;
            LabelTotalKilledEnemies.Text = "Enemies killed: 0";
            // 
            // LabelEnemiesKilled
            // 
            LabelEnemiesKilled.AutoSize = true;
            LabelEnemiesKilled.Location = new Point(12, 35);
            LabelEnemiesKilled.Name = "LabelEnemiesKilled";
            LabelEnemiesKilled.Size = new Size(39, 15);
            LabelEnemiesKilled.TabIndex = 5;
            LabelEnemiesKilled.Text = "kills: 0";
            // 
            // ButtonNewBG
            // 
            ButtonNewBG.BackgroundImage = Properties.Resources.bg;
            ButtonNewBG.BackgroundImageLayout = ImageLayout.Stretch;
            ButtonNewBG.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ButtonNewBG.ForeColor = SystemColors.ControlLightLight;
            ButtonNewBG.Location = new Point(82, 516);
            ButtonNewBG.Name = "ButtonNewBG";
            ButtonNewBG.Size = new Size(198, 81);
            ButtonNewBG.TabIndex = 6;
            ButtonNewBG.Text = "Buy new background for 20c";
            ButtonNewBG.UseVisualStyleBackColor = true;
            ButtonNewBG.Click += ButtonNewBG_Click;
            // 
            // Game
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 673);
            Controls.Add(ButtonNewBG);
            Controls.Add(LabelEnemiesKilled);
            Controls.Add(LabelTotalKilledEnemies);
            Controls.Add(LabelTotalCoinsCollected);
            Controls.Add(ButtonStart);
            Controls.Add(LabelCoinsCollected);
            DoubleBuffered = true;
            Name = "Game";
            Text = "Game";
            Load += Game_Load;
            Paint += GameMenu_Paint;
            KeyDown += GameMenu_KeyDown;
            KeyUp += GameMenu_KeyUp;
            ResumeLayout(false);
            PerformLayout();
        }
        #endregion

        private System.Windows.Forms.Timer GameTimer;
        public Label LabelCoinsCollected;
        private Button ButtonStart;
        private Label LabelTotalCoinsCollected;
        private Label LabelTotalKilledEnemies;
        private Label LabelEnemiesKilled;
        private Button ButtonNewBG;
    }
}
