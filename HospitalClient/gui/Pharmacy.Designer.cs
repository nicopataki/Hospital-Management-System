using System.ComponentModel;

namespace LabISS;

partial class Pharmacy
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
        SectionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        IdColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        TotalQuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        StatusColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        dataGridView2 = new System.Windows.Forms.DataGridView();
        NameColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        QuantityColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
        button2 = new System.Windows.Forms.Button();
        button3 = new System.Windows.Forms.Button();
        button4 = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
        SuspendLayout();
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Trebuchet MS", 13.8F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)0));
        label1.ForeColor = System.Drawing.Color.DarkSlateGray;
        label1.Location = new System.Drawing.Point(321, 24);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(269, 71);
        label1.TabIndex = 0;
        label1.Text = "Pharmacy";
        // 
        // button1
        // 
        button1.Location = new System.Drawing.Point(714, 24);
        button1.Name = "button1";
        button1.Size = new System.Drawing.Size(142, 43);
        button1.TabIndex = 1;
        button1.Text = "LogOut";
        button1.UseVisualStyleBackColor = true;
        button1.Click += new EventHandler(LogOut_Click);
        // 
        // dataGridView1
        // 
        dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { SectionColumn, IdColumn, TotalQuantityColumn, StatusColumn });
        dataGridView1.Location = new System.Drawing.Point(8, 187);
        dataGridView1.Name = "dataGridView1";
        dataGridView1.RowHeadersWidth = 51;
        dataGridView1.Size = new System.Drawing.Size(552, 277);
        dataGridView1.TabIndex = 2;
        dataGridView1.Text = "dataGridView1";
        dataGridView1.CellClick += new DataGridViewCellEventHandler(Cell_Click);
        // 
        // SectionColumn
        // 
        SectionColumn.HeaderText = "Section";
        SectionColumn.MinimumWidth = 6;
        SectionColumn.Name = "SectionColumn";
        SectionColumn.Width = 125;
        // 
        // IdColumn
        // 
        IdColumn.HeaderText = "Id";
        IdColumn.MinimumWidth = 6;
        IdColumn.Name = "IdColumn";
        IdColumn.Width = 125;
        // 
        // TotalQuantityColumn
        // 
        TotalQuantityColumn.HeaderText = "Total Quantity";
        TotalQuantityColumn.MinimumWidth = 6;
        TotalQuantityColumn.Name = "TotalQuantityColumn";
        TotalQuantityColumn.Width = 125;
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
        dataGridView2.Location = new System.Drawing.Point(576, 187);
        dataGridView2.Name = "dataGridView2";
        dataGridView2.RowHeadersWidth = 51;
        dataGridView2.Size = new System.Drawing.Size(303, 277);
        dataGridView2.TabIndex = 3;
        dataGridView2.Text = "dataGridView2";
        // 
        // NameColumn
        // 
        NameColumn.HeaderText = "Name";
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
        // button2
        // 
        button2.Location = new System.Drawing.Point(576, 79);
        button2.Name = "button2";
        button2.Size = new System.Drawing.Size(115, 50);
        button2.TabIndex = 4;
        button2.Text = "Honor Order";
        button2.UseVisualStyleBackColor = true;
        button2.Click += new EventHandler(HonorButton_Click);
        // 
        // button3
        // 
        button3.Location = new System.Drawing.Point(577, 136);
        button3.Name = "button3";
        button3.Size = new System.Drawing.Size(114, 46);
        button3.TabIndex = 5;
        button3.Text = "Refuse Order";
        button3.UseVisualStyleBackColor = true;
        button3.Click += new EventHandler(RefuseButton_Click);
        // 
        // button4
        // 
        button4.Location = new System.Drawing.Point(760, 136);
        button4.Name = "button4";
        button4.Size = new System.Drawing.Size(119, 45);
        button4.TabIndex = 6;
        button4.Text = "Cancel";
        button4.UseVisualStyleBackColor = true;
        button4.Click += new EventHandler(CancelButton_Click);
        // 
        // Pharmacy
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.Color.LightSteelBlue;
        ClientSize = new System.Drawing.Size(883, 473);
        Controls.Add(button4);
        Controls.Add(button3);
        Controls.Add(button2);
        Controls.Add(dataGridView2);
        Controls.Add(dataGridView1);
        Controls.Add(button1);
        Controls.Add(label1);
        Text = "Pharmacy";
        ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
        ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.DataGridViewTextBoxColumn NameColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn QuantityColumn;
    private System.Windows.Forms.Button button2;
    private System.Windows.Forms.Button button3;
    private System.Windows.Forms.Button button4;

    private System.Windows.Forms.DataGridViewTextBoxColumn SectionColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn IdColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn TotalQuantityColumn;
    private System.Windows.Forms.DataGridViewTextBoxColumn StatusColumn;
    private System.Windows.Forms.DataGridView dataGridView2;

    private System.Windows.Forms.DataGridView dataGridView1;

    private System.Windows.Forms.Button button1;

    private System.Windows.Forms.Label label1;

    #endregion
}