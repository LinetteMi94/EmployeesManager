using System.ComponentModel;

namespace EmployeesManager.Forms;

partial class AboutForm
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
        label2 = new System.Windows.Forms.Label();
        label3 = new System.Windows.Forms.Label();
        label4 = new System.Windows.Forms.Label();
        label5 = new System.Windows.Forms.Label();
        label1 = new System.Windows.Forms.Label();
        SuspendLayout();
        // 
        // label2
        // 
        label2.Location = new System.Drawing.Point(17, 122);
        label2.Name = "label2";
        label2.Size = new System.Drawing.Size(261, 44);
        label2.TabIndex = 1;
        label2.Text = "Версия 1.1";
        // 
        // label3
        // 
        label3.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)204));
        label3.Location = new System.Drawing.Point(17, 182);
        label3.Name = "label3";
        label3.Size = new System.Drawing.Size(389, 123);
        label3.TabIndex = 2;
        label3.Text = ("Система управления данными сотрудников.\nПредназначена для добавления, редактирова" + "ния, просмотра и удаления информации о сотрудниках.");
        // 
        // label4
        // 
        label4.Location = new System.Drawing.Point(17, 354);
        label4.Name = "label4";
        label4.Size = new System.Drawing.Size(166, 57);
        label4.TabIndex = 3;
        label4.Text = "© 2026";
        // 
        // label5
        // 
        label5.Font = new System.Drawing.Font("Segoe UI Semibold", 16.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        label5.Location = new System.Drawing.Point(40, 29);
        label5.Name = "label5";
        label5.Size = new System.Drawing.Size(483, 40);
        label5.TabIndex = 4;
        label5.Text = "Приложение";
        // 
        // label1
        // 
        label1.Font = new System.Drawing.Font("Segoe UI Semibold", 16.2F, ((System.Drawing.FontStyle)(System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic)), System.Drawing.GraphicsUnit.Point, ((byte)204));
        label1.Location = new System.Drawing.Point(12, 69);
        label1.Name = "label1";
        label1.Size = new System.Drawing.Size(483, 40);
        label1.TabIndex = 5;
        label1.Text = "\"Кадровый менеджер\"";
        // 
        // AboutForm
        // 
        AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
        AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        ClientSize = new System.Drawing.Size(452, 391);
        Controls.Add(label1);
        Controls.Add(label5);
        Controls.Add(label4);
        Controls.Add(label3);
        Controls.Add(label2);
        Text = "О приложении";
        Load += AboutForm_Load;
        ResumeLayout(false);
    }

    private System.Windows.Forms.Label label5;

    private System.Windows.Forms.Label label3;
    private System.Windows.Forms.Label label4;

    private System.Windows.Forms.Label label2;

    private System.Windows.Forms.Label label1;

    #endregion
}