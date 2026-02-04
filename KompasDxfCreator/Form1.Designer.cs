using System.Windows.Forms;

namespace KompasDxfCreator
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.CreateButton = new System.Windows.Forms.Button();
            this.EmbodimentsListView = new System.Windows.Forms.ListView();
            this.modeType = new System.Windows.Forms.ComboBox();
            this.exportMode = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // CreateButton
            // 
            this.CreateButton.Location = new System.Drawing.Point(267, 314);
            this.CreateButton.Name = "CreateButton";
            this.CreateButton.Size = new System.Drawing.Size(154, 50);
            this.CreateButton.TabIndex = 0;
            this.CreateButton.Text = "Сделать dxf";
            this.CreateButton.UseVisualStyleBackColor = true;
            this.CreateButton.Click += new System.EventHandler(this.CreateButton_Click);
            // 
            // EmbodimentsListView
            // 
            this.EmbodimentsListView.HideSelection = false;
            this.EmbodimentsListView.Location = new System.Drawing.Point(13, 45);
            this.EmbodimentsListView.Name = "EmbodimentsListView";
            this.EmbodimentsListView.Size = new System.Drawing.Size(208, 319);
            this.EmbodimentsListView.TabIndex = 3;
            this.EmbodimentsListView.UseCompatibleStateImageBehavior = false;
            this.EmbodimentsListView.View = System.Windows.Forms.View.List;
            // 
            // modeType
            // 
            this.modeType.DisplayMember = "1";
            this.modeType.FormattingEnabled = true;
            this.modeType.Items.AddRange(new object[] {
            "#Развертка",
            "#Спереди",
            "#Сзади",
            "#Сверху",
            "#Снизу",
            "#Слева",
            "#Справа"});
            this.modeType.Location = new System.Drawing.Point(300, 87);
            this.modeType.Name = "modeType";
            this.modeType.Size = new System.Drawing.Size(121, 21);
            this.modeType.TabIndex = 4;
            // 
            // exportMode
            // 
            this.exportMode.DisplayMember = "1";
            this.exportMode.FormattingEnabled = true;
            this.exportMode.Items.AddRange(new object[] {
            "v2000",
            "v2004",
            "v2007",
            "v2010",
            "v2013"});
            this.exportMode.Location = new System.Drawing.Point(300, 45);
            this.exportMode.Name = "exportMode";
            this.exportMode.Size = new System.Drawing.Size(121, 21);
            this.exportMode.TabIndex = 5;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 386);
            this.Controls.Add(this.exportMode);
            this.Controls.Add(this.modeType);
            this.Controls.Add(this.EmbodimentsListView);
            this.Controls.Add(this.CreateButton);
            this.Location = new System.Drawing.Point(3000, 3000);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button CreateButton;
        private System.Windows.Forms.ListView EmbodimentsListView;
        private System.Windows.Forms.ComboBox modeType;
        private System.Windows.Forms.ComboBox exportMode;
    }
}

