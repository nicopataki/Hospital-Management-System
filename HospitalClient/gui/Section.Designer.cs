using System.ComponentModel;

namespace LabISS;

partial class Section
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
        dataGridView1 = new System.Windows.Forms.DataGridView();
        NameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        PriceColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        DescriptionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        dataGridView2 = new System.Windows.Forms.DataGridView();
        NameColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
        QuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        label3 = new System.Windows.Forms.Label();
        textBox1 = new System.Windows.Forms.TextBox();
        button1 = new System.Windows.Forms.Button();
        button2 = new System.Windows.Forms.Button();
        button3 = new System.Windows.Forms.Button();
        button4 = new System.Windows.Forms.Button();
        button5 = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
        SuspendLayout();
        // 
        // label1
        // 
        label1.BackColor = System.Drawing.Color.LightSteelBlue;
        label1.Font = new System.Drawing.Font("Trebuchet MS", 13.8F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.DarkSlateGray;
        label1.Location = new System.Drawing.Point(335, 26);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(230, 56);
        label1.TabIndex = 0;
        label1.Text = "Section";
        // 
        // label2
        // 
        label2.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label2.Location = new System.Drawing.Point(17, 80);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(273, 47);
        label2.TabIndex = 1;
        label2.Text = "List of all drugs: ";
        // 
        // dataGridView1
        // 
        dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { NameColumn, PriceColumn, DescriptionColumn });
        dataGridView1.Location = new System.Drawing.Point(17, 117);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.RowHeadersWidth = 51;
        dataGridView1.Size = new System.Drawing.Size(423, 316);
        dataGridView1.TabIndex = 2;
        dataGridView1.Text = "dataGridView1";
        // 
        // NameColumn
        // 
        NameColumn.HeaderText = "Name";
        NameColumn.MinimumWidth = 6;
        NameColumn.Name = "NameColumn";
        NameColumn.Width = 125;
        // 
        // PriceColumn
        // 
        PriceColumn.HeaderText = "Price";
        PriceColumn.MinimumWidth = 6;
        PriceColumn.Name = "PriceColumn";
        PriceColumn.Width = 125;
        // 
        // DescriptionColumn
        // 
        DescriptionColumn.HeaderText = "Description";
        DescriptionColumn.MinimumWidth = 6;
        DescriptionColumn.Name = "DescriptionColumn";
        DescriptionColumn.Width = 125;
        // 
        // dataGridView2
        // 
        dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { NameColumn2, QuantityColumn });
        dataGridView2.Location = new System.Drawing.Point(481, 172);
        dataGridView2.Name = "dataGridView2";
        dataGridView2.RowHeadersWidth = 51;
        dataGridView2.Size = new System.Drawing.Size(303, 204);
        dataGridView2.TabIndex = 3;
        dataGridView2.Text = "dataGridView2";
        // 
        // NameColumn2
        // 
        NameColumn2.HeaderText = "Name";
        NameColumn2.MinimumWidth = 6;
        NameColumn2.Name = "NameColumn2";
        NameColumn2.Width = 125;
        // 
        // QuantityColumn
        // 
        QuantityColumn.HeaderText = "Quantity";
        QuantityColumn.MinimumWidth = 6;
        QuantityColumn.Name = "QuantityColumn";
        QuantityColumn.Width = 125;
        // 
        // label3
        // 
        label3.Font = new System.Drawing.Font("Trebuchet MS", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)0));
        label3.Location = new System.Drawing.Point(465, 80);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(172, 43);
        label3.TabIndex = 4;
        label3.Text = "Quantity:";
        // 
        // textBox1
        // 
        textBox1.Location = new System.Drawing.Point(571, 80);
        textBox1.Name = "textBox1";
        textBox1.Size = new System.Drawing.Size(213, 27);
        textBox1.TabIndex = 5;
        // 
        // button1
        // 
        button1.Location = new System.Drawing.Point(604, 126);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(180, 35);
        button1.TabIndex = 6;
        button1.Text = "Add Drug";
        button1.UseVisualStyleBackColor = true;
        button1.Click += new EventHandler(addDrug_Click);
        // 
        // button2
        // 
        button2.Location = new System.Drawing.Point(481, 398);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(143, 35);
        button2.TabIndex = 7;
        button2.Text = "Add Order";
        button2.UseVisualStyleBackColor = true;
        button2.Click += new EventHandler(addOrder_Click);
        // 
        // button3
        // 
        button3.Location = new System.Drawing.Point(648, 398);
        button3.Name = "button3";
        button3.Size = new System.Drawing.Size(135, 34);
        button3.TabIndex = 8;
        button3.Text = "Cancel";
        button3.UseVisualStyleBackColor = true;
        button3.Click += new EventHandler(Cancel_Click);
        // 
        // button4
        // 
        button4.Location = new System.Drawing.Point(682, 17);
        button4.Name = "button4";
        button4.Size = new System.Drawing.Size(101, 28);
        button4.TabIndex = 9;
        button4.Text = "LogOut";
        button4.UseVisualStyleBackColor = true;
        button4.Click += new EventHandler(LogOut_Clicked);
        // 
        // button5
        // 
        button5.Location = new System.Drawing.Point(20, 20);
        button5.Name = "button5";
        button5.Size = new System.Drawing.Size(163, 39);
        button5.TabIndex = 10;
        button5.Text = "Your Orders";
        button5.UseVisualStyleBackColor = true;
        button5.Click += new EventHandler(showOrders_Click);
        // 
        // Section
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.LightSteelBlue;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(button5);
        Controls.Add(button4);
        Controls.Add(button3);
        Controls.Add(button2);
        Controls.Add(button1);
        Controls.Add(textBox1);
        Controls.Add(label3);
        Controls.Add(dataGridView2);
        Controls.Add(dataGridView1);
        Controls.Add(label2);
        Controls.Add(label1);
        Text = "Section";
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Button button5;

    private System.Windows.Forms.TextBox textBox1;
    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.Button button2;
    private System.Windows.Forms.Button button3;
    private System.Windows.Forms.Button button4;

    private System.Windows.Forms.DataGridViewTextBoxColumn NameColumn2;
    private System.Windows.Forms.DataGridViewTextBoxColumn QuantityColumn;
    private System.Windows.Forms.Label label3;

    private System.Windows.Forms.DataGridViewTextBoxColumn NameColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn PriceColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn DescriptionColumn;

    private System.Windows.Forms.DataGridView dataGridView2;

    private System.Windows.Forms.DataGridView dataGridView1;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.Label label1;

    #endregion
}