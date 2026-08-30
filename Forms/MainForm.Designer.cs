namespace EmployeesManager.Forms;

partial class MainForm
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
        buttonAddEmployee = new System.Windows.Forms.Button();
        dataGridViewEmployees = new System.Windows.Forms.DataGridView();
        buttonEditEmployee = new System.Windows.Forms.Button();
        buttonDeleteEmployee = new System.Windows.Forms.Button();
        buttonViewEmployee = new System.Windows.Forms.Button();
        linkLabelAbout = new System.Windows.Forms.LinkLabel();
        label1 = new System.Windows.Forms.Label();
        buttonArchive = new System.Windows.Forms.Button();
        ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).BeginInit();
        SuspendLayout();
        // 
        // buttonAddEmployee
        // 
        buttonAddEmployee.Location = new System.Drawing.Point(24, 96);
        buttonAddEmployee.Name = "buttonAddEmployee";
        buttonAddEmployee.Size = new System.Drawing.Size(169, 52);
        buttonAddEmployee.TabIndex = 0;
        buttonAddEmployee.Text = "Добавить сотрудника";
        buttonAddEmployee.UseVisualStyleBackColor = true;
        buttonAddEmployee.Click += buttonAddEmployee_Click;
        // 
        // dataGridViewEmployees
        // 
        dataGridViewEmployees.AllowUserToAddRows = false;
        dataGridViewEmployees.BackgroundColor = System.Drawing.SystemColors.ActiveCaption;
        dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dataGridViewEmployees.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
        dataGridViewEmployees.ColumnHeadersHeight = 29;
        dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
        dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
        dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
        dataGridViewEmployees.DefaultCellStyle = dataGridViewCellStyle2;
        dataGridViewEmployees.Location = new System.Drawing.Point(24, 165);
        dataGridViewEmployees.Name = "dataGridViewEmployees";
        dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
        dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
        dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
        dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
        dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
        dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
        dataGridViewEmployees.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
        dataGridViewEmployees.RowHeadersWidth = 51;
        dataGridViewEmployees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
        dataGridViewEmployees.Size = new System.Drawing.Size(1016, 273);
        dataGridViewEmployees.TabIndex = 1;
        dataGridViewEmployees.CellDoubleClick += dataGridViewEmployees_CellDoubleClick;
        dataGridViewEmployees.ColumnHeaderMouseClick += dataGridViewEmployees_ColumnHeaderMouseClick;
        // 
        // buttonEditEmployee
        // 
        buttonEditEmployee.Location = new System.Drawing.Point(199, 96);
        buttonEditEmployee.Name = "buttonEditEmployee";
        buttonEditEmployee.Size = new System.Drawing.Size(169, 52);
        buttonEditEmployee.TabIndex = 2;
        buttonEditEmployee.Text = "Редактировать";
        buttonEditEmployee.UseVisualStyleBackColor = true;
        buttonEditEmployee.Click += buttonEditEmployee_Click;
        // 
        // buttonDeleteEmployee
        // 
        buttonDeleteEmployee.Location = new System.Drawing.Point(374, 96);
        buttonDeleteEmployee.Name = "buttonDeleteEmployee";
        buttonDeleteEmployee.Size = new System.Drawing.Size(169, 52);
        buttonDeleteEmployee.TabIndex = 3;
        buttonDeleteEmployee.Text = "Удалить сотрудника";
        buttonDeleteEmployee.UseVisualStyleBackColor = true;
        buttonDeleteEmployee.Click += buttonDeleteEmployee_Click;
        // 
        // buttonViewEmployee
        // 
        buttonViewEmployee.Location = new System.Drawing.Point(549, 96);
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
        linkLabelAbout.LinkClicked += linkLabelAbout_LinkClicked;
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
        // buttonArchive
        // 
        buttonArchive.Location = new System.Drawing.Point(724, 96);
        buttonArchive.Name = "buttonArchive";
        buttonArchive.Size = new System.Drawing.Size(169, 52);
        buttonArchive.TabIndex = 7;
        buttonArchive.Text = "Архив";
        buttonArchive.UseVisualStyleBackColor = true;
        buttonArchive.Click += buttonArchive_Click;
        // 
        // MainForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(1064, 450);
        Controls.Add(buttonArchive);
        Controls.Add(label1);
        Controls.Add(linkLabelAbout);
        Controls.Add(buttonViewEmployee);
        Controls.Add(buttonDeleteEmployee);
        Controls.Add(buttonEditEmployee);
        Controls.Add(dataGridViewEmployees);
        Controls.Add(buttonAddEmployee);
        Text = "Кадровый менеджер";
        Load += MainForm_Load;
        ((System.ComponentModel.ISupportInitialize)dataGridViewEmployees).EndInit();
        ResumeLayout(false);
    }

    private System.Windows.Forms.Button buttonArchive;

    private System.Windows.Forms.Label label1;

    private System.Windows.Forms.LinkLabel linkLabelAbout;

    private System.Windows.Forms.Button buttonViewEmployee;

    private System.Windows.Forms.Button buttonDeleteEmployee;

    private System.Windows.Forms.Button buttonEditEmployee;

    private System.Windows.Forms.DataGridView dataGridViewEmployees;

    private System.Windows.Forms.Button buttonAddEmployee;

    #endregion
}