using System.ComponentModel;

namespace LabISS;

partial class SignIn
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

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
        labelSignIn = new System.Windows.Forms.Label();
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        textBoxusername = new System.Windows.Forms.TextBox();
        textBoxpassword = new System.Windows.Forms.TextBox();
        textBoxconfirm = new System.Windows.Forms.TextBox();
        buttonSignIn = new System.Windows.Forms.Button();
        buttonLogIn = new System.Windows.Forms.Button();
        label4 = new System.Windows.Forms.Label();
        checkBox1 = new System.Windows.Forms.CheckBox();
        checkBox2 = new System.Windows.Forms.CheckBox();
        checkBox3 = new System.Windows.Forms.CheckBox();
        SuspendLayout();
        // 
        // labelSignIn
        // 
        labelSignIn.Font = new System.Drawing.Font("Trebuchet MS", 13.8F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)0));
        labelSignIn.ForeColor = System.Drawing.Color.DarkSlateGray;
        labelSignIn.Location = new System.Drawing.Point(266, 27);
        labelSignIn.Name = "labelSignIn";
        labelSignIn.Size = new System.Drawing.Size(271, 63);
        labelSignIn.TabIndex = 0;
        labelSignIn.Text = "Welcome!";
        labelSignIn.TextAlign = System.Drawing.ContentAlignment.TopCenter;
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.MidnightBlue;
        label1.Location = new System.Drawing.Point(93, 72);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(182, 31);
        label1.TabIndex = 1;
        label1.Text = "Username:";
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label2.ForeColor = System.Drawing.Color.MidnightBlue;
        label2.Location = new System.Drawing.Point(93, 127);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(220, 46);
        label2.TabIndex = 2;
        label2.Text = "Password: ";
        // 
        // label3
        // 
        label3.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label3.ForeColor = System.Drawing.Color.MidnightBlue;
        label3.Location = new System.Drawing.Point(93, 173);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(210, 49);
        label3.TabIndex = 3;
        label3.Text = "Confirm password: ";
        // 
        // textBoxusername
        // 
        textBoxusername.BackColor = System.Drawing.SystemColors.InactiveCaption;
        textBoxusername.Font = new System.Drawing.Font("Trebuchet MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBoxusername.Location = new System.Drawing.Point(310, 72);
        textBoxusername.Name = "textBoxusername";
        textBoxusername.Size = new System.Drawing.Size(295, 25);
        textBoxusername.TabIndex = 4;
        // 
        // textBoxpassword
        // 
        textBoxpassword.BackColor = System.Drawing.SystemColors.InactiveCaption;
        textBoxpassword.Font = new System.Drawing.Font("Trebuchet MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBoxpassword.Location = new System.Drawing.Point(310, 127);
        textBoxpassword.Name = "textBoxpassword";
        textBoxpassword.Size = new System.Drawing.Size(295, 25);
        textBoxpassword.TabIndex = 5;
        textBoxpassword.UseSystemPasswordChar = true;
        // 
        // textBoxconfirm
        // 
        textBoxconfirm.BackColor = System.Drawing.SystemColors.InactiveCaption;
        textBoxconfirm.Font = new System.Drawing.Font("Trebuchet MS", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBoxconfirm.Location = new System.Drawing.Point(310, 173);
        textBoxconfirm.Name = "textBoxconfirm";
        textBoxconfirm.Size = new System.Drawing.Size(295, 25);
        textBoxconfirm.TabIndex = 6;
        textBoxconfirm.UseSystemPasswordChar = true;
        // 
        // buttonSignIn
        // 
        buttonSignIn.Location = new System.Drawing.Point(337, 327);
        buttonSignIn.Name = "buttonSignIn";
        buttonSignIn.Size = new System.Drawing.Size(151, 38);
        buttonSignIn.TabIndex = 7;
        buttonSignIn.Text = "SignIn";
        buttonSignIn.UseVisualStyleBackColor = true;
        buttonSignIn.Click += new EventHandler(SignIn_Click);
        // 
        // buttonLogIn
        // 
        buttonLogIn.Location = new System.Drawing.Point(339, 404);
        buttonLogIn.Name = "buttonLogIn";
        buttonLogIn.Size = new System.Drawing.Size(149, 34);
        buttonLogIn.TabIndex = 8;
        buttonLogIn.Text = "LogIn";
        buttonLogIn.UseVisualStyleBackColor = true;
        buttonLogIn.Click += new EventHandler(LogIn_Click);
        // 
        // label4
        // 
        label4.Location = new System.Drawing.Point(310, 377);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(252, 33);
        label4.TabIndex = 9;
        label4.Text = "Do you already have an account?";
        // 
        // checkBox1
        // 
        checkBox1.Location = new System.Drawing.Point(310, 217);
        checkBox1.Name = "checkBox1";
        checkBox1.Size = new System.Drawing.Size(260, 31);
        checkBox1.TabIndex = 10;
        checkBox1.Text = "Administrator";
        checkBox1.UseVisualStyleBackColor = true;
        checkBox1.CheckedChanged += new EventHandler(checkBox1_CheckedChanged);
        // 
        // checkBox2
        // 
        checkBox2.Location = new System.Drawing.Point(310, 254);
        checkBox2.Name = "checkBox2";
        checkBox2.Size = new System.Drawing.Size(173, 24);
        checkBox2.TabIndex = 11;
        checkBox2.Text = "Personal Sectie";
        checkBox2.UseVisualStyleBackColor = true;
        checkBox2.CheckedChanged += new EventHandler(checkBox2_CheckedChanged);
        // 
        // checkBox3
        // 
        checkBox3.Location = new System.Drawing.Point(310, 274);
        checkBox3.Name = "checkBox3";
        checkBox3.Size = new System.Drawing.Size(123, 47);
        checkBox3.TabIndex = 12;
        checkBox3.Text = "Farmacist";
        checkBox3.UseVisualStyleBackColor = true;
        checkBox3.CheckedChanged += new EventHandler(checkBox3_CheckedChanged);
        // 
        // SignIn
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.LightSteelBlue;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(checkBox3);
        Controls.Add(checkBox2);
        Controls.Add(checkBox1);
        Controls.Add(label4);
        Controls.Add(buttonLogIn);
        Controls.Add(buttonSignIn);
        Controls.Add(textBoxconfirm);
        Controls.Add(textBoxpassword);
        Controls.Add(textBoxusername);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Controls.Add(labelSignIn);
        Text = "SignIn";
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.CheckBox checkBox1;
    private System.Windows.Forms.CheckBox checkBox2;
    private System.Windows.Forms.CheckBox checkBox3;

    private System.Windows.Forms.Button buttonSignIn;
    private System.Windows.Forms.Button buttonLogIn;
    private System.Windows.Forms.Label label4;

    private System.Windows.Forms.TextBox textBoxpassword;
    private System.Windows.Forms.TextBox textBoxconfirm;

    private System.Windows.Forms.TextBox textBoxusername;

    private System.Windows.Forms.Label label1;
    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.Label labelSignIn;

    #endregion
}