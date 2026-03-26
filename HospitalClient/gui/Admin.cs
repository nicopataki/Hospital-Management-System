using System.Data;
using HospitalModel;
using HospitalServices;

namespace LabISS;

public partial class Admin : Form, IHospitalObserver
{
    /*private Service service;
    private LabISS.domain.Admin admin;
    private long _selectedTrip;*/

    private IHospitalServices server;
    private HospitalModel.Admin admin;
    public Admin()
    {
        InitializeComponent();
    }
    
    public void SetServer(IHospitalServices server)
    {
        this.server = server;
    }
        
    public void SetLoggedAdmin(HospitalModel.Admin loggedUser)
    {
        this.admin = loggedUser;
        LoadData();
    }
/*
    public void setService(Service service, LabISS.domain.Admin admin)
    {
        this.service = service;
        this.admin = admin;
        LoadData();
    }*/
    
    private void LoadData()
    {
        dataGridView1.AutoGenerateColumns = false;
        dataGridView1.Rows.Clear();
    
        IEnumerable<Drug> drugs = server.GetAllDrugs();
        List<Drug> drugList = drugs.ToList();
    
        foreach (Drug drug in drugList)
        {
            dataGridView1.Rows.Add(drug.Name, drug.Price, drug.Description);
        }
    
        dataGridView1.DataBindingComplete += (s, e) =>
        {
            int rowCount = dataGridView1.Rows.GetRowCount(DataGridViewElementStates.Visible);
            int rowHeight = dataGridView1.RowTemplate.Height;
            int headerHeight = dataGridView1.ColumnHeadersHeight;
            int totalHeight = (rowHeight * rowCount) + headerHeight + 5;
            dataGridView1.Height = Math.Min(totalHeight, 500);
        };
    }

    private void AddButton_Click(object sender, EventArgs e)
    {
        if (textBox1.Text == "" || textBox2.Text == "" || textBox3.Text == "")
        {
            MessageBox.Show("Please fill all the fields");
            return;
        }
        string name = textBox1.Text;
        string priceString = textBox2.Text;
        string description = textBox3.Text;
        try
        {
            float price = float.Parse(priceString);
            Drug drug = new Drug(name, price, description);
            Drug drugAdded = server.AddDrug(drug);
            if (drugAdded != null)
            {
                MessageBox.Show("Durg succesfully added");
            }
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message);
        }
    }

    private void DeleteButton_Click(object sender, EventArgs e)
    {
        if (dataGridView1.SelectedRows.Count > 0)
        {
            int selectedRowIndex = dataGridView1.SelectedRows[0].Index;
            string name = dataGridView1.Rows[selectedRowIndex].Cells["NameColumn"].Value as string;
            float price = (float)dataGridView1.Rows[selectedRowIndex].Cells["PriceColumn"].Value;
            string description = dataGridView1.Rows[selectedRowIndex].Cells["DescriptionColumn"].Value as string;

            var confirmResult = MessageBox.Show("Are you sure you want to delete this medication?", "Confirm Delete", MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                Drug drug = server.FindDrugByName(name, price, description);
                server.DeleteDrug(drug);

                dataGridView1.Rows.RemoveAt(selectedRowIndex);
                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
            }
        }
        else
        {
            MessageBox.Show("Please select a drug to delete.");
        }
    }

    private void ModifyButton_Click(object sender, EventArgs e)
    {
        if (dataGridView1.SelectedRows.Count > 0)
        {
            int selectedRowIndex = dataGridView1.SelectedRows[0].Index;
            string name = dataGridView1.Rows[selectedRowIndex].Cells["NameColumn"].Value as string;
            float price = (float)dataGridView1.Rows[selectedRowIndex].Cells["PriceColumn"].Value;
            string description = dataGridView1.Rows[selectedRowIndex].Cells["DescriptionColumn"].Value as string;

            Drug d = new Drug(textBox1.Text, float.Parse(textBox2.Text), textBox3.Text);

            Drug drug = server.FindDrugByName(name, price, description);
            d.Id = drug.Id;
            try
            {
                Drug modifiedDrug = server.ModifyDrug(d);
                if (modifiedDrug is not null)
                {
                    MessageBox.Show("Drug successfully updated");
                }

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        else
        {
            MessageBox.Show("Please select a drug to update.");
        }
    }
    
    private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            int selectedRowIndex = e.RowIndex;

            string name = dataGridView1.Rows[selectedRowIndex].Cells["NameColumn"].Value as string;
            object priceValue = dataGridView1.Rows[selectedRowIndex].Cells["PriceColumn"].Value;
            string description = dataGridView1.Rows[selectedRowIndex].Cells["DescriptionColumn"].Value as string;

            textBox1.Text = name; 
            textBox2.Text = priceValue != null ? priceValue.ToString() : ""; 
            textBox3.Text = description;
        }
    }

    private void LogOut_Click(object sender, EventArgs e)
    {
        server.LogoutAdmin(admin, this);
        this.Hide();
    }

    public void DrugAdded(Drug drug)
    {
        if (!this.IsHandleCreated || this.IsDisposed)
            return;

        if (this.InvokeRequired)
        {
            this.BeginInvoke(new MethodInvoker(delegate { LoadData(); }));
        }
        else
        {
            LoadData();
        }
    }
    
    public void OrderModified(Order order)
    {
        if (!this.IsHandleCreated || this.IsDisposed)
        {
            MessageBox.Show("Nu merge");
            return;
        }

        if (this.InvokeRequired)
        {
            this.BeginInvoke(new MethodInvoker(delegate { LoadData(); }));
        }
        else
        {
            LoadData();
        }
    }

}