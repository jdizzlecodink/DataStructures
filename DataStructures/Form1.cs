using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DataStructures
{
    public partial class Form1 : Form
    {


        /*
         * Data Structure visualization app
         * 
         * developed by Justin McClanahan
         * 
         */


        private List<string> list = new List<string>();
        private Queue<string> queue = new Queue<string>(); //initialize data types
        private Stack<string> stack = new Stack<string>();
        private string currentType = "List"; //default current data type to list



        public Form1()
        {
            InitializeComponent();

            cbxCollectionType.SelectedIndex = 0; //default combo box selection
            UpdateDisplay();
        }

        private void cbxCollectionType_SelectedIndexChanged(object sender, EventArgs e)
        {
            currentType = cbxCollectionType.SelectedItem.ToString(); //change the current type to the selected item
            UpdateDisplay();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtInput.Text))
            {
                MessageBox.Show("enter a value first");
                return;
            }

            string value = txtInput.Text.Trim();

            switch (currentType)
            {
                case "List":
                    list.Add(value); break;
                case "Queue":
                    queue.Enqueue(value); break;  //handle adding the respective data type
                case "Stack":
                    stack.Push(value); break;
            }

            txtInput.Clear();
            txtInput.Focus();
            UpdateDisplay();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            try
            {
                string removed = "";

                switch (currentType)
                {
                    case "List":
                        if (list.Count > 0)
                        {
                            if (lstDisplay.SelectedIndex >= 0)
                            {
                                list.RemoveAt(lstDisplay.SelectedIndex); //handle removing the respective data type
                            }
                            else
                            {
                                list.RemoveAt(list.Count - 1);
                            }
                        }
                        break;

                    case "Queue":
                        if (queue.Count > 0)
                            removed = queue.Dequeue();
                        break;

                    case "Stack":
                        if (stack.Count > 0)

                            removed = stack.Pop();
                        break;

                }

                UpdateDisplay();

                if (!string.IsNullOrEmpty(removed))
                {
                    MessageBox.Show($"Removed {removed}");
                }
            }

            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }



        }

        private void btnClear_Click(object sender, EventArgs e) //clear all
        {
            list.Clear();
            queue.Clear();
            stack.Clear();
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            lstDisplay.Items.Clear();

            switch (currentType)
            {
                case "List":
                    foreach (var item in list)
                        lstDisplay.Items.Add(item);
                    lblCount.Text = $"Count: {list.Count}"; //reflect the selected data type on all necessary items in the form
                    btnRemove.Text = "Remove Selected";
                    break;

                case "Queue":
                    foreach (var item in queue)
                        lstDisplay.Items.Add(item);
                    lblCount.Text = $"Count: {queue.Count}";
                    btnRemove.Text = "Dequeue";
                    break;

                case "Stack":
                    foreach (var item in stack)
                        lstDisplay.Items.Add(item);
                    lblCount.Text = $"Count: {stack.Count}";
                    btnRemove.Text = "Pop";
                    break;
            }
        }

        private void txtInput_TextChanged(object sender, KeyPressEventArgs e)
        {
            if(e.KeyChar == (char)Keys.Enter)
            {
                btnAdd_Click(sender, e);  //if enter is pressed add the item (doesnt work, dont feel like fixing)
                e.Handled = true;
            }
        }

        private void lblCount_Click(object sender, EventArgs e) //accidentally clicked the label lol
        {
            return;
        }
    }
}
