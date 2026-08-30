namespace EmployeesManager.Forms;

partial class ArchiveForm
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }

        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
        System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
        dataGridViewDeletedEmployees = new System.Windows.Forms.DataGridView();
        buttonViewEmployee = new System.Windows.Forms.Button();
        linkLabelAbout = new System.Windows.Forms.LinkLabel();
        label1 = new System.Windows.Forms.Label();
        buttonRestoreEmployee = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)dataGridViewDeletedEmployees).BeginInit();
        SuspendLayout();
        // 
        // dataGridViewDeletedEmployees
        // 
        dataGridViewDeletedEmployees.AllowUserToAddRows = false;
        dataGridViewDeletedEmployees.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dataGridViewDeletedEmployees.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dataGridViewDeletedEmployees.ColumnHeadersHeight = 29;
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dataGridViewDeletedEmployees.DefaultCellStyle = dataGridViewCellStyle2;
        dataGridViewDeletedEmployees.Location = new System.Drawing.Point(24, 165);
        dataGridViewDeletedEmployees.Name = "dataGridViewDeletedEmployees";
        dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dataGridViewDeletedEmployees.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
        dataGridViewDeletedEmployees.RowHeadersWidth = 51;
        dataGridViewDeletedEmployees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dataGridViewDeletedEmployees.Size = new System.Drawing.Size(1016, 273);
        dataGridViewDeletedEmployees.TabIndex = 1;
        dataGridViewDeletedEmployees.CellDoubleClick += dataGridViewEmployees_CellDoubleClick;
        dataGridViewDeletedEmployees.ColumnHeaderMouseClick += dataGridViewEmployees_ColumnHeaderMouseClick;
        // 
        // buttonViewEmployee
        // 
        buttonViewEmployee.Location = new System.Drawing.Point(24, 96);
        buttonViewEmployee.Name = "buttonViewEmployee";
        buttonViewEmployee.Size = new System.Drawing.Size(169, 52);
        buttonViewEmployee.TabIndex = 4;
        buttonViewEmployee.Text = "Просмотр данных";
        buttonViewEmployee.UseVisualStyleBackColor = true;
        buttonViewEmployee.Click += buttonViewEmployee_Click;
        // 
        // linkLabelAbout
        // 
        linkLabelAbout.LinkColor = System.Drawing.Color.DarkSlateBlue;
        linkLabelAbout.Location = new System.Drawing.Point(923, 130);
        linkLabelAbout.Name = "linkLabelAbout";
        linkLabelAbout.Size = new System.Drawing.Size(129, 32);
        linkLabelAbout.TabIndex = 5;
        linkLabelAbout.TabStop = true;
        linkLabelAbout.Text = "О программе...";
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI Semibold", 16.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        label1.Location = new System.Drawing.Point(24, 27);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(683, 66);
        label1.TabIndex = 6;
        label1.Text = "Кадровый менеджер";
        // 
        // buttonRestoreEmployee
        // 
        buttonRestoreEmployee.Location = new System.Drawing.Point(199, 96);
        buttonRestoreEmployee.Name = "buttonRestoreEmployee";
        buttonRestoreEmployee.Size = new System.Drawing.Size(169, 52);
        buttonRestoreEmployee.TabIndex = 7;
        buttonRestoreEmployee.Text = "Восстановить сотрудника";
        buttonRestoreEmployee.UseVisualStyleBackColor = true;
        buttonRestoreEmployee.Click += buttonRestoreEmployee_Click;
        // 
        // ArchiveForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1064, 450);
        Controls.Add(buttonRestoreEmployee);
        Controls.Add(label1);
        Controls.Add(linkLabelAbout);
        Controls.Add(buttonViewEmployee);
        Controls.Add(dataGridViewDeletedEmployees);
        Text = "Список удалённых сотрудников";
        Load += ArchiveForm_Load;
        ((System.ComponentModel.ISupportInitialize)dataGridViewDeletedEmployees).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button buttonRestoreEmployee;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.LinkLabel linkLabelAbout;

    private System.Windows.Forms.Button buttonViewEmployee;

    private System.Windows.Forms.DataGridView dataGridViewDeletedEmployees;

    #endregion
}