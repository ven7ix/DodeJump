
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
            ButtonStart.Location = new Point(38, 309);
            ButtonStart.Name = "ButtonStart";
            ButtonStart.Size = new Size(299, 89);
            ButtonStart.TabIndex = 2;
            ButtonStart.Text = "Start";
            ButtonStart.UseVisualStyleBackColor = true;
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
            // Game
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(384, 673);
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
    }
}
