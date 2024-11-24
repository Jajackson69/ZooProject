using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Zoo_Bazaar
{
    public partial class UpdateAnimal : Form
    {
        private int animalId;
        public string NewLocation { get; private set; }
        public string NewStatus { get; private set; }
        public UpdateAnimal(int animalId, string currentLocation, string currentStatus)
        {
            InitializeComponent();
            this.animalId = animalId;

            // Initialize combo boxes with current values
            cbLocation.SelectedItem = currentLocation;
            cbStatus.SelectedItem = currentStatus;
        }

        private void UpdateAnimal_Load(object sender, EventArgs e)
        {

        }

        private void Update_Click(object sender, EventArgs e)
        {
            NewLocation = cbLocation.SelectedItem?.ToString();
            NewStatus = cbStatus.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(NewLocation) || string.IsNullOrEmpty(NewStatus))
            {
                MessageBox.Show("Location and status are required.");
                return;
            }

            // Close the form with OK dialog result
            DialogResult = DialogResult.OK;
            Close();
        
        }
    }
}
