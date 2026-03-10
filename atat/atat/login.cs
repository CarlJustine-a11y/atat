using System.CodeDom;

namespace atat
{
    public partial class login : Form
    {
        public login()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtuser.Text.Trim();
            string password = txtpass.Text.Trim();

            DBConnect db = new DBConnect();

            try
            {
                db.Open();
                string query = "SELECT COUNT (*) FROM act where username=@usernameValue and password=@passwordValue";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);

                cmd.Parameters.AddWithValue("@usernameValue", username);
                cmd.Parameters.AddWithValue("@passwordValue", password);

                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count == 0)
                {
                    MessageBox.Show("Wrong Username or password");
                }
                else
                {

                    MessageBox.Show("Login Successfully");
                    new dashboard().Show();
                    this.Hide();
                }
            }
            catch
            {
                MessageBox.Show("something went wrong!");
            }
            finally { db.Close(); }

               




        }
        }
    }
