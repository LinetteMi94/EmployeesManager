using EmployeesManager.Models;

namespace EmployeesManager.Forms;

/// <summary>
/// Представляет форму для добавления, просмотра и редактирования данных сотрудника.
/// </summary>
public sealed partial class EmployeeForm : Form
{
    public Employee? Employee { get; }
    
    /// <summary>
    /// Создаёт форму для добавления нового сотрудника.
    /// </summary>
    public EmployeeForm()
    {
        InitializeComponent();
        Employee = new Employee();
    }
    
    /// <summary>
    /// Создаёт форму для редактирования выбранного сотрудника.
    /// </summary>
    /// <param name="employee">Сотрудник, данные которого необходимо изменить.</param>
    public EmployeeForm(Employee employee)
    {
        InitializeComponent();
        Employee = employee;
        LoadEmployeeData();
    }

    /// <summary>
    /// Создаёт форму для просмотра данных выбранного сотрудника без возможности редактирования.
    /// </summary>
    /// <param name="employee">Сотрудник, данные которого необходимо просмотреть.</param>
    /// <param name="readOnly">Указывает, должна ли форма работать в режиме только для чтения.</param>
    public EmployeeForm(Employee employee, bool readOnly)
    {
        InitializeComponent();
        Employee = employee;
        LoadEmployeeData();
        if (readOnly)
        {
            textBoxFirstName.ReadOnly = true;
            textBoxMiddleName.ReadOnly = true;
            textBoxLastName.ReadOnly = true;
            textBoxDepartment.ReadOnly = true;
            textBoxAddress.ReadOnly = true;
            richTextBoxAbout.ReadOnly = true;
            dateTimePickerBirthDate.Enabled = false;
        }
        buttonSave.Visible = false;
    }
    
    /// <summary>
    /// Сохраняет данные сотрудника.
    /// </summary>
    private void buttonSave_Click(object sender, EventArgs e)
    {
        Employee.LastName = textBoxLastName.Text;
        Employee.FirstName = textBoxFirstName.Text;
        Employee.MiddleName = textBoxMiddleName.Text;
        Employee.Address = textBoxAddress.Text;
        Employee.Department = textBoxDepartment.Text;
        Employee.About = richTextBoxAbout.Text;
        Employee.BirthDate = dateTimePickerBirthDate.Value;
        Employee.IsDeleted = false;
        DialogResult = DialogResult.OK;
        Close();
    }

    /// <summary>
    /// Закрывает форму без сохранения
    /// </summary>
    private void buttonClose_Click(object sender, EventArgs e)
    {
        Close();
    }
    
    /// <summary>
    /// Загружает данные выбранного сотрудника и отображает их на форме.
    /// </summary>
    private void LoadEmployeeData()
    {
        textBoxLastName.Text = Employee.LastName;
        textBoxFirstName.Text = Employee.FirstName;
        textBoxMiddleName.Text = Employee.MiddleName;
        textBoxAddress.Text = Employee.Address;
        textBoxDepartment.Text = Employee.Department;
        richTextBoxAbout.Text = Employee.About;
        dateTimePickerBirthDate.Value = Employee.BirthDate;
    }

    /// <summary>
    /// Настраивает внешний вид формы при её открытии.
    /// </summary>
    private void EmployeeForm_Load(object sender, EventArgs e)
    {
        BackColor = Color.LightSeaGreen;
        buttonClose.BackColor = Color.LightSkyBlue;
        buttonSave.BackColor = Color.LightSkyBlue;
    }
}