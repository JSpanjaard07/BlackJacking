namespace BlackJacking;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Button button2;
    private System.Windows.Forms.Button button3;
    private System.Windows.Forms.Button button4;
    private System.Windows.Forms.Button button5;
    private System.Windows.Forms.Button button6;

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
        button1 = new System.Windows.Forms.Button();
        button2 = new System.Windows.Forms.Button();
        button3 = new System.Windows.Forms.Button();
        button4 = new System.Windows.Forms.Button();
        button5 = new System.Windows.Forms.Button();
        button6 = new System.Windows.Forms.Button();
        lblDealer = new System.Windows.Forms.Label();
        lblPlayer = new System.Windows.Forms.Label();
        lblStatus = new System.Windows.Forms.Label();
        SuspendLayout();
        // 
        // button1
        // 
        button1.Location = new System.Drawing.Point(689, 205);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(99, 51);
        button1.TabIndex = 0;
        button1.Text = "Start";
        button1.UseVisualStyleBackColor = true;
        button1.Click += button1_Click;
        // 
        // button2
        // 
        button2.Location = new System.Drawing.Point(690, 262);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(99, 47);
        button2.TabIndex = 1;
        button2.Text = "Exit";
        button2.UseVisualStyleBackColor = true;
        button2.Click += button2_Click;
        // 
        // button3
        // 
        button3.Location = new System.Drawing.Point(585, 205);
        button3.Name = "button3";
        button3.Size = new System.Drawing.Size(98, 51);
        button3.TabIndex = 2;
        button3.Text = "Stand";
        button3.UseVisualStyleBackColor = true;
        button3.Click += btnStand_Click;
        // 
        // button4
        // 
        button4.Location = new System.Drawing.Point(689, 149);
        button4.Name = "button4";
        button4.Size = new System.Drawing.Size(99, 50);
        button4.TabIndex = 3;
        button4.Text = "Shuffle";
        button4.UseVisualStyleBackColor = true;
        // 
        // button5
        // 
        button5.Location = new System.Drawing.Point(585, 262);
        button5.Name = "button5";
        button5.Size = new System.Drawing.Size(99, 47);
        button5.TabIndex = 4;
        button5.Text = "Deal";
        button5.UseVisualStyleBackColor = true;
        // 
        // button6
        // 
        button6.Location = new System.Drawing.Point(585, 149);
        button6.Name = "button6";
        button6.Size = new System.Drawing.Size(98, 50);
        button6.TabIndex = 5;
        button6.Text = "Hit";
        button6.UseVisualStyleBackColor = true;
        button6.Click += btnHit_Click;
        // 
        // lblDealer
        // 
        lblDealer.Location = new System.Drawing.Point(12, 66);
        lblDealer.Name = "lblDealer";
        lblDealer.Size = new System.Drawing.Size(197, 190);
        lblDealer.TabIndex = 6;
        lblDealer.Text = "Dealer label";
        // 
        // lblPlayer
        // 
        lblPlayer.Location = new System.Drawing.Point(12, 294);
        lblPlayer.Name = "lblPlayer";
        lblPlayer.Size = new System.Drawing.Size(190, 147);
        lblPlayer.TabIndex = 7;
        lblPlayer.Text = "Player label";
        // 
        // lblStatus
        // 
        lblStatus.Location = new System.Drawing.Point(261, 66);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new System.Drawing.Size(225, 173);
        lblStatus.TabIndex = 8;
        lblStatus.Text = "Status label";
        // 
        // Form1
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(lblStatus);
        Controls.Add(lblPlayer);
        Controls.Add(lblDealer);
        Controls.Add(button6);
        Controls.Add(button5);
        Controls.Add(button4);
        Controls.Add(button3);
        Controls.Add(button2);
        Controls.Add(button1);
        Text = "BlackJacking";
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label lblDealer;
    private System.Windows.Forms.Label lblPlayer;
    private System.Windows.Forms.Label lblStatus;

    #endregion
}