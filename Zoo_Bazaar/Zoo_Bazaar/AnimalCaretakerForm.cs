using System;
using Shared;
using System.Data;
using System.Windows.Forms;
using BLL;

namespace Zoo_Bazaar
{
    public partial class AnimalCaretakerForm : Form
    {
        private readonly IAnimalService animalService;
        private readonly ICaretakerService caretakerService;

        public AnimalCaretakerForm(IAnimalService Aservice, ICaretakerService Cservice)
        {
            InitializeComponent();
            animalService = Aservice;
            caretakerService = Cservice;
        }

        private void AnimalCaretakerForm_Load(object sender, EventArgs e)
        {
            LoadEmployees();
            LoadAnimals();
            LoadAnimalCaretakersRelation();
        }

        private void LoadAnimalCaretakersRelation()
        {
            DataTable caretakersrelation = caretakerService.LoadAnimalCaretakersRelation();
            if (caretakersrelation.Rows.Count > 0)
            {
                dataGridViewAnimalCaretakersRelation.DataSource = caretakersrelation;
            }
            else
            {
                MessageBox.Show("No Caretakers relation found with any animal.");
                dataGridViewAnimalCaretakersRelation.DataSource = null;
            }
        }

        private void LoadDeletedAnimalCaretakersRelation()
        {
            DataTable deletedcaretakersrelation = caretakerService.LoadDeletedAnimalCaretakersRelation();
            if (deletedcaretakersrelation.Rows.Count > 0)
            {
                dataGridViewAnimalCaretakersRelation.DataSource = deletedcaretakersrelation;
            }
            else
            {
                MessageBox.Show("No Deleted Caretakers relation found with any animal.");
                dataGridViewAnimalCaretakersRelation.DataSource = null;
            }
        }
        private void LoadEmployees()
        {
            DataTable employees = caretakerService.LoadCaretakers();

            if (employees.Rows.Count > 0)
            {
                dataGridViewCaretakers.DataSource = employees;
            }
            else
            {
                MessageBox.Show("No Caretakers found.");
                dataGridViewCaretakers.DataSource = null;
            }
        }

        private void LoadAnimals()
        {
            DataTable animals = animalService.LoadAnimals();
            if (animals.Rows.Count > 0)
            {
                dataGridViewAnimals.DataSource = animals;
            }
            else
            {
                MessageBox.Show("No animals found.");
                dataGridViewAnimals.DataSource = null;
            }
        }

        private void BtnAddCaretaker_Click(object sender, EventArgs e)
        {

            if (dataGridViewCaretakers.SelectedRows.Count > 0 && dataGridViewAnimals.SelectedRows.Count > 0)
            {

                int animalId = Convert.ToInt32(dataGridViewAnimals.SelectedRows[0].Cells["AnimalID"].Value);
                int caretakerId = Convert.ToInt32(dataGridViewCaretakers.SelectedRows[0].Cells["EmployeeID"].Value);
                DateTime assignedDate = DateTime.Now;
                caretakerService.AssignAnimal(animalId, caretakerId);
                MessageBox.Show("Caretaker assigned to the animal successfully!");
                // refresh
                LoadEmployees();
                LoadAnimals();
            }
            else
            {
                MessageBox.Show("Please select both an animal and a caretaker.");
            }
        }

        private void BtnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            // Check if a row is selected in the DataGridView
            if (dataGridViewAnimalCaretakersRelation.SelectedRows.Count > 0)
            {
                // Get the selected AnimalID and CaretakerID from the DataGridView
                int animalId = Convert.ToInt32(dataGridViewAnimalCaretakersRelation.SelectedRows[0].Cells["AnimalID"].Value);
                int caretakerId = Convert.ToInt32(dataGridViewAnimalCaretakersRelation.SelectedRows[0].Cells["CaretakerID"].Value);

                // Prompt the user for a reason for deletion
                string deletionReason = Microsoft.VisualBasic.Interaction.InputBox(
                    "Please provide a reason for deleting this animal-caretaker relationship:",
                    "Reason for Deletion",
                    "No longer needed"
                );

                // Ensure the user entered a valid reason
                if (!string.IsNullOrWhiteSpace(deletionReason))
                {
                    try
                    {
                        // Call the service to delete the relationship
                        caretakerService.DeleteAnimalCaretakerRelation(animalId, caretakerId, deletionReason);
                        MessageBox.Show("Animal-Caretaker relationship successfully deleted!");

                        // Refresh the data in the DataGridView
                        LoadAnimalCaretakersRelation();
                    }
                    catch (Exception ex)
                    {
                        // Handle any exceptions that occur during the deletion
                        MessageBox.Show("An error occurred while deleting the relationship: " + ex.Message);
                    }
                }
                else
                {
                    // Notify the user that a reason is required
                    MessageBox.Show("Deletion canceled. A reason is required.");
                }
            }
            else
            {
                // Notify the user to select a row before deleting
                MessageBox.Show("Please select an animal-caretaker relationship to delete.");
            }
        }
        private bool isShowingAnimals = true;
        private void buttonSwitch_Click(object sender, EventArgs e)
        {
            if (isShowingAnimals)
            {
                LoadDeletedAnimalCaretakersRelation();
                buttonSwitch.Text = "Switch to Deleted Relations";
            }
            else
            {
                LoadAnimalCaretakersRelation();
                buttonSwitch.Text = "Switch to Deleted Animals";
            }
            isShowingAnimals = !isShowingAnimals;
        }
    }
}
