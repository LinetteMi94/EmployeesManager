using System.ComponentModel;

namespace EmployeesManager;

sealed partial class EmployeeForm
{
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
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
        labelFirstName = new System.Windows.Forms.Label();
        textBoxFirstName = new System.Windows.Forms.TextBox();
        buttonSave = new System.Windows.Forms.Button();
        labelMiddleName = new System.Windows.Forms.Label();
        labelLastName = new System.Windows.Forms.Label();
        textBoxMiddleName = new System.Windows.Forms.TextBox();
        textBoxLastName = new System.Windows.Forms.TextBox();
        labelBirthDate = new System.Windows.Forms.Label();
        dateTimePickerBirthDate = new System.Windows.Forms.DateTimePicker();
        labelAddress = new System.Windows.Forms.Label();
        textBoxAddress = new System.Windows.Forms.TextBox();
        labelDepartment = new System.Windows.Forms.Label();
        textBoxDepartment = new System.Windows.Forms.TextBox();
        labelAbout = new System.Windows.Forms.Label();
        richTextBox1 = new System.Windows.Forms.RichTextBox();
        richTextBoxAbout = new System.Windows.Forms.RichTextBox();
        buttonClose = new System.Windows.Forms.Button();
        SuspendLayout();
        // 
        // labelFirstName
        // 
        labelFirstName.Location = new System.Drawing.Point(27, 79);
        labelFirstName.Name = "labelFirstName";
        labelFirstName.Size = new System.Drawing.Size(157, 38);
        labelFirstName.TabIndex = 0;
        labelFirstName.Text = "Имя";
        // 
        // textBoxFirstName
        // 
        textBoxFirstName.Location = new System.Drawing.Point(204, 79);
        textBoxFirstName.Name = "textBoxFirstName";
        textBoxFirstName.Size = new System.Drawing.Size(337, 27);
        textBoxFirstName.TabIndex = 1;
        // 
        // buttonSave
        // 
        buttonSave.Location = new System.Drawing.Point(234, 588);
        buttonSave.Name = "buttonSave";
        buttonSave.Size = new System.Drawing.Size(186, 49);
        buttonSave.TabIndex = 2;
        buttonSave.Text = "Сохранить";
        buttonSave.UseVisualStyleBackColor = true;
        buttonSave.Click += buttonSave_Click;
        // 
        // labelMiddleName
        // 
        labelMiddleName.Location = new System.Drawing.Point(27, 148);
        labelMiddleName.Name = "labelMiddleName";
        labelMiddleName.Size = new System.Drawing.Size(157, 38);
        labelMiddleName.TabIndex = 3;
        labelMiddleName.Text = "Отчество";
        // 
        // labelLastName
        // 
        labelLastName.Location = new System.Drawing.Point(27, 21);
        labelLastName.Name = "labelLastName";
        labelLastName.Size = new System.Drawing.Size(157, 38);
        labelLastName.TabIndex = 4;
        labelLastName.Text = "Фамилия";
        // 
        // textBoxMiddleName
        // 
        textBoxMiddleName.Location = new System.Drawing.Point(204, 148);
        textBoxMiddleName.Name = "textBoxMiddleName";
        textBoxMiddleName.Size = new System.Drawing.Size(337, 27);
        textBoxMiddleName.TabIndex = 5;
        // 
        // textBoxLastName
        // 
        textBoxLastName.Location = new System.Drawing.Point(204, 21);
        textBoxLastName.Name = "textBoxLastName";
        textBoxLastName.Size = new System.Drawing.Size(337, 27);
        textBoxLastName.TabIndex = 6;
        // 
        // labelBirthDate
        // 
        labelBirthDate.Location = new System.Drawing.Point(27, 210);
        labelBirthDate.Name = "labelBirthDate";
        labelBirthDate.Size = new System.Drawing.Size(157, 38);
        labelBirthDate.TabIndex = 7;
        labelBirthDate.Text = "Дата рождения";
        // 
        // dateTimePickerBirthDate
        // 
        dateTimePickerBirthDate.Location = new System.Drawing.Point(204, 210);
        dateTimePickerBirthDate.Name = "dateTimePickerBirthDate";
        dateTimePickerBirthDate.Size = new System.Drawing.Size(337, 27);
        dateTimePickerBirthDate.TabIndex = 8;
        // 
        // labelAddress
        // 
        labelAddress.Location = new System.Drawing.Point(27, 272);
        labelAddress.Name = "labelAddress";
        labelAddress.Size = new System.Drawing.Size(157, 38);
        labelAddress.TabIndex = 9;
        labelAddress.Text = "Адрес проживания";
        // 
        // textBoxAddress
        // 
        textBoxAddress.Location = new System.Drawing.Point(204, 272);
        textBoxAddress.Name = "textBoxAddress";
        textBoxAddress.Size = new System.Drawing.Size(337, 27);
        textBoxAddress.TabIndex = 10;
        // 
        // labelDepartment
        // 
        labelDepartment.Location = new System.Drawing.Point(27, 338);
        labelDepartment.Name = "labelDepartment";
        labelDepartment.Size = new System.Drawing.Size(157, 38);
        labelDepartment.TabIndex = 12;
        labelDepartment.Text = "Отдел";
        // 
        // textBoxDepartment
        // 
        textBoxDepartment.Location = new System.Drawing.Point(204, 338);
        textBoxDepartment.Name = "textBoxDepartment";
        textBoxDepartment.Size = new System.Drawing.Size(337, 27);
        textBoxDepartment.TabIndex = 13;
        // 
        // labelAbout
        // 
        labelAbout.Location = new System.Drawing.Point(27, 406);
        labelAbout.Name = "labelAbout";
        labelAbout.Size = new System.Drawing.Size(157, 38);
        labelAbout.TabIndex = 14;
        labelAbout.Text = "О себе";
        // 
        // richTextBox1
        // 
        richTextBox1.Location = new System.Drawing.Point(0, 0);
        richTextBox1.Name = "richTextBox1";
        richTextBox1.Size = new System.Drawing.Size(100, 96);
        richTextBox1.TabIndex = 0;
        richTextBox1.Text = "";
        // 
        // richTextBoxAbout
        // 
        richTextBoxAbout.Location = new System.Drawing.Point(208, 406);
        richTextBoxAbout.Name = "richTextBoxAbout";
        richTextBoxAbout.Size = new System.Drawing.Size(333, 155);
        richTextBoxAbout.TabIndex = 15;
        richTextBoxAbout.Text = "";
        // 
        // buttonClose
        // 
        buttonClose.Location = new System.Drawing.Point(27, 588);
        buttonClose.Name = "buttonClose";
        buttonClose.Size = new System.Drawing.Size(186, 49);
        buttonClose.TabIndex = 16;
        buttonClose.Text = "Закрыть";
        buttonClose.UseVisualStyleBackColor = true;
        buttonClose.Click += buttonClose_Click;
        // 
        // EmployeeForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        BackColor = System.Drawing.SystemColors.Control;
        ClientSize = new System.Drawing.Size(800, 649);
        Controls.Add(buttonClose);
        Controls.Add(richTextBoxAbout);
        Controls.Add(labelAbout);
        Controls.Add(textBoxDepartment);
        Controls.Add(labelDepartment);
        Controls.Add(textBoxAddress);
        Controls.Add(labelAddress);
        Controls.Add(dateTimePickerBirthDate);
        Controls.Add(labelBirthDate);
        Controls.Add(textBoxLastName);
        Controls.Add(textBoxMiddleName);
        Controls.Add(labelLastName);
        Controls.Add(labelMiddleName);
        Controls.Add(buttonSave);
        Controls.Add(textBoxFirstName);
        Controls.Add(labelFirstName);
        Location = new System.Drawing.Point(19, 19);
        Text = "О сотруднике";
        Load += EmployeeForm_Load;
        ResumeLayout(false);
        PerformLayout();
    }

    private System.Windows.Forms.Button buttonClose;

    private System.Windows.Forms.RichTextBox richTextBoxAbout;

    private System.Windows.Forms.RichTextBox richTextBox1;

    private System.Windows.Forms.Label labelDepartment;
    private System.Windows.Forms.TextBox textBoxDepartment;
    private System.Windows.Forms.Label labelAbout;

    private System.Windows.Forms.TextBox textBoxAddress;

    private System.Windows.Forms.Label labelAddress;

    private System.Windows.Forms.DateTimePicker dateTimePickerBirthDate;

    private System.Windows.Forms.Label labelBirthDate;

    private System.Windows.Forms.Label labelMiddleName;
    private System.Windows.Forms.Label labelLastName;
    private System.Windows.Forms.TextBox textBoxMiddleName;
    private System.Windows.Forms.TextBox textBoxLastName;

    private System.Windows.Forms.Button buttonSave;

    private System.Windows.Forms.TextBox textBoxFirstName;

    private System.Windows.Forms.Label labelFirstName;

    #endregion
}