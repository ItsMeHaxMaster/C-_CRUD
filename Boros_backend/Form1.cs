using System.Net.Http;
using System.ComponentModel;
using Boros_backend.Models;
using System.Text;

namespace Boros_backend
{
    public partial class Form1 : Form
    {
        string api = Properties.Settings.Default.api_key;
        HttpClient client = new HttpClient();
        BindingList<Women> womens = new BindingList<Women>();

        public Form1()
        {
            InitializeComponent();
            listBox_womens.SelectedIndexChanged += listBox_womens_SelectedIndexChanged;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            getAllData();
        }
        private void listBox_womens_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox_womens.SelectedItem is Women selectedWomen)
            {
                textBox_id.Text = selectedWomen.Id.ToString();
                textBox_name.Text = selectedWomen.Name;
                checkBox_single.Checked = selectedWomen.Single;
                if(checkBox_single.Checked ) {
                    checkBox_single.Text = "Yes";
                } else {
                    checkBox_single.Text = "No";
                }
                textBox_location.Text = selectedWomen.Location;
                textBox_phone.Text = selectedWomen.Phone;
                pictureBox_women.ImageLocation = selectedWomen.imgUrl;
            }
        }
        private async void createBtn_Click(object sender, EventArgs e)
        {
            Women newWomen = new Women
            {
                Name = textBox_name.Text,
                Location = textBox_location.Text,
                Phone = textBox_phone.Text,
                Single = checkBox_single.Checked
            };

            //Data validation
            if (string.IsNullOrWhiteSpace(newWomen.Name) ||
                string.IsNullOrWhiteSpace(newWomen.Location) ||
                string.IsNullOrWhiteSpace(newWomen.Phone))
            {
                MessageBox.Show("Incorrect inputs.");
                return;
            }

            //POST request to API
            try
            {
                long womenId = await insertWomen(newWomen);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during data creation: " + ex.Message);
            } 
        }

        private async void updateBtn_Click(object sender, EventArgs e)
        {
            Women updatedWomen = new Women
            {
                Name = textBox_name.Text,
                Location = textBox_location.Text,
                Phone = textBox_phone.Text,
                Single = checkBox_single.Checked
            };

            //Data validation
            if (string.IsNullOrWhiteSpace(updatedWomen.Name) ||
                string.IsNullOrWhiteSpace(updatedWomen.Location) ||
                string.IsNullOrWhiteSpace(updatedWomen.Phone))
            {
                MessageBox.Show("Incorrect inputs.");
                return;
            }

            try
            {
                long womenId = long.Parse(textBox_id.Text);
                await updateWomen(womenId, updatedWomen);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during data update: " + ex.Message);
            }
        }


        private async void deleteBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox_id.Text))
            {
                MessageBox.Show("Please select a woman to delete.");
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete {textBox_name.Text}?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    long womenId = long.Parse(textBox_id.Text);
                    await deleteWomen(womenId);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error during data deletion: " + ex.Message);
                }
            }
        }

        async Task getAllData()
        {
            try
            {
                var response = await client.GetAsync(api);
                response.EnsureSuccessStatusCode();

                womens.Clear();
                string jsonContent = await response.Content.ReadAsStringAsync();
                var data = Women.FromJson(jsonContent);
                foreach (Women w in data)
                {
                    womens.Add(w);
                }

                listBox_womens.DataSource = womens;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during data retrieval: " + ex.Message);
            }
        }

        private async Task<long> insertWomen(Women newWomen)
        {
            long newId = -1;

            try
            {
                var jsonContent = System.Text.Json.JsonSerializer.Serialize(newWomen);
                var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await client.PostAsync(api, httpContent);
                response.EnsureSuccessStatusCode();
                string responseContent = await response.Content.ReadAsStringAsync();
                var createdWomen = System.Text.Json.JsonSerializer.Deserialize<Women>(responseContent);
                if(createdWomen != null)
                {
                    newId = createdWomen.Id;
                    womens.Add(createdWomen);
                }   
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during data insertion: " + ex.Message);
            }

            MessageBox.Show("Created successfuly!");
            return newId;
        }

        private async Task updateWomen(long womenId, Women updatedWomen)
        {
            try
            {
                var jsonContent = System.Text.Json.JsonSerializer.Serialize(updatedWomen);
                var httpContent = new StringContent(jsonContent, Encoding.UTF8, "application/json");
                var response = await client.PutAsync($"{api}/{womenId}", httpContent);
                response.EnsureSuccessStatusCode();

                var existingWomen = womens.FirstOrDefault(w => w.Id == womenId);
                if (existingWomen != null)
                {
                    existingWomen.Name = updatedWomen.Name;
                    existingWomen.Location = updatedWomen.Location;
                    existingWomen.Phone = updatedWomen.Phone;
                    existingWomen.Single = updatedWomen.Single;
                    
                    listBox_womens.DataSource = null;
                    listBox_womens.DataSource = womens;
                }

                MessageBox.Show("Updated successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during data update: " + ex.Message);
                throw;
            }
        }

        private async Task deleteWomen(long womenId)
        {
            try
            {
                var response = await client.DeleteAsync($"{api}/{womenId}");
                response.EnsureSuccessStatusCode();

                var womenToRemove = womens.FirstOrDefault(w => w.Id == womenId);
                if (womenToRemove != null)
                {
                    womens.Remove(womenToRemove);
                }

                textBox_id.Clear();
                textBox_name.Clear();
                textBox_phone.Clear();
                textBox_location.Clear();
                checkBox_single.Checked = false;
                pictureBox_women.Image = null;

                MessageBox.Show("Deleted successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during data deletion: " + ex.Message);
                throw;
            }
        }
    }
}
