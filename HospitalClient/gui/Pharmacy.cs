using HospitalModel;
using HospitalServices;

namespace LabISS;

public partial class Pharmacy : Form, IHospitalObserver
{
    private IHospitalServices server;
    private HospitalModel.Pharmacy pharmacy;
    private List<KeyValuePair<Order, List<OrderItem>>> allOrders;
    public Pharmacy()
    {
        InitializeComponent();
    }
    
    public void SetServer(IHospitalServices service)
    {
        this.server = service;
    } 
        
    public void SetLoggedPharmacy(HospitalModel.Pharmacy loggedUser)
    {
        this.pharmacy = loggedUser;
        LoadData();
    }
    
    /*private Service service;
    private LabISS.domain.Pharmacy pharmacy;*/
    /*
    public void setService(Service service, LabISS.domain.Pharmacy pharmacy)
    {
        this.service = service;
        this.pharmacy = pharmacy;
        LoadData();
    }*/
    
    private void LoadData()
    {
        dataGridView1.AutoGenerateColumns = false;
        dataGridView1.Rows.Clear();
    
        IEnumerable<Order> orders = server.GetAllOrders();
        List<Order> orderList = orders.ToList();
    
        foreach (Order order in orderList)
        {
            dataGridView1.Rows.Add(order.section.Id, order.Id, order.Quantity, order.Status.ToString());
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

    private void Cell_Click(object sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0)
        {
            int selectedRowIndex = e.RowIndex;

            long id = (long)dataGridView1.Rows[selectedRowIndex].Cells["IdColumn"].Value;
            Order order = server.FindOrderById(id);
            
            dataGridView2.AutoGenerateColumns = false;
            dataGridView2.Rows.Clear();

            IEnumerable<OrderItem> orders = server.GetOrderItems(order);
            List<OrderItem> orderList = orders.ToList();
    
            foreach (OrderItem orderitem in orderList)
            {
                dataGridView2.Rows.Add(orderitem.DrugName, orderitem.Quantity);
            }
    
            dataGridView2.DataBindingComplete += (s, e) =>
            {
                int rowCount = dataGridView2.Rows.GetRowCount(DataGridViewElementStates.Visible);
                int rowHeight = dataGridView2.RowTemplate.Height;
                int headerHeight = dataGridView2.ColumnHeadersHeight;
                int totalHeight = (rowHeight * rowCount) + headerHeight + 5;
                dataGridView2.Height = Math.Min(totalHeight, 500);
            };
        }
    }

    private void CancelButton_Click(object sender, EventArgs e)
    {
        dataGridView2.Rows.Clear();
        dataGridView1.ClearSelection();
    }

    private void RefuseButton_Click(object sender, EventArgs e)
    {
        if (dataGridView1.SelectedRows.Count >= 0)
        {
            int selectedRowIndex = dataGridView1.SelectedRows[0].Index;

            long id = (long)dataGridView1.Rows[selectedRowIndex].Cells["IdColumn"].Value;

            Order order = server.FindOrderById(id);
            order.Status = Status.REFUSED;
            
            server.ModifyOrder(order);
            LoadData();
            dataGridView2.Rows.Clear();
            MessageBox.Show("Order has been refused.");
        }
        else
        {
            MessageBox.Show("Please select an order");
            return;
        }
    }
    
    private void HonorButton_Click(object sender, EventArgs e)
    {
        if (dataGridView1.SelectedRows.Count >= 0)
        {
            int selectedRowIndex = dataGridView1.SelectedRows[0].Index;

            long id = (long)dataGridView1.Rows[selectedRowIndex].Cells["IdColumn"].Value;

            Order order = server.FindOrderById(id);
            order.Status = Status.HONORED;
            
            server.ModifyOrder(order);
            LoadData();
            dataGridView2.Rows.Clear();
            MessageBox.Show("Order has been honored.");
        }
        else
        {
            MessageBox.Show("Please select an order");
            return;
        }
    }

    private void LogOut_Click(object sender, EventArgs e)
    {
        server.LogoutPharmacy(pharmacy, this);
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