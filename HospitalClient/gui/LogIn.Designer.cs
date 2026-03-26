using System.ComponentModel;

namespace LabISS;

partial class LogIn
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
        label1 = new System.Windows.Forms.Label();
        label2 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        textBox1 = new System.Windows.Forms.TextBox();
        textBox2 = new System.Windows.Forms.TextBox();
        button1 = new System.Windows.Forms.Button();
        label4 = new System.Windows.Forms.Label();
        button2 = new System.Windows.Forms.Button();
        checkBox1 = new System.Windows.Forms.CheckBox();
        checkBox2 = new System.Windows.Forms.CheckBox();
        checkBox3 = new System.Windows.Forms.CheckBox();
        SuspendLayout();
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Trebuchet MS", 13.8F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.DarkSlateGray;
        label1.Location = new System.Drawing.Point(343, 23);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(161, 43);
        label1.TabIndex = 0;
        label1.Text = "Welcome!";
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label2.ForeColor = System.Drawing.Color.Navy;
        label2.Location = new System.Drawing.Point(181, 92);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(192, 47);
        label2.TabIndex = 1;
        label2.Text = "Username: ";
        // 
        // label3
        // 
        label3.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label3.ForeColor = System.Drawing.Color.Navy;
        label3.Location = new System.Drawing.Point(181, 151);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(192, 31);
        label3.TabIndex = 2;
        label3.Text = "Password: ";
        // 
        // textBox1
        // 
        textBox1.BackColor = System.Drawing.SystemColors.InactiveCaption;
        textBox1.Font = new System.Drawing.Font("Trebuchet MS", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBox1.Location = new System.Drawing.Point(312, 95);
        textBox1.Name = "textBox1";
        textBox1.Size = new System.Drawing.Size(272, 28);
        textBox1.TabIndex = 3;
        // 
        // textBox2
        // 
        textBox2.BackColor = System.Drawing.SystemColors.InactiveCaption;
        textBox2.Font = new System.Drawing.Font("Trebuchet MS", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        textBox2.Location = new System.Drawing.Point(312, 151);
        textBox2.Name = "textBox2";
        textBox2.Size = new System.Drawing.Size(272, 28);
        textBox2.TabIndex = 4;
        textBox2.UseSystemPasswordChar = true;
        // 
        // button1
        // 
        button1.Location = new System.Drawing.Point(340, 313);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(164, 30);
        button1.TabIndex = 5;
        button1.Text = "LogIn";
        button1.UseVisualStyleBackColor = true;
        button1.Click += new EventHandler(LogIn_Click);
        // 
        // label4
        // 
        label4.Location = new System.Drawing.Point(322, 357);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(240, 35);
        label4.TabIndex = 6;
        label4.Text = "You don\'t have an account?";
        // 
        // button2
        // 
        button2.Location = new System.Drawing.Point(343, 395);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(148, 32);
        button2.TabIndex = 7;
        button2.Text = "SignIn";
        button2.UseVisualStyleBackColor = true;
        button2.Click += new EventHandler(SignIn_Click);
        // 
        // checkBox1
        // 
        checkBox1.Location = new System.Drawing.Point(312, 185);
        checkBox1.Name = "checkBox1";
        checkBox1.Size = new System.Drawing.Size(133, 36);
        checkBox1.TabIndex = 8;
        checkBox1.Text = "Admin";
        checkBox1.UseVisualStyleBackColor = true;
        checkBox1.CheckedChanged += new EventHandler(checkBox1_CheckedChanged);
        // 
        // checkBox2
        // 
        checkBox2.Location = new System.Drawing.Point(312, 227);
        checkBox2.Name = "checkBox2";
        checkBox2.Size = new System.Drawing.Size(242, 38);
        checkBox2.TabIndex = 9;
        checkBox2.Text = "Section";
        checkBox2.UseVisualStyleBackColor = true;
        checkBox2.CheckedChanged += new EventHandler(checkBox2_CheckedChanged);
        // 
        // checkBox3
        // 
        checkBox3.Location = new System.Drawing.Point(312, 271);
        checkBox3.Name = "checkBox3";
        checkBox3.Size = new System.Drawing.Size(160, 36);
        checkBox3.TabIndex = 10;
        checkBox3.Text = "Pharmacy";
        checkBox3.UseVisualStyleBackColor = true;
        checkBox3.CheckedChanged += new EventHandler(checkBox3_CheckedChanged);
        // 
        // LogIn
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.LightSteelBlue;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(checkBox3);
        Controls.Add(checkBox2);
        Controls.Add(checkBox1);
        Controls.Add(button2);
        Controls.Add(label4);
        Controls.Add(button1);
        Controls.Add(textBox2);
        Controls.Add(textBox1);
        Controls.Add(label3);
        Controls.Add(label2);
        Controls.Add(label1);
        Text = "LogIn";
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.CheckBox checkBox1;
    private System.Windows.Forms.CheckBox checkBox2;
    private System.Windows.Forms.CheckBox checkBox3;

    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Label label4;
    private System.Windows.Forms.Button button2;

    private System.Windows.Forms.TextBox textBox1;
    private System.Windows.Forms.TextBox textBox2;

    private System.Windows.Forms.Label label2;
    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.Label label1;

    #endregion
}