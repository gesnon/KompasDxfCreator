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
            this.ClearAllButton = new System.Windows.Forms.Button();
            this.SelectAllButton = new System.Windows.Forms.Button();
            this.rotateLabel = new System.Windows.Forms.Label();
            this.rotateTextBox = new System.Windows.Forms.TextBox();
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
            this.EmbodimentsListView.Location = new System.Drawing.Point(13, 12);
            this.EmbodimentsListView.Name = "EmbodimentsListView";
            this.EmbodimentsListView.Size = new System.Drawing.Size(208, 309);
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
            this.modeType.Location = new System.Drawing.Point(300, 58);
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
            this.exportMode.Location = new System.Drawing.Point(300, 12);
            this.exportMode.Name = "exportMode";
            this.exportMode.Size = new System.Drawing.Size(121, 21);
            this.exportMode.TabIndex = 5;
            // 
            // ClearAllButton
            // 
            this.ClearAllButton.Location = new System.Drawing.Point(13, 341);
            this.ClearAllButton.Name = "ClearAllButton";
            this.ClearAllButton.Size = new System.Drawing.Size(100, 23);
            this.ClearAllButton.TabIndex = 6;
            this.ClearAllButton.Text = "Снять всё";
            this.ClearAllButton.UseVisualStyleBackColor = true;
            this.ClearAllButton.Click += new System.EventHandler(this.ClearAllButton_Click);
            // 
            // SelectAllButton
            // 
            this.SelectAllButton.Location = new System.Drawing.Point(121, 341);
            this.SelectAllButton.Name = "SelectAllButton";
            this.SelectAllButton.Size = new System.Drawing.Size(100, 23);
            this.SelectAllButton.TabIndex = 7;
            this.SelectAllButton.Text = "Выделить всё";
            this.SelectAllButton.UseVisualStyleBackColor = true;
            this.SelectAllButton.Click += new System.EventHandler(this.SelectAllButton_Click);
            // 
            // rotateLabel
            // 
            this.rotateLabel.AutoSize = true;
            this.rotateLabel.Location = new System.Drawing.Point(297, 139);
            this.rotateLabel.Name = "rotateLabel";
            this.rotateLabel.Size = new System.Drawing.Size(101, 13);
            this.rotateLabel.TabIndex = 8;
            this.rotateLabel.Text = "Повернуть на угол";
            // 
            // rotateTextBox
            // 
            this.rotateTextBox.Location = new System.Drawing.Point(300, 165);
            this.rotateTextBox.Name = "rotateTextBox";
            this.rotateTextBox.Size = new System.Drawing.Size(121, 20);
            this.rotateTextBox.TabIndex = 9;
            this.rotateTextBox.Text = "0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(450, 386);
            this.Controls.Add(this.rotateTextBox);
            this.Controls.Add(this.rotateLabel);
            this.Controls.Add(this.SelectAllButton);
            this.Controls.Add(this.ClearAllButton);
            this.Controls.Add(this.exportMode);
            this.Controls.Add(this.modeType);
            this.Controls.Add(this.EmbodimentsListView);
            this.Controls.Add(this.CreateButton);
            this.Location = new System.Drawing.Point(3000, 3000);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button CreateButton;
        private System.Windows.Forms.ListView EmbodimentsListView;
        private System.Windows.Forms.ComboBox modeType;
        private System.Windows.Forms.ComboBox exportMode;
        private Button ClearAllButton;
        private Button SelectAllButton;
        private Label rotateLabel;
        private TextBox rotateTextBox;
    }
}

