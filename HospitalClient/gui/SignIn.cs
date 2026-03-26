using System.ComponentModel.DataAnnotations;
using HospitalClient.utils;
using HospitalServices;

namespace LabISS;

public partial class SignIn : Form
{
    private IHospitalServices server;
    private LogIn login;
    private Admin adminForm;
    private Section sectionForm;
    private Pharmacy pharmacyForm;
    private HospitalModel.Admin admin;
    private HospitalModel.Pharmacy pharmacy;
    private HospitalModel.Section section;
    public SignIn(IHospitalServices service)
    {
        this.server = service;
        InitializeComponent();
    }

    public void setLogin(LogIn login, Admin adminForm, Section sectionForm, Pharmacy pharmacyForm)
    {
        this.login = login;
        this.adminForm = adminForm;
        this.sectionForm = sectionForm;
        this.pharmacyForm = pharmacyForm;
    }
    
    private void SignIn_Click(object sender, EventArgs e)
    {
        string username = textBoxusername.Text;
        string password = textBoxpassword.Text;
        string confirmation = textBoxconfirm.Text;
        if (username == "" || password == "" || confirmation == "")
        {
            MessageBox.Show("Please fill all the information above");
            return;
        }
        else if (password != confirmation)
        {
            MessageBox.Show("Passwords do not match");
            return;
        }
        else if (!username.EndsWith("@gmail.com"))
        {
            MessageBox.Show("Username must be an email address");
            return;
        }

        if (server.EmailExists(username))
        {
            MessageBox.Show("There is already a user with this email");
            return;
        }

        if (checkBox1.Checked)
        {
            try
            {
                string hashedPassword = PasswordHasher.HashPassword(password);
                admin = new HospitalModel.Admin(username, hashedPassword);

                HospitalModel.Admin addedadmin = server.AddAdmin(admin, adminForm);

                MessageBox.Show("Admin added successfully");

                adminForm.SetLoggedAdmin(addedadmin);
                adminForm.Show();
                this.Hide();
                textBoxusername.ResetText();
                textBoxpassword.ResetText();
                textBoxconfirm.ResetText();
                checkBox1.Checked = false;
                checkBox2.Checked = false;
                checkBox3.Checked = false;
            }
            catch (HospitalException ex)
            {
                MessageBox.Show("Error at creating a new admin: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message);
            }
        }
        else if (checkBox2.Checked)
    {
        try
        {
            string hashedPassword = PasswordHasher.HashPassword(password);
            section = new HospitalModel.Section(username, hashedPassword);

            HospitalModel.Section addedsection = server.AddSection(section, sectionForm);

            MessageBox.Show("Section added successfully");

            sectionForm.SetLoggedSection(addedsection);
            sectionForm.Show();
            this.Hide();
            textBoxusername.ResetText();
            textBoxpassword.ResetText();
            textBoxconfirm.ResetText();
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
        }
        catch (HospitalException ex)
        {
            MessageBox.Show("Error at creating a new section: " + ex.Message);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Unexpected error: " + ex.Message);
        }
        } else if (checkBox3.Checked)
        {
            try
            {
                string hashedPassword = PasswordHasher.HashPassword(password);
                pharmacy = new HospitalModel.Pharmacy(username, hashedPassword);

                HospitalModel.Pharmacy addedpharmacy = server.AddPharmacy(pharmacy, pharmacyForm);

                MessageBox.Show("Pharmacy added successfully");

                pharmacyForm.SetLoggedPharmacy(addedpharmacy);
                pharmacyForm.Show();
                this.Hide();
                textBoxusername.ResetText();
                textBoxpassword.ResetText();
                textBoxconfirm.ResetText();
                checkBox1.Checked = false;
                checkBox2.Checked = false;
                checkBox3.Checked = false;
            }
            catch (HospitalException ex)
            {
                MessageBox.Show("Error at creating a new pharmacy: " + ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unexpected error: " + ex.Message);
            }
        }
        else
        {
            MessageBox.Show("One of the boxes must be checked!");
            return;
        }
    }
    
    private void LogIn_Click(object sender, EventArgs e)
    {
        try
        {
            login.Show();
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