using System;
using System.Windows.Forms;

namespace Zoo_Bazaar
{
    public partial class BreedingChildForm : Form
    {
        public string ChildName { get; private set; }
        public string ChildGender { get; private set; }
        public string ChildHealthStatus { get; private set; }

        // Constructor to initialize the form
        public BreedingChildForm(string initialName, string initialGender, string initialHealthStatus)
        {
            InitializeComponent();

            // Optionally pre-fill data if needed
            textBoxName.Text = initialName;
            comboBoxGender.SelectedItem = initialGender;
            comboBoxHealth.SelectedItem = initialHealthStatus;
        }

        // Event handler for saving the new animal's information
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate user input
            if (string.IsNullOrEmpty(textBoxName.Text) ||
                string.IsNullOrEmpty(comboBoxGender.Text) ||
                string.IsNullOrEmpty(comboBoxHealth.Text))
            {
                MessageBox.Show("Please fill out all fields.");
                return;
            }

            // Assign values from the form to the properties
            ChildName = textBoxName.Text;
            ChildGender = comboBoxGender.Text;
            ChildHealthStatus = comboBoxHealth.Text;

            // Close the form and return OK
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        // Event handler for cancel button
        private void btnCancel_Click(object sender, EventArgs e)
        {
            // Close the form without saving
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        // Event handler for validation button
        private void buttonValidate_Click(object sender, EventArgs e)
        {
            // Perform validation on input fields
            if (string.IsNullOrEmpty(textBoxName.Text))
            {
                MessageBox.Show("Child's name is required.");
                textBoxName.Focus();
                return;
            }

            if (comboBoxGender.SelectedIndex == -1)
            {
                MessageBox.Show("Please select the child's gender.");
                comboBoxGender.Focus();
                return;
            }

            if (comboBoxHealth.SelectedIndex == -1)
            {
                MessageBox.Show("Please select the child's health status.");
                comboBoxHealth.Focus();
                return;
            }

            // If validation is successful, assign the values to properties
            ChildName = textBoxName.Text;
            ChildGender = comboBoxGender.SelectedItem.ToString();
            ChildHealthStatus = comboBoxHealth.SelectedItem.ToString();

            // Optionally, display a confirmation message or take other action
            MessageBox.Show("Validation successful. Information passed.");

            // Optionally close the form or trigger other actions here
            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
