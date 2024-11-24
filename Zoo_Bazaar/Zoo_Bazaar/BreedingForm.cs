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

        // Constructor with dependency injection
        public BreedingForm(IBreedingService BService)
        {
            InitializeComponent();
            breedingService = BService;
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
                    LoadChild(); // Refresh children list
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
    }
}
