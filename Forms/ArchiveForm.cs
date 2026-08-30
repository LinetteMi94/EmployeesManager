using EmployeesManager.Models;
using System.ComponentModel;
using EmployeesManager.Data;

namespace EmployeesManager.Forms;

/// <summary>
/// Главное окно приложения для управления данными удалённых сотрудников.
/// </summary>
public partial class ArchiveForm : Form
{
    private int _sortColumn = -1;
    private bool _ascending;
    
    private readonly BindingList<Employee> _employees;
    
    public ArchiveForm(BindingList<Employee> employees)
    {
        InitializeComponent();
        _employees = employees;
        dataGridViewDeletedEmployees.DataSource = _employees.Where(x => x.IsDeleted).ToList();
        dataGridViewDeletedEmployees.Columns["FirstName"]!.HeaderText = "Имя";
        dataGridViewDeletedEmployees.Columns["MiddleName"]!.HeaderText = "Отчество";
        dataGridViewDeletedEmployees.Columns["LastName"]!.HeaderText = "Фамилия";
        dataGridViewDeletedEmployees.Columns["Address"]!.HeaderText = "Адрес проживания";
        dataGridViewDeletedEmployees.Columns["Department"]!.HeaderText = "Отдел";
        dataGridViewDeletedEmployees.Columns["About"]!.HeaderText = "О себе";
        dataGridViewDeletedEmployees.Columns["BirthDate"]!.HeaderText = "Дата рождения";
        dataGridViewDeletedEmployees.Columns["IsDeleted"]!.Visible = false;
        dataGridViewDeletedEmployees.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        dataGridViewDeletedEmployees.Cursor = Cursors.Hand;
        dataGridViewDeletedEmployees.SelectionMode =  DataGridViewSelectionMode.FullRowSelect;
        dataGridViewDeletedEmployees.MultiSelect = false;
    }

    /// <summary>
    /// Обработчик кнопки "Просмотр данных"
    /// </summary>
    private void buttonViewEmployee_Click(object sender, EventArgs e)
    {
        OpenSelectedEmployee();
    }

    /// <summary>
    /// Настраивает внешний вид формы при её открытии.
    /// </summary>
    private void ArchiveForm_Load(object sender, EventArgs e)
    {
        BackColor = Color.LightSeaGreen;
        buttonRestoreEmployee.BackColor = Color.LightSkyBlue;
        buttonViewEmployee.BackColor = Color.LightSkyBlue;
    }

    // Обрабатывает двойной клик по ячейке таблицы.
    private void dataGridViewEmployees_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
    {
        OpenSelectedEmployee();
    }
    
    /// <summary>
    /// Открывает карточку выбранного сотрудника
    /// </summary>
    private void OpenSelectedEmployee()
    {
        if (dataGridViewDeletedEmployees.CurrentRow != null)
        {
            Employee employee = (Employee)dataGridViewDeletedEmployees.SelectedRows[0].DataBoundItem;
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
        var employees =  _employees.Where(x => x.IsDeleted).ToList();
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
        dataGridViewDeletedEmployees.DataSource = employees;
    }

    
    /// <summary>
    /// Восстанавливает выбранного сотрудника
    /// </summary>
    private void buttonRestoreEmployee_Click(object sender, EventArgs e)
    {
        if (dataGridViewDeletedEmployees.SelectedRows.Count > 0)
        {
            Employee employee = (Employee)dataGridViewDeletedEmployees.SelectedRows[0].DataBoundItem;
            DialogResult result = MessageBox.Show(
                $"Точно ли восстановить сотрудника {employee.LastName} {employee.FirstName}?",
                "Подтверждение восстановление",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);
            if (result == DialogResult.Yes)
            {
                using (var db = new EmployeeContext())
                {
                    var employeeFromDb = db.Employees.Find(employee.Id);
                    if (employeeFromDb != null)
                    {
                        employeeFromDb.IsDeleted = false;
                        employee.IsDeleted = false;
                        db.SaveChanges();
                    }
                }
                LoadEmployees();
            }
        }
    }
    
    /// <summary>
    /// Загружает список сотрудников из базы данных и отображает в таблице только тех сотрудников,
    /// которые были удалены.
    /// </summary>
    private void LoadEmployees()
    {
        using var db = new EmployeeContext();
        var employees = db.Employees
            .Where(e => e.IsDeleted)
            .ToList();
        dataGridViewDeletedEmployees.DataSource = employees;
    }
}