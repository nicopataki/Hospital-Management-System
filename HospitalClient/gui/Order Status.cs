using HospitalModel;
using HospitalServices;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace LabISS;

public partial class Order_Status : Form, IHospitalObserver
{
    private IHospitalServices server;
    private HospitalModel.Section section;
    private List<KeyValuePair<Order, List<OrderItem>>> allOrders;
    public Order_Status(IHospitalServices service)
    {
        this.server = service;
        InitializeComponent();
        comboBox1.Items.AddRange(Enum.GetNames(typeof(Status)));
    }
        
    public void SetLoggedSection(HospitalModel.Section loggedUser)
    {
        this.section = loggedUser;
        LoadData();
    }
    /*private Service service;
    private domain.Section section;

    public void setService(Service service, domain.Section section)
    {
        this.service = service;
        this.section = section;
        LoadData();
        
        comboBox1.Items.AddRange(Enum.GetNames(typeof(Status)));
    }
    
    public Order_Status()
    {
        InitializeComponent();
    }*/
    
    private void LoadData()
    {
        //allOrders = server.GetOrdersForSection(section);
        allOrders = server.GetOrdersForSection(section);
        if (allOrders == null || allOrders.Count == 0)
        {
            MessageBox.Show("Nu s-au găsit comenzi pentru această secțiune.");
            return;
        }
        UpdateGrid(allOrders);
    }
    
    private void UpdateGrid(List<KeyValuePair<Order, List<OrderItem>>> ordersToDisplay)
    {
        dataGridView1.Rows.Clear();

        foreach (var pair in ordersToDisplay)
        {
            Order order = pair.Key;
            List<OrderItem> items = pair.Value;

            string sectionId = order.section != null ? order.section.Id.ToString() : "N/A";
            string itemNames = string.Join(", ", items.Select(i => i.Drug.Name));

            dataGridView1.Rows.Add(order.Id, order.Quantity, order.Status.ToString());
        }

        dataGridView1.ClearSelection();
    }
    
    private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
    {
        string selected = comboBox1.SelectedItem.ToString();

        if (selected == "Toate")
        {
            UpdateGrid(allOrders);
        }
        else if (Enum.TryParse<Status>(selected, out var selectedStatus))
        {
            var filtered = allOrders
                .Where(p => p.Key.Status == selectedStatus)
                .ToList();

            UpdateGrid(filtered);
        }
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


    private void Exit_Click(object sender, EventArgs e)
    {
        this.Close();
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