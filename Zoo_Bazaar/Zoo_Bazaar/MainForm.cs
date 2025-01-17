using BLL;
using DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace Zoo_Bazaar
{
    public partial class MainPage : Form
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;


        [DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);
        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();
        public MainPage()
        {
            InitializeComponent();
            MainPanel.Height = BtnEmployees.Height;
            MainPanel.Top = BtnEmployees.Top;
            MainPanel.Left = BtnEmployees.Left;
            BtnEmployees.BackColor = Color.FromArgb(46, 51, 73);
            this.MouseDown += new MouseEventHandler(MainPage_MouseDown);

            // Load dashboard totals
            LoadDashboardTotals();
        }
        public void loadform(object Form)
        {
            if (this.MainPanel.Controls.Count > 0)
                this.MainPanel.Controls.RemoveAt(0);
            Form f = Form as Form;
            f.TopLevel = false;
            f.Dock = DockStyle.Fill;
            this.MainPanel.Controls.Add(f);
            this.MainPanel.Tag = f;
            f.Show();
        }
        private void BtnEmployees_Click(object sender, EventArgs e)
        {
            ButtonManager buttonDesigner = new ButtonManager();
            buttonDesigner.myHomePage = this;
            IEmployeeRepository employeeRepository = new EmployeeRepository();
            IEmployeeService employeeService = new EmployeeService(employeeRepository);
            buttonDesigner.ButtonDesign(new AddEmployeeForm(employeeService), PnlNav, BtnEmployees);

        }

        private void BtnAnimals_Click(object sender, EventArgs e)
        {
            ButtonManager buttonDesigner = new ButtonManager();
            buttonDesigner.myHomePage = this;
            IAnimalRepository animalRepository = new AnimalRepository();
            ICategoryRepository categoryRepository = new CategoryRepository();
            IAnimalService animalService = new AnimalService(animalRepository, categoryRepository);
            buttonDesigner.ButtonDesign(new AddAnimalForm(animalService), PnlNav, BtnAnimals);

        }


        private void CloseApp_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void MinimizeBtn_Click(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Minimized;
        }

        private void BtnMaximize_Click(object sender, EventArgs e)
        {
            if (this.WindowState == FormWindowState.Maximized)
            {

                this.WindowState = FormWindowState.Normal;
            }
            else
            {

                this.WindowState = FormWindowState.Maximized;
            }
        }

        private void MainPage_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }

        private void BtnContract_Click(object sender, EventArgs e)
        {
            ButtonManager buttonDesigner = new ButtonManager();
            buttonDesigner.myHomePage = this;
            IEmployeeRepository employeeRepository = new EmployeeRepository();
            IEmployeeService employeeService = new EmployeeService(employeeRepository);
            IContractRepository contractRepository = new ContractRepository();
            IContractService contractService = new ContractService(contractRepository);
            buttonDesigner.ButtonDesign(new Salary(employeeService, contractService), PnlNav, BtnEmployees);

        }

        private void BtnAssigne_Click(object sender, EventArgs e)
        {
            ButtonManager buttonDesigner = new ButtonManager();
            buttonDesigner.myHomePage = this;
            ICaretakerRepository caretakerRepository = new CaretakerRepository();
            ICaretakerService caretakerService = new CaretakerService(caretakerRepository);
            IAnimalRepository animalRepository = new AnimalRepository();
            ICategoryRepository categoryRepository = new CategoryRepository();
            IAnimalService animalService = new AnimalService(animalRepository, categoryRepository);
            buttonDesigner.ButtonDesign(new AnimalCaretakerForm(animalService, caretakerService), PnlNav, BtnAssigne);
        }

        private void guna2ButtonTimeTable_Click(object sender, EventArgs e)
        {
            ButtonManager buttonDesigner = new ButtonManager();
            buttonDesigner.myHomePage = this;
            IScheduleRepository scheduleRepository = new ScheduleRepository();
            IScheduleService scheduleService = new ScheduleService(scheduleRepository);
            buttonDesigner.ButtonDesign(new TimeTableForm(scheduleService), PnlNav, BtnAssigne);
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            ButtonManager buttonDesigner = new ButtonManager();
            buttonDesigner.myHomePage = this;
            IBreedingRepository breedingRepository = new BreedingRepository();
            IBreedingService breedingService = new BreedingService(breedingRepository);
            IAnimalRepository animalRepository = new AnimalRepository();
            ICategoryRepository categoryRepository = new CategoryRepository();
            IAnimalService animalService = new AnimalService(animalRepository, categoryRepository);
            buttonDesigner.ButtonDesign(new BreedingForm(breedingService, animalService), PnlNav, BtnAssigne);
        }

        private void buttonTickets_Click(object sender, EventArgs e)
        {
            ButtonManager buttonDesigner = new ButtonManager();
            buttonDesigner.myHomePage = this;

            ITicketRepository ticketRepository = new TicketRepository();
            ITicketService ticketService = new TicketService(ticketRepository);

            TicketsForm ticketsForm = new TicketsForm(ticketService);
            buttonDesigner.ButtonDesign(ticketsForm, PnlNav, buttonTickets);
        }


        private void LoadDashboardTotals()
        {
            IEmployeeRepository employeeRepository = new EmployeeRepository();
            IEmployeeService employeeService = new EmployeeService(employeeRepository);
            IAnimalRepository animalRepository = new AnimalRepository();
            IAnimalService animalService = new AnimalService(animalRepository, new CategoryRepository());

            int totalEmployees = employeeService.GetTotalEmployees();
            int totalAnimals = animalService.GetTotalAnimals();

            labelCurrentEmployees.Text =  $"{totalEmployees}";
            labelCurrentAnimals.Text = $" {totalAnimals}";
        }


        private void labelCurrentEmployees_Click_1(object sender, EventArgs e)
        {

        }

        private void labelCurrentAnimals_Click(object sender, EventArgs e)
        {

        }
    }
}
