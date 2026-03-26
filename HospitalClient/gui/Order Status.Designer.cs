using System.ComponentModel;

namespace LabISS;

partial class Order_Status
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
        button1 = new System.Windows.Forms.Button();
        dataGridView1 = new System.Windows.Forms.DataGridView();
        IdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        TotalQuantity = new System.Windows.Forms.DataGridViewTextBoxColumn();
        StatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        dataGridView2 = new System.Windows.Forms.DataGridView();
        NameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        QuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        comboBox1 = new System.Windows.Forms.ComboBox();
        label2 = new System.Windows.Forms.Label();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
        SuspendLayout();
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Trebuchet MS", 13.8F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.DarkSlateGray;
        label1.Location = new System.Drawing.Point(320, 26);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(223, 55);
        label1.TabIndex = 0;
        label1.Text = "Your Orders";
        // 
        // button1
        // 
        button1.Location = new System.Drawing.Point(645, 26);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(132, 41);
        button1.TabIndex = 1;
        button1.Text = "Exit";
        button1.UseVisualStyleBackColor = true;
        button1.Click += new EventHandler(Exit_Click);
        // 
        // dataGridView1
        // 
        dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { IdColumn, TotalQuantity, StatusColumn });
        dataGridView1.Location = new System.Drawing.Point(23, 157);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.RowHeadersWidth = 51;
        dataGridView1.Size = new System.Drawing.Size(428, 272);
        dataGridView1.TabIndex = 2;
        dataGridView1.Text = "dataGridView1";
        dataGridView1.CellClick += new DataGridViewCellEventHandler(Cell_Click);
        // 
        // IdColumn
        // 
        IdColumn.HeaderText = "Id";
        IdColumn.MinimumWidth = 6;
        IdColumn.Name = "IdColumn";
        IdColumn.Width = 125;
        // 
        // TotalQuantity
        // 
        TotalQuantity.HeaderText = "Total Quantity";
        TotalQuantity.MinimumWidth = 6;
        TotalQuantity.Name = "TotalQuantity";
        TotalQuantity.Width = 125;
        // 
        // StatusColumn
        // 
        StatusColumn.HeaderText = "Status";
        StatusColumn.MinimumWidth = 6;
        StatusColumn.Name = "StatusColumn";
        StatusColumn.Width = 125;
        // 
        // dataGridView2
        // 
        dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { NameColumn, QuantityColumn });
        dataGridView2.Location = new System.Drawing.Point(479, 157);
        dataGridView2.Name = "dataGridView2";
        dataGridView2.RowHeadersWidth = 51;
        dataGridView2.Size = new System.Drawing.Size(298, 272);
        dataGridView2.TabIndex = 3;
        dataGridView2.Text = "dataGridView2";
        // 
        // NameColumn
        // 
        NameColumn.HeaderText = "Drug Name";
        NameColumn.MinimumWidth = 6;
        NameColumn.Name = "NameColumn";
        NameColumn.Width = 125;
        // 
        // QuantityColumn
        // 
        QuantityColumn.HeaderText = "Quantity";
        QuantityColumn.MinimumWidth = 6;
        QuantityColumn.Name = "QuantityColumn";
        QuantityColumn.Width = 125;
        // 
        // comboBox1
        // 
        comboBox1.FormattingEnabled = true;
        comboBox1.Location = new System.Drawing.Point(23, 105);
        comboBox1.Name = "comboBox1";
        comboBox1.Size = new System.Drawing.Size(428, 28);
        comboBox1.TabIndex = 4;
        comboBox1.Text = "Choose the order\'s status";
        comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(479, 120);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(283, 34);
        label2.TabIndex = 5;
        label2.Text = "Selected drug\'s details:";
        // 
        // Order_Status
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.LightSteelBlue;
        ClientSize = new System.Drawing.Size(800, 450);
        Controls.Add(label2);
        Controls.Add(comboBox1);
        Controls.Add(dataGridView2);
        Controls.Add(dataGridView1);
        Controls.Add(button1);
        Controls.Add(label1);
        Text = "Order_Status";
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.DataGridViewTextBoxColumn NameColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn QuantityColumn;
    private System.Windows.Forms.ComboBox comboBox1;
    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.DataGridViewTextBoxColumn IdColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn TotalQuantity;
    private System.Windows.Forms.DataGridViewTextBoxColumn StatusColumn;
    private System.Windows.Forms.DataGridView dataGridView2;

    private System.Windows.Forms.Button button1;
    private System.Windows.Forms.DataGridView dataGridView1;

    private System.Windows.Forms.Label label1;

    #endregion
}