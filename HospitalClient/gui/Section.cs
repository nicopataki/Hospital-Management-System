using System.Collections;
using HospitalModel;
using HospitalServices;

namespace LabISS;

public partial class Section : Form, IHospitalObserver
{
    
    private IHospitalServices server;
    private HospitalModel.Section section;
    private List<OrderItem> currentOrderItems = new List<OrderItem>();
    public Section()
    {
        InitializeComponent();
    }
    
    public void SetServer(IHospitalServices server)
    {
        this.server = server;
    }
        
    public void SetLoggedSection(HospitalModel.Section loggedUser)
    {
        this.section = loggedUser;
        LoadData();
    }
    /*private Service service;
    private LabISS.domain.Section section;

    public Section()
    {
        InitializeComponent();
    }

    public void setService(Service service, LabISS.domain.Section section)
    {
        this.service = service;
        this.section = section;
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

    private void addDrug_Click(object sender, EventArgs e)
    {
        if (dataGridView1.SelectedRows.Count > 0)
        {
            try{
                    int selectedRowIndex = dataGridView1.SelectedRows[0].Index;

                    string drugName = dataGridView1.Rows[selectedRowIndex].Cells["NameColumn"].Value.ToString();
                    float unitPrice = Convert.ToSingle(dataGridView1.Rows[selectedRowIndex].Cells["PriceColumn"].Value);
                    string drugDescription = dataGridView1.Rows[selectedRowIndex].Cells["DescriptionColumn"].Value.ToString();

                    Drug selectedDrug = server.FindDrugByName(drugName, unitPrice, drugDescription);

                    int quantity = int.Parse(textBox1.Text);

                    OrderItem orderItem = new OrderItem(drugName, quantity, selectedDrug, null);

                    currentOrderItems.Add(orderItem);

                    dataGridView2.Rows.Add(drugName, quantity);

                    MessageBox.Show("Drug successfully added to order list.");
                    textBox1.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        } else
        {
            MessageBox.Show("Select a drug");
        }
    }

    private void Cancel_Click(object sender, EventArgs e)
    {
        var confirmResult = MessageBox.Show("Are you sure you want to cancel this order?", "Confirm Cancel", MessageBoxButtons.YesNo);
        if (confirmResult == DialogResult.Yes)
        {
            currentOrderItems.Clear();
            dataGridView2.Rows.Clear();
        }
    }

    private void addOrder_Click(object sender, EventArgs e)
    {
        if (currentOrderItems.Count > 0)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Please enter a quantity");
                return;
            }
            int quantity = int.Parse(textBox1.Text);
            
            Order order = new Order(this.section, quantity, Status.PENDING);
            Order addedOrder = server.AddOrder(order);
            if (addedOrder != null)
            {
                foreach (var item in currentOrderItems)
                {
                    item.Order = addedOrder;
                }
                ICollection<OrderItem> orderItems = server.AddOrderItem(currentOrderItems);
                
                MessageBox.Show("Order successfully added.");
                dataGridView1.ClearSelection();
                dataGridView2.Rows.Clear();
                textBox1.Clear();
            }
        }
        else
        {
            MessageBox.Show("There are no drugs selected for this order");
        }
    }

    private void showOrders_Click(object sender, EventArgs e)
    {
        Order_Status ordersView = new Order_Status(server);
        HospitalModel.Section sectionn = server.SearchSectionByName(section.Email, section.Password);
        ordersView.SetLoggedSection(sectionn);
        ordersView.Show();
    }

    private void LogOut_Clicked(object sender, EventArgs e)
    {
        server.LogoutSection(section, this);
        this.Hide();
    }
    
    public void DrugAdded(Drug drug)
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