using System;
using System.Windows.Forms;

namespace Zoo_Bazaar
{
    public partial class BreedingChildForm : Form
    {
        public string ChildName { get; private set; }
        public string ChildGender { get; private set; }
        public string ChildHealthStatus { get; private set; }

        public BreedingChildForm(string initialName, string initialGender, string initialHealthStatus)
        {
            InitializeComponent();
            textBoxName.Text = initialName;
            comboBoxGender.SelectedItem = initialGender;
            comboBoxHealth.SelectedItem = initialHealthStatus;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxName.Text) ||
                string.IsNullOrEmpty(comboBoxGender.Text) ||
                string.IsNullOrEmpty(comboBoxHealth.Text))
            {
                MessageBox.Show("Please fill out all fields.");
                return;
            }

            ChildName = textBoxName.Text;
            ChildGender = comboBoxGender.Text;
            ChildHealthStatus = comboBoxHealth.Text;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void buttonValidate_Click(object sender, EventArgs e)
        {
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

            ChildName = textBoxName.Text;
            ChildGender = comboBoxGender.SelectedItem.ToString();
            ChildHealthStatus = comboBoxHealth.SelectedItem.ToString();

            MessageBox.Show("Validation successful. Information passed.");

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
    }
}
