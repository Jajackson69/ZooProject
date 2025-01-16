using System;
using System.Data;
using System.Linq;
using System.Windows.Forms;
using Shared;
using BLL;
using Microsoft.VisualBasic;

namespace Zoo_Bazaar
{
    public partial class AddAnimalForm : Form
    {
        private readonly IAnimalService animalService;

        public AddAnimalForm(IAnimalService service)
        {
            InitializeComponent();
            animalService = service;
        }

        private void AddAnimal_Load(object sender, EventArgs e)
        {
            LoadAnimalCategories();
            LoadAnimals();
        }

        private void LoadAnimalCategories()
        {
            var animalCategories = animalService.GetAnimalCategoriesWithDetails();
            cbCategories.Items.Clear();
            cbCategories.Items.AddRange(animalCategories.Keys.ToArray());
            if (cbCategories.Items.Count > 0)
                cbCategories.SelectedIndex = 0;
        }

        private void cbCategories_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadSpeciesForSelectedCategory();
        }

        private void LoadSpeciesForSelectedCategory()
        {
            cbSpecies.Items.Clear();
            string selectedCategory = cbCategories.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(selectedCategory))
            {
                var speciesWithDetails = animalService.GetAnimalSpeciesWithDetails(selectedCategory);
                cbSpecies.Items.AddRange(speciesWithDetails.Keys.ToArray());
            }
        }

        private void cbSpecies_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateLocationAndDietForSelectedAnimal();
        }

        private void UpdateLocationAndDietForSelectedAnimal()
        {
            string selectedAnimal = cbSpecies.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(selectedAnimal))
            {
                var speciesWithDetails = animalService.GetAnimalSpeciesWithDetails(cbCategories.SelectedItem.ToString());
                if (speciesWithDetails.TryGetValue(selectedAnimal, out var details))
                {
                    cbLocation.SelectedItem = details.Location;
                    cbDiet.SelectedItem = details.Diet;
                }
            }
        }

        private void btnAddAnimal_Click(object sender, EventArgs e)
        {
            if (ValidateInputs(out Animal newAnimal))
            {
                try
                {
                    animalService.AddAnimal(newAnimal.Name, newAnimal.Species, newAnimal.Age, newAnimal.Gender,
                                            newAnimal.HealthStatus, newAnimal.Enclosure,
                                            newAnimal.DateOfBirth, newAnimal.Diet,
                                            newAnimal.EntryDate, newAnimal.ReasonForEntry);

                    MessageBox.Show("Animal added successfully!");
                    LoadAnimals();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private bool ValidateInputs(out Animal newAnimal, bool validateEntryReason = true)
        {
            newAnimal = null;

            string name = txbName.Text.Trim();
            string species = cbSpecies.SelectedItem?.ToString();
            string healthStatus = cbStatus.SelectedItem?.ToString();
            string location = cbLocation.SelectedItem?.ToString();
            string diet = cbDiet.SelectedItem?.ToString();
            DateTime dateOfBirth = dtpBirthday.Value;
            DateTime entryDate = dtpYearOfEntry.Value;
            int age = CalculateAge(dateOfBirth);
            string gender = comboBoxGender.SelectedItem?.ToString();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(species) ||
                string.IsNullOrEmpty(healthStatus) || string.IsNullOrEmpty(diet))
            {
                MessageBox.Show("Please fill in all required fields.");
                return false;
            }

            if (!name.All(char.IsLetter))
            {
                MessageBox.Show("Name should contain only alphabetic characters.");
                return false;
            }

            if (age < 0 || age > 200)
            {
                if (dateOfBirth == entryDate)
                {
                    MessageBox.Show("No errors");
                }
                MessageBox.Show("Please enter a valid date of birth.");
                return false;
            }

            // Here we allow entryDate == dateOfBirth, so we remove the check for equality
            if (entryDate < dateOfBirth)
            {
                MessageBox.Show("The entry date must be the same as or later than the date of birth.");
                return false;
            }

            string reasonForEntry = string.Empty;

            if (validateEntryReason)
            {
                reasonForEntry = Interaction.InputBox("Enter reason for animal's entry:", "Entry Reason", "Rescue, new arrival, etc.");

                if (string.IsNullOrEmpty(reasonForEntry))
                {
                    MessageBox.Show("Entry reason is required to add an animal.");
                    return false;
                }
            }

            newAnimal = new Animal(name, species, age, gender, healthStatus, location, dateOfBirth, diet, entryDate, reasonForEntry);
            return true;
        }



        private int CalculateAge(DateTime dateOfBirth)
        {
            DateTime today = DateTime.Today;
            int age = today.Year - dateOfBirth.Year;

            if (dateOfBirth > today.AddYears(-age)) age--;

            return age;
        }

        private void LoadAnimals()
        {
            DataTable animals = animalService.LoadAnimals();
            if (animals.Rows.Count > 0)
            {
                dataGridView1.DataSource = animals;
            }
            else
            {
                MessageBox.Show("No animals found.");
                dataGridView1.DataSource = null;
            }
        }

        private void LoadDeletedAnimals()
        {
            DataTable deletedanimals = animalService.LoadDeletedAnimals();
            if (deletedanimals.Rows.Count > 0)
            {
                dataGridView1.DataSource = deletedanimals;
            }
            else
            {
                MessageBox.Show("No animals found.");
                dataGridView1.DataSource = null;
            }
        }

        private void btnDeleteAnimal_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int animalId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                string deletionReason = Interaction.InputBox("Enter reason for deletion:", "Deletion Reason", "Transferred to another facility");

                if (!string.IsNullOrEmpty(deletionReason))
                {
                    try
                    {
                        animalService.DeleteAnimal(animalId, deletionReason);
                        MessageBox.Show("Animal deleted successfully!");
                        LoadAnimals();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
                else
                {
                    MessageBox.Show("Deletion reason is required.");
                }
            }
            else
            {
                MessageBox.Show("Please select an animal to delete.");
            }
        }

        private bool isShowingAnimals = true;

        private void button1_Click(object sender, EventArgs e)
        {
            if (isShowingAnimals)
            {
                LoadDeletedAnimals();
                label1.Text = "Currently Showing 'DeletedAnimals' list";
                button1.Text = "Switch to Animals";
                btnAddAnimal.Visible = false;
                btnDeleteAnimal.Visible = false;
            }
            else
            {
                label1.Text = "Currently Showing 'Animals' list";
                LoadAnimals();
                button1.Text = "Switch to Deleted Animals";
                btnAddAnimal.Visible = true;
                btnDeleteAnimal.Visible = true;
            }
            isShowingAnimals = !isShowingAnimals;
        }

        private void btnUpdateAnimal_Click(object sender, EventArgs e)
        {
            if (isShowingAnimals)
            { UpdateAnimal(); }
            else { UpdateDeletedAnimal(); }

        }
        private void UpdateAnimal()
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int animalId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                string currentLocation = dataGridView1.SelectedRows[0].Cells["Enclosure"].Value.ToString();
                string currentStatus = dataGridView1.SelectedRows[0].Cells["HealthStatus"].Value.ToString();

                UpdateAnimal updateForm = new UpdateAnimal(animalId, currentLocation, currentStatus);
                if (updateForm.ShowDialog() == DialogResult.OK)
                {
                    string newLocation = updateForm.NewLocation;
                    string newStatus = updateForm.NewStatus;
                    int employeeId = LoggedInUser.EmployeeId;
                    try
                    {
                        animalService.UpdateAnimal(animalId, newLocation, newStatus);
                        animalService.UpdateDeletedAnimal(animalId, newLocation, newStatus);
                        string updateInfo = $"Changed location from {currentLocation} to {newLocation}, status from {currentStatus} to {newStatus}";
                        animalService.LogUpdate(employeeId, "Animal", updateInfo);

                        MessageBox.Show("Animal updated successfully!");
                        LoadAnimals();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select an animal to update.");
            }
        }
        private void UpdateDeletedAnimal()
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int animalId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells[0].Value);
                string currentLocation = dataGridView1.SelectedRows[0].Cells["Enclosure"].Value.ToString();
                string currentStatus = dataGridView1.SelectedRows[0].Cells["HealthStatus"].Value.ToString();

                // Open UpdateAnimalForm with the selected animal info for deleted animals
                UpdateAnimal updateForm = new UpdateAnimal(animalId, currentLocation, currentStatus);
                if (updateForm.ShowDialog() == DialogResult.OK)
                {
                    string newLocation = updateForm.NewLocation;
                    string newStatus = updateForm.NewStatus;

                    // Get the logged-in user's ID from LoggedInUser
                    int employeeId = LoggedInUser.EmployeeId;

                    // Update deleted animal in the database
                    try
                    {
                        // Call the UpdateDeletedAnimal method to handle updates in the DeletedAnimals table
                        animalService.UpdateDeletedAnimal(animalId, newLocation, newStatus);

                        // Log this update in the Updates table
                        string updateInfo = $"Changed location from {currentLocation} to {newLocation}, status from {currentStatus} to {newStatus} (Deleted Animals)";
                        animalService.LogUpdate(employeeId, "Deleted Animal", updateInfo);

                        MessageBox.Show("Deleted animal updated successfully!");
                        LoadDeletedAnimals();  // Refresh the list of deleted animals
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("Please select a deleted animal to update.");
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                txbName.Text = row.Cells["Name"].Value.ToString();
                comboBoxGender.SelectedItem = row.Cells["Gender"].Value.ToString();
                cbStatus.SelectedItem = row.Cells["HealthStatus"].Value.ToString();
                cbLocation.SelectedItem = row.Cells["Enclosure"].Value.ToString();
                cbDiet.SelectedItem = row.Cells["Diet"].Value.ToString();

                string dateOfBirthString = row.Cells["DateOfBirth"].Value.ToString();
                try
                {
                    DateTime parsedDate = DateTime.ParseExact(dateOfBirthString, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    dtpBirthday.Value = parsedDate;
                }
                catch (FormatException)
                {
                    MessageBox.Show("Invalid date format. Ensure the date is in dd/MM/yyyy format.");
                }

                string entryDateString = row.Cells["EntryDate"].Value.ToString();
                try
                {
                    DateTime parsedEntryDate = DateTime.ParseExact(entryDateString, "dd/MM/yyyy", System.Globalization.CultureInfo.InvariantCulture);
                    dtpYearOfEntry.Value = parsedEntryDate;
                }
                catch (FormatException)
                {
                    MessageBox.Show("Invalid date format. Ensure the date is in dd/MM/yyyy format.");
                }
            }
        }

    }
}