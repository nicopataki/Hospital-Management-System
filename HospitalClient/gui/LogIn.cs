using System.Windows.Forms;
using HospitalClient.utils;
using HospitalServices;

namespace LabISS;

public partial class LogIn : Form
{
    private Admin adminForm;
    private Section sectionForm;
    private Pharmacy pharmacyForm;
    private HospitalModel.Admin admin;
    private HospitalModel.Pharmacy pharmacy;
    private HospitalModel.Section section;
    private IHospitalServices server;
    
    public void SetServer(IHospitalServices server)
    {
        this.server = server;
    }
        
    public void SetMainForm(Admin adminForm, Section sectionForm, Pharmacy pharmacyForm)
    {
        this.adminForm = adminForm;
        this.sectionForm = sectionForm;
        this.pharmacyForm = pharmacyForm;
    }
        
    public LogIn()
    {
        InitializeComponent();
    }

    private void LogIn_Click(object sender, EventArgs e)
    {
        string username = textBox1.Text;
        string password = textBox2.Text;
        HospitalModel.Admin admin = null;
        HospitalModel.Section section = null;
        HospitalModel.Pharmacy pharmacy = null;
        if (checkBox1.Checked)
        {
            admin = new HospitalModel.Admin(username, password);
            if (admin != null)
            {
                try
                {
                    HospitalModel.Admin tempAdmin = new HospitalModel.Admin(username, password);
                    HospitalModel.Admin validAdmin = server.LoginAdmin(tempAdmin, adminForm);

                    adminForm.SetLoggedAdmin(validAdmin);
                    adminForm.Show();
                    this.Hide();

                    textBox1.ResetText();
                    textBox2.ResetText();
                    checkBox1.Checked = false;
                    checkBox2.Checked = false;
                    checkBox3.Checked = false;
                }
                catch (Exception exception)
                {
                    MessageBox.Show("Eroare la autentificare: " + exception.Message);
                }
            }
            else
            {
                MessageBox.Show("Username, password or role is incorrect.");
                return;
            }
        } else if (checkBox2.Checked)
        {
            section = new HospitalModel.Section(username, password);
            if (section != null)
            {
                try
                {
                    HospitalModel.Section tempSection = new HospitalModel.Section(username, password);
                    HospitalModel.Section validSection = server.LoginSection(tempSection, sectionForm);
                    try
                    {
                        sectionForm.SetLoggedSection(validSection);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("SetLoggedSection failed: " + ex.Message);
                    }

                    sectionForm.Show();
                    this.Hide();
                    textBox1.ResetText();
                    textBox2.ResetText();
                    checkBox1.Checked = false;
                    checkBox2.Checked = false;
                    checkBox3.Checked = false;
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message);
                }
            }
            else
            {
                MessageBox.Show("Username, password or role is incorrect.");
                return;
            }
        } else if (checkBox3.Checked)
        {
            pharmacy = new HospitalModel.Pharmacy(username, password);
            if (pharmacy != null)
            {
                try
                {
                    HospitalModel.Pharmacy tempPharmacy = new HospitalModel.Pharmacy(username, password);
                    HospitalModel.Pharmacy validPharmacy = server.LoginPharmacy(tempPharmacy, pharmacyForm);
                    try
                    {
                        pharmacyForm.SetLoggedPharmacy(validPharmacy);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("SetLoggedPharamcy failed: " + ex.Message);
                    }
                    pharmacyForm.Show();
                    this.Hide();
                    textBox1.ResetText();
                    textBox2.ResetText();
                    checkBox1.Checked = false;
                    checkBox2.Checked = false;
                    checkBox3.Checked = false;
                }
                catch (Exception exception)
                {
                    MessageBox.Show(exception.Message);
                }
            }
            else
            {
                MessageBox.Show("Username, password or role is incorrect.");
                return;
            }
        }
        else
        {
            MessageBox.Show("One of the boxes must be checked!");
            return;
        }
        
    }

    private void SignIn_Click(object sender, EventArgs e)
    {
        try
        {
            SignIn signInView = new SignIn(server);
            signInView.setLogin(this, adminForm, sectionForm, pharmacyForm);
            signInView.Show();
            this.Hide();
        }
        catch (Exception exception)
        {
            MessageBox.Show(exception.Message);
        }
    }

    private void checkBox1_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBox1.Checked)
        {
            checkBox2.Checked = false;
            checkBox3.Checked = false;
        }
    }

    private void checkBox2_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBox2.Checked)
        {
            checkBox1.Checked = false;
            checkBox3.Checked = false;
        }
    }
    
    private void checkBox3_CheckedChanged(object sender, EventArgs e)
    {
        if (checkBox3.Checked)
        {
            checkBox2.Checked = false;
            checkBox1.Checked = false;
        }
    }
    
    
}