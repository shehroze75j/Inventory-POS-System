using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace InventoryPoS
{
    public partial class RegisterForm : Form
    {
        SqlConnection connect = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\123\OneDrive\Documentos\inventory.mdf;Integrated Security=True;Connect Timeout=30");
        public RegisterForm()
        {
            InitializeComponent();
        }

        private void lblRegister_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if(regUsername.Text=="" || regPassword.Text == "" || txtConfirmPassword.Text == "")
            {
                MessageBox.Show("Please fill in all fields", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if(checkConnection())
                {
                    try
                    {
                        connect.Open();
                        string checkUsername = "SELECT * FROM facilitators WHERE Username=@usern";
                        using (SqlCommand cmd = new SqlCommand(checkUsername,connect))
                        {
                            cmd.Parameters.AddWithValue("@usern", regUsername.Text.Trim());
                            SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                            DataTable dt = new DataTable();
                            adapter.Fill(dt);
                            if(dt.Rows.Count>0)
                            {
                                MessageBox.Show(regUsername.Text.Trim()+
                                    " is already taken", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else if(regPassword.Text.Length <8 )
                            {
                                MessageBox.Show("Password must be at least 8 characters", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else if(regPassword.Text.Trim() != txtConfirmPassword.Text.Trim())
                            {
                                MessageBox.Show("Passwords do not match", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                string insertData = "INSERT INTO facilitators (Username,Password,Role,Status,Date) VALUES(@usern, @pass, @role, @status, @date)";
                                using (SqlCommand insertD = new SqlCommand(insertData, connect))
                                {
                                    insertD.Parameters.AddWithValue("@usern", regUsername.Text.Trim());
                                    insertD.Parameters.AddWithValue("@pass", regPassword.Text.Trim());
                                    insertD.Parameters.AddWithValue("@role", "Cashier");
                                    insertD.Parameters.AddWithValue("@status", "Approval");
                                    insertD.Parameters.AddWithValue("@date", DateTime.Now);
                                    insertD.ExecuteNonQuery();
                                    MessageBox.Show("Registeration Successfull", "Infromation Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    Form1 form = new Form1();
                                    form.Show();
                                    this.Hide();

                                }
                            }
                        }
                        
                    }
                    catch(Exception ex)
                    {
                        MessageBox.Show("Connection Failed : " + ex
                            , "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        connect.Close();
                    }
                }
            }
        }

        public bool checkConnection()
        {
            if (connect.State == ConnectionState.Closed)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            regPassword.PasswordChar = register_showPassword.Checked ? '\0' : '*';
            txtConfirmPassword.PasswordChar = register_showPassword.Checked ? '\0' : '*';
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }
    }
}
