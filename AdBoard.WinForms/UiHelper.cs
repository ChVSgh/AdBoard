using System;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp
{
    //элемент выпадающего списка: Id записи + текст
    public class ComboItem
    {
        public int Id;
        public string Text;

        public ComboItem(int id, string text)
        {
            Id = id;
            Text = text;
        }

        public override string ToString()
        {
            return Text;
        }
    }

    internal static class UiHelper
    {
        private static readonly CultureInfo Ru = new CultureInfo("ru-RU");
        public static readonly Color ErrorColor = Color.FromArgb(255, 170, 170);

        public static void ShowError(string message, Control focusCtrl = null)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            if (focusCtrl == null) return;
            if (focusCtrl is TextBox || focusCtrl is ComboBox)
                focusCtrl.BackColor = ErrorColor;
            focusCtrl.Focus();
            var tb = focusCtrl as TextBox;
            if (tb != null) tb.SelectAll();
        }

        public static void ShowInfo(string message, string title = "Готово")
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, "Подтверждение", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void RestoreDefaultBackColor(Control ctrl)
        {
            if (ctrl == null) return;
            if (ctrl.Tag is Color col)
                ctrl.BackColor = col;
        }

        //запоминает обычный цвет поля и возвращает его, как только пользователь начал исправлять ввод
        public static void AttachErrReset(params Control[] controls)
        {
            foreach (Control ctrl in controls)
            {
                ctrl.Tag = ctrl.BackColor;
                ctrl.TextChanged += ErrInput_Changed;
                var combo = ctrl as ComboBox;
                if (combo != null) combo.SelectedIndexChanged += ErrInput_Changed;
            }
        }

        private static void ErrInput_Changed(object sender, EventArgs e)
        {
            RestoreDefaultBackColor((Control)sender);
        }

        //подсвечивает все пустые обязательные поля и сообщает об ошибке один раз
        public static bool CheckRequired(params Control[] controls)
        {
            Control first = null;
            foreach (Control ctrl in controls)
            {
                var combo = ctrl as ComboBox;
                bool empty = combo != null
                    ? combo.SelectedIndex < 0
                    : (ctrl.Text ?? "").Trim().Length == 0;
                if (!empty) continue;
                ctrl.BackColor = ErrorColor;
                if (first == null) first = ctrl;
            }
            if (first == null) return true;
            MessageBox.Show("Заполните обязательные поля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            first.Focus();
            return false;
        }

        public static bool TryReadDecimal(TextBox tb, string name, out decimal value)
        {
            string text = (tb.Text ?? "").Replace(" ", "").Replace(" ", "").Replace(',', '.');
            if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
            {
                ShowError($"Введите число ({name})", tb);
                return false;
            }
            RestoreDefaultBackColor(tb);
            return true;
        }

        public static string FormatPrice(decimal price)
        {
            return price.ToString("N0", Ru) + " ₽";
        }

        public static string FormatDate(DateTime date)
        {
            return date.ToString("dd.MM.yyyy HH:mm");
        }

        //----- таблицы -----

        public static void SetupGrid(DataGridView grid, params string[] headers)
        {
            grid.Columns.Clear();
            for (int i = 0; i < headers.Length; i++)
                grid.Columns.Add("col" + i, headers[i]);
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(229, 231, 235);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(229, 231, 235);
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.Black;
            grid.DefaultCellStyle.SelectionBackColor = Color.FromArgb(37, 99, 235);
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
        }

        public static void AddRow(DataGridView grid, object tag, params object[] cells)
        {
            int index = grid.Rows.Add(cells);
            grid.Rows[index].Tag = tag;
        }

        public static T GetSelectedTag<T>(DataGridView grid) where T : class
        {
            if (grid.CurrentRow == null) return null;
            return grid.CurrentRow.Tag as T;
        }

        //----- фото -----

        //копия изображения в памяти, чтобы файл не оставался заблокированным
        public static Image LoadPhoto(string storedName)
        {
            try
            {
                string path = Path.Combine(Session.Db.PhotosFolder, storedName);
                using (Image img = Image.FromFile(path))
                {
                    return new Bitmap(img);
                }
            }
            catch (Exception ex) when (ex is IOException || ex is OutOfMemoryException || ex is ArgumentException)
            {
                return null;
            }
        }
    }
}
