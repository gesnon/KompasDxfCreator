using KompasAPI7;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KompasDxfCreator
{
    public partial class Form1 : Form
    {
        KompasService kompasService = new KompasService();
        MyLogger _myLogger = new MyLogger();
        public Form1()
        {
            InitializeComponent();
            modeType.SelectedIndex = 0;
            exportMode.SelectedIndex = 0;
            MoveFormtoCenter();
            GetEmbodimentNames();

        }

        private void CreateButton_Click(object sender, EventArgs e)
        {
            int rotateAngle = int.Parse(rotateTextBox.Text);
            _myLogger.CreateLogInfo($"СТАРТ----------------------------------------------------------------");
            List<string> checkedEmbodiments = new List<string>();

            for(int i = 0; i < EmbodimentsListView.CheckedItems.Count; i++)
            {
                checkedEmbodiments.Add(EmbodimentsListView.CheckedItems[i].Text);
            }


            foreach (string s in checkedEmbodiments)
            {
                _myLogger.CreateLogInfo($"Старт для объекта {s}");
                
                // Это метод, в котором я пробовал добавить в дерево развертку, если её не было 
                //kompasService.setEmbodimentTest(s);
                
                kompasService.setEmbodiment(s);
                kompasService.ExportDxf(modeType.SelectedItem.ToString(), exportMode.SelectedItem.ToString(), rotateAngle);

                _myLogger.CreateLogInfo($"Успешно завершено для объекта {checkedEmbodiments[0]}");
            }
            _myLogger.CreateLogInfo($"ЗАВЕРШЕНИЕ----------------------------------------------------------------");
            MessageBox.Show("Формирование DXF завершено");
        }
        public void MoveFormtoCenter()
        {
            var screen = Screen.FromControl(this);
            this.Top = screen.Bounds.Height / 2 - this.Height / 2;
            this.Left = screen.Bounds.Width / 2 - this.Width / 2;
        }
        public void GetEmbodimentNames()
        {
            List<string> list = kompasService.GetEnbodimentNames();
            EmbodimentsListView.CheckBoxes = true;

            foreach (string s in list)
            {
                EmbodimentsListView.Items.Add(s);

            }
            for (int i = 0; i < EmbodimentsListView.Items.Count; i++)
            {

                EmbodimentsListView.Items[i].Checked = true;
            }
        }

        private void ClearAllButton_Click(object sender, EventArgs e)
        {
            for(int i = 0; i < EmbodimentsListView.Items.Count; i++)
            {
                EmbodimentsListView.Items[i].Checked=false;
            }
        }

        private void SelectAllButton_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < EmbodimentsListView.Items.Count; i++)
            {
                EmbodimentsListView.Items[i].Checked = true;
            }
        }
    }
}
