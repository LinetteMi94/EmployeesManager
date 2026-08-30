using EmployeesManager.Models;
using System.ComponentModel;
using System.DirectoryServices.ActiveDirectory;
using EmployeesManager.Data;

namespace EmployeesManager.Forms;

/// <summary>
/// Главное окно приложения для управления данными сотрудников.
/// </summary>
public partial class MainForm : Form
{
    private int _sortColumn = -1;
    private bool _ascending;
    
    //создаём список сотрудников
    private BindingList<Employee> _employees = new ();
    public MainForm()
    {
        InitializeComponent();
        OpenForm();
        
        //присваиваем названия колонкам в таблице
        dataGridViewEmployees.DataSource = _employees.Where(x => !x.IsDeleted).ToList();
        dataGridViewEmployees.Columns["FirstName"]!.HeaderText = "Имя";
        dataGridViewEmployees.Columns["MiddleName"]!.HeaderText = "Отчество";
        dataGridViewEmployees.Columns["LastName"]!.HeaderText = "Фамилия";
        dataGridViewEmployees.Columns["Address"]!.HeaderText = "Адрес проживания";
        dataGridViewEmployees.Columns["Department"]!.HeaderText = "Отдел";
        dataGridViewEmployees.Columns["About"]!.HeaderText = "О себе";
        dataGridViewEmployees.Columns["BirthDate"]!.HeaderText = "Дата рождения";
        dataGridViewEmployees.Columns["IsDeleted"]!.Visible = false;
        dataGridViewEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        dataGridViewEmployees.Cursor = Cursors.Hand;
        dataGridViewEmployees.SelectionMode =  DataGridViewSelectionMode.FullRowSelect;
        dataGridViewEmployees.MultiSelect = false;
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
                _employees.Add(tempEmployee!);
                db.Employees.Add(tempEmployee!);
                db.SaveChanges();
            }
            LoadEmployees();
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
    /// Удаляет выбранного сотрудника и отображает актуальные данные.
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
                    var employeeFromDb = db.Employees.Find(employee.Id);
                    if (employeeFromDb != null)
                    {
                        employeeFromDb.IsDeleted = true;
                        employee.IsDeleted = true;
                        db.SaveChanges();
                    }
                }
                LoadEmployees();
            }
        }
    }
    
    /// <summary>
    /// Загружает список сотрудников из BindingList и отображает в таблице только тех сотрудников,
    /// которые не были помечены как удалённые.
    /// </summary>
    private void LoadEmployees()
    {
        var employees =  _employees
            .Where(e => !e.IsDeleted)
            .ToList();
        dataGridViewEmployees.DataSource = employees;
    }

    /// <summary>
    /// Обработчик кнопки "Просмотр данных"
    /// </summary>
    private void buttonViewEmployee_Click(object sender, EventArgs e)
    {
        OpenSelectedEmployee();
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
        buttonArchive.BackColor = Color.LightSkyBlue;
    }

    // Обрабатывает двойной клик по ячейке таблицы.
    private void dataGridViewEmployees_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        OpenSelectedEmployee();
    }
    
    
    // Открывает карточку выбранного сотрудника
    private void OpenSelectedEmployee()
    {
        if (dataGridViewEmployees.CurrentRow != null)
        {
            Employee employee = (Employee)dataGridViewEmployees.SelectedRows[0].DataBoundItem;
            EmployeeForm form = new EmployeeForm(employee, true);
            form.ShowDialog();
        }
    }

    /// <summary>
    /// Сортирует сотрудников при нажатии на заголовок колонки
    /// </summary>
    private void dataGridViewEmployees_ColumnHeaderMouseClick(object sender, DataGridViewCellMouseEventArgs e)
    {
        if (_sortColumn == e.ColumnIndex)
        {
            _ascending = !_ascending;
        }
        else
        {
            _sortColumn = e.ColumnIndex;
            _ascending = true;
        }
        var employees =  _employees.Where(x => !x.IsDeleted).ToList();
        switch (e.ColumnIndex)
        {
            case 1:
                employees = _ascending ? employees.OrderBy(x => x.LastName).ToList() 
                    : employees.OrderByDescending(x => x.LastName).ToList();
                break;
            case 2:
                employees = _ascending ? employees.OrderBy(x => x.FirstName).ToList() 
                    : employees.OrderByDescending(x => x.FirstName).ToList();
                break;
            case 3:
                employees = _ascending ? employees.OrderBy(x => x.MiddleName).ToList() 
                    : employees.OrderByDescending(x => x.MiddleName).ToList();
                break;
            case 4:
                employees = _ascending ? employees.OrderBy(x => x.BirthDate).ToList() 
                    : employees.OrderByDescending(x => x.BirthDate).ToList();
                break;
            case 6:
                employees = _ascending ? employees.OrderBy(x => x.Department).ToList() 
                    : employees.OrderByDescending(x => x.Department).ToList();
                break;
        }
        dataGridViewEmployees.DataSource = employees;
    }
    
    //используем сохранённый список сотрудников для открытия формы
    private void OpenForm()
    {
        using var db = new EmployeeContext();
        db.Database.EnsureCreated();
        var employees = db.Employees.ToList();
        foreach (var employee in employees)
        { 
            _employees.Add(employee);
        }
    }
        

    
    /// <summary>
    /// Открывает форму со списком удалённых сотрудников.
    /// </summary>
    private void buttonArchive_Click(object sender, EventArgs e)
    {
        ArchiveForm form = new ArchiveForm(_employees);
        form.ShowDialog();
        LoadEmployees();
    } 
}