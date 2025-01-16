using BLL;
using DAL;
using Shared;
using System;
using System.Data;
using System.Windows.Forms;

namespace Zoo_Bazaar
{
    public partial class BreedingForm : Form
    {
        private readonly IBreedingService breedingService;
        private readonly IAnimalService animalService;


        // Constructor with dependency injection
        public BreedingForm(IBreedingService BService, IAnimalService AService)
        {
            InitializeComponent();
            breedingService = BService;
            animalService = AService;
            LoadSpeciesToComboBox();
            LoadChild();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1) return;

            string selectedSpecies = comboBox1.SelectedValue.ToString();

            DataTable maleAnimals = breedingService.GetMaleAnimalsBySpecies(selectedSpecies);
            dataGridViewMale.DataSource = maleAnimals;

            DataTable femaleAnimals = breedingService.GetFemaleAnimalsBySpecies(selectedSpecies);
            dataGridViewFemale.DataSource = femaleAnimals;
        }

        private void LoadSpeciesToComboBox()
        {
            DataTable speciesData = breedingService.GetDistinctSpecies();
            comboBox1.DataSource = speciesData;
            comboBox1.DisplayMember = "Species";
            comboBox1.ValueMember = "Species";
            comboBox1.SelectedIndex = -1;
        }

        private void LoadChild()
        {
            DataTable children = breedingService.ShowChildren();
            dataGridViewChild.DataSource = children;
        }

        private void CreateChildFromParents()
        {
            if (dataGridViewMale.SelectedRows.Count == 0 || dataGridViewFemale.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select both a male and a female animal.");
                return;
            }

            DataGridViewRow maleRow = dataGridViewMale.SelectedRows[0];
            DataGridViewRow femaleRow = dataGridViewFemale.SelectedRows[0];

            int maleId = Convert.ToInt32(maleRow.Cells["AnimalID"].Value);
            int femaleId = Convert.ToInt32(femaleRow.Cells["AnimalID"].Value);
            string maleName = maleRow.Cells["Name"].Value.ToString();
            string femaleName = femaleRow.Cells["Name"].Value.ToString();
            string species = maleRow.Cells["Species"].Value.ToString();
            string enclosure = maleRow.Cells["Enclosure"].Value.ToString();
            string diet = maleRow.Cells["Diet"].Value.ToString();

            if (maleId == femaleId)
            {
                MessageBox.Show("The same animal cannot be both parents.");
                return;
            }

            BreedingChildForm breedingChildForm = new BreedingChildForm("", "", "");
            if (breedingChildForm.ShowDialog() == DialogResult.OK)
            {
                string childName = breedingChildForm.ChildName;
                string childGender = breedingChildForm.ChildGender;
                string childHealthStatus = breedingChildForm.ChildHealthStatus;

                try
                {
                    DateTime dateOfBirth = DateTime.Now;
                    DateTime entryDate = dateOfBirth;
                    string reasonForEntry = "Born here";
                    int age = 0;

                    int childId = breedingService.InsertNewAnimal(childName, species, age, childGender, childHealthStatus, enclosure, diet, dateOfBirth, entryDate, reasonForEntry);
                    breedingService.InsertParentChildRelationship(maleId, femaleId, maleName, femaleName, childId, childName);

                    MessageBox.Show($"New child {childName} created successfully.");
                    LoadChild();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Unexpected Error: {ex.Message}");
                }
            }
        }

        private void buttonBreed_Click(object sender, EventArgs e)
        {
            CreateChildFromParents();
        }

        private void buttonUnbreed_Click(object sender, EventArgs e)
        {
            if (dataGridViewChild.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a child from the list to unbreed.");
                return;
            }

            DataGridViewRow selectedChildRow = dataGridViewChild.SelectedRows[0];
            int childId = Convert.ToInt32(selectedChildRow.Cells["ChildID"].Value);
            string childName = selectedChildRow.Cells["ChildName"].Value.ToString();

            DialogResult confirmResult = MessageBox.Show(
                $"Are you sure you want to unbreed the child {childName}?",
                "Confirm Unbreed",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (confirmResult == DialogResult.Yes)
            {
                try
                {
                    // Call the service to delete the parent-child relationship
                    breedingService.DeleteParentChildRelationship(childId);

                    // Optionally delete the child from the Animals table
                    DialogResult deleteChildResult = MessageBox.Show(
                        $"Do you also want to delete the child {childName} from the system?",
                        "Delete Child",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question
                    );

                    if (deleteChildResult == DialogResult.Yes)
                    {
                        animalService.DeleteAnimal(childId, "Removed from breeding records");
                        MessageBox.Show($"Child {childName} and their parent relationship have been deleted successfully.");
                    }
                    else
                    {
                        MessageBox.Show($"Parent relationship for child {childName} has been deleted successfully.");
                    }

                    LoadChild(); // Refresh the list of children
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"An error occurred while unbreeding: {ex.Message}");
                }
            }
        }

    }
}
