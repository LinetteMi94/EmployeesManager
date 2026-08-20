using EmployeesManager.Models;
using System.ComponentModel;
using EmployeesManager.Data;

namespace EmployeesManager;

/// <summary>
/// Главное окно приложения для управления данными сотрудников.
/// </summary>
public partial class MainForm : Form
{
    //создаём список сотрудников
    private BindingList<Employee> _employees = new BindingList<Employee>();
    public MainForm()
    {
        InitializeComponent();
        //используем сохранённый список сотрудников для открытия формы
        using (var db = new EmployeeContext())
        {
            db.Database.EnsureCreated();
            var employees = db.Employees.ToList();
            foreach (var employee in employees)
            { 
                _employees.Add(employee);
            }
        }
        //присваиваем названия колонкам в таблице
        dataGridViewEmployees.DataSource = _employees;
        dataGridViewEmployees.Columns["FirstName"].HeaderText = "Имя";
        dataGridViewEmployees.Columns["MiddleName"].HeaderText = "Отчество";
        dataGridViewEmployees.Columns["LastName"].HeaderText = "Фамилия";
        dataGridViewEmployees.Columns["Address"].HeaderText = "Адрес проживания";
        dataGridViewEmployees.Columns["Department"].HeaderText = "Отдел";
        dataGridViewEmployees.Columns["About"].HeaderText = "О себе";
        dataGridViewEmployees.Columns["BirthDate"].HeaderText = "Дата рождения";
        dataGridViewEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
    }

    /// <summary>
    /// Открывает форму для добавления нового сотрудника.
    /// </summary>
    private void buttonAddEmployee_Click(object sender, EventArgs e)
    {
        EmployeeForm form = new EmployeeForm();
        if (form.ShowDialog() == DialogResult.OK)
        {
            var tempEmployee = form.Employee;
            using (var db = new EmployeeContext())
            {
                db.Employees.Add(tempEmployee);
                db.SaveChanges();
            }
            _employees.Add(tempEmployee);
        }
    }

    /// <summary>
    /// Открывает выбранного сотрудника для редактирования.
    /// </summary>
    private void buttonEditEmployee_Click(object sender, EventArgs e)
    {
        if (dataGridViewEmployees.SelectedRows.Count > 0)
        {
            Employee employee = (Employee)dataGridViewEmployees.SelectedRows[0].DataBoundItem;
            EmployeeForm form = new EmployeeForm(employee);
            if (form.ShowDialog() == DialogResult.OK)
            {
                using (var db = new EmployeeContext())
                {
                    db.Employees.Update(form.Employee);
                    db.SaveChanges();
                }
                dataGridViewEmployees.Refresh();
            }
        }
    }

    /// <summary>
    /// Обновляет список сотрудников и отображает актуальные данные.
    /// </summary>
    private void buttonDeleteEmployee_Click(object sender, EventArgs e)
    {
        if (dataGridViewEmployees.SelectedRows.Count > 0)
        {
            Employee employee = (Employee)dataGridViewEmployees.SelectedRows[0].DataBoundItem;
            //Всплывающее окно подтверждающее удаление
            DialogResult result = MessageBox.Show(
                $"Точно ли удалить сотрудника {employee.LastName} {employee.FirstName}?",
                "Подтверждение удаления",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                using (var db = new EmployeeContext())
                {
                    db.Employees.Remove(employee);
                    db.SaveChanges();
                }
                _employees.Remove(employee);
                dataGridViewEmployees.Refresh();
            }
        }
    }

    /// <summary>
    /// Открывает выбранного сотрудника для просмотра данных о нём.
    /// </summary>
    private void buttonViewEmployee_Click(object sender, EventArgs e)
    {
        if (dataGridViewEmployees.SelectedRows.Count > 0)
        {
            Employee employee = (Employee)dataGridViewEmployees.SelectedRows[0].DataBoundItem;
            EmployeeForm form = new EmployeeForm(employee, true);
            form.ShowDialog();
        }
    }

    /// <summary>
    /// Открывает форму «О приложении».
    /// </summary>
    private void linkLabelAbout_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        AboutForm form = new AboutForm();
        form.ShowDialog();
    }

    /// <summary>
    /// Настраивает внешний вид формы при её открытии.
    /// </summary>
    private void MainForm_Load(object sender, EventArgs e)
    {
        BackColor = Color.LightSeaGreen;
        buttonAddEmployee.BackColor = Color.LightSkyBlue;
        buttonViewEmployee.BackColor = Color.LightSkyBlue;
        buttonDeleteEmployee.BackColor = Color.LightSkyBlue;
        buttonEditEmployee.BackColor = Color.LightSkyBlue;
    }
}