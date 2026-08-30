namespace EmployeesManager.Forms;

/// <summary>
/// Представляет форму с информацией о приложении.
/// </summary>
public partial class AboutForm : Form
{
    public AboutForm()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Настраивает внешний вид формы при её открытии.
    /// </summary>
    private void AboutForm_Load(object sender, EventArgs e)
    {
        BackColor = Color.LightSeaGreen;
    }
}