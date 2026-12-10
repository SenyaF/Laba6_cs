using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BusinessObjects;
using Services;

namespace Laba6_WinForms
{
    public partial class Form1 : Form
    {
        private readonly IGiftService _giftService;

        private ListBox lbCatalog = new();
        private ListBox lbGift = new();
        private Label lblWeight = new();
        private TextBox txtMinSugar = new() { Text = "5" };
        private TextBox txtMaxSugar = new() { Text = "10" };

        public Form1()
        {
            InitializeComponent();
            _giftService = new GiftService();
            SetupCustomUI();
            LoadCatalogData();
        }

        private void SetupCustomUI()
        {
            this.Text = "Лаба №6: Многоуровневый конструктор подарка (WinForms)";
            this.ClientSize = new Size(1120, 680);
            this.StartPosition = FormStartPosition.CenterScreen;

            var lbl1 = new Label { Text = "Каталог сладостей (из XML):", Left = 20, Top = 15, AutoSize = true };
            lbCatalog.SetBounds(20, 45, 450, 300);
            lbCatalog.HorizontalScrollbar = true;

            var lbl2 = new Label { Text = "Состав новогоднего подарка:", Left = 630, Top = 15, AutoSize = true };
            lbGift.SetBounds(630, 45, 450, 300);
            lbGift.HorizontalScrollbar = true;

            var btnAdd = new Button { Text = "Добавить ->", Left = 485, Top = 130, Width = 130, Height = 40 };
            btnAdd.Click += (s, e) =>
            {
                if (lbCatalog.SelectedItem is Sweet selected)
                {
                    _giftService.AddSweetToGift(selected);
                    RefreshGiftList();
                }
            };

            var btnRemove = new Button { Text = "<- Убрать", Left = 485, Top = 185, Width = 130, Height = 40 };
            btnRemove.Click += (s, e) =>
            {
                if (lbGift.SelectedItem is Sweet selected)
                {
                    _giftService.RemoveSweetFromGift(selected);
                    RefreshGiftList();
                }
            };

            lblWeight.SetBounds(630, 360, 450, 30);
            lblWeight.Text = "Общий вес подарка: 0 г";

            var btnSortSugar = new Button { Text = "Сортировать по сахару", Left = 630, Top = 400, Width = 220, Height = 40 };
            btnSortSugar.Click += (s, e) => { _giftService.SortGiftBySugar(); RefreshGiftList(); };

            var btnExport = new Button { Text = "Сохранить в XML", Left = 860, Top = 400, Width = 220, Height = 40 };
            btnExport.Click += (s, e) =>
            {
                try
                {
                    _giftService.ExportGiftToXml("ready_gift.xml");
                    MessageBox.Show("Подарок успешно сохранён в файл ready_gift.xml!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            var lblFilter = new Label { Text = "Сахар от / до (г):", Left = 20, Top = 368, AutoSize = true };
            txtMinSugar.SetBounds(175, 365, 55, 30);
            txtMaxSugar.SetBounds(240, 365, 55, 30);

            var btnFilter = new Button { Text = "Найти в подарке", Left = 310, Top = 361, Width = 160, Height = 38 };
            btnFilter.Click += (s, e) =>
            {
                if (double.TryParse(txtMinSugar.Text.Replace(',', '.'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double min) &&
                    double.TryParse(txtMaxSugar.Text.Replace(',', '.'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out double max))
                {
                    var found = _giftService.FilterBySugar(min, max);
                    string msg = found.Any() ? string.Join("\n", found) : "Подходящих конфет не найдено.";
                    MessageBox.Show(msg, $"Конфеты с сахаром от {min}г до {max}г");
                }
                else
                {
                    MessageBox.Show("Введите корректные числа для диапазона сахара.", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            };

            
            var grpNewSweet = new GroupBox
            {
                Text = "Создать новую сладость в каталог (с валидацией)",
                Left = 20,
                Top = 470,
                Width = 1060,
                Height = 180
            };

            var lblType = new Label { Text = "Тип:", Left = 20, Top = 35, AutoSize = true };
            var cmbType = new ComboBox { Left = 20, Top = 60, Width = 160, DropDownStyle = ComboBoxStyle.DropDownList };
            cmbType.Items.AddRange(new object[] { "Шоколадная", "Карамель", "Зефир" });
            cmbType.SelectedIndex = 0;

            var lblName = new Label { Text = "Название:", Left = 200, Top = 35, AutoSize = true };
            var txtName = new TextBox { Left = 200, Top = 60, Width = 220 };

            var lblW = new Label { Text = "Вес (г):", Left = 440, Top = 35, AutoSize = true };
            var txtWeight = new TextBox { Left = 440, Top = 60, Width = 100 };

            var lblS = new Label { Text = "Сахар (г):", Left = 560, Top = 35, AutoSize = true };
            var txtSugar = new TextBox { Left = 560, Top = 60, Width = 100 };

            var lblExtra = new Label { Text = "Тип шоколада / начинка:", Left = 680, Top = 35, AutoSize = true };
            var txtExtra = new TextBox { Left = 680, Top = 60, Width = 200 };
            var chkGlazed = new CheckBox { Text = "В шоколадной глазури", Left = 680, Top = 62, AutoSize = true, Visible = false };

            cmbType.SelectedIndexChanged += (s, e) =>
            {
                string selectedType = cmbType.SelectedItem.ToString();
                if (selectedType == "Зефир")
                {
                    lblExtra.Text = "Глазурь:";
                    txtExtra.Visible = false;
                    chkGlazed.Visible = true;
                }
                else
                {
                    lblExtra.Text = selectedType == "Шоколадная" ? "Тип шоколада:" : "Начинка:";
                    txtExtra.Visible = true;
                    chkGlazed.Visible = false;
                }
            };

            var btnCreateSweet = new Button
            {
                Text = "Создать и сохранить в каталог",
                Left = 20,
                Top = 110,
                Width = 300,
                Height = 42
            };
            btnCreateSweet.Click += (s, e) =>
            {
                try
                {
                    _giftService.CreateNewCatalogSweet(
                        cmbType.SelectedItem.ToString(),
                        txtName.Text,
                        txtWeight.Text,
                        txtSugar.Text,
                        txtExtra.Text,
                        chkGlazed.Checked
                    );

                    LoadCatalogData();
                    txtName.Clear();
                    txtWeight.Clear();
                    txtSugar.Clear();
                    txtExtra.Clear();
                    MessageBox.Show("Новая сладость прошла проверку и добавлена в каталог!", "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            };

            grpNewSweet.Controls.AddRange(new Control[] {
                lblType, cmbType, lblName, txtName, lblW, txtWeight,
                lblS, txtSugar, lblExtra, txtExtra, chkGlazed, btnCreateSweet
            });

            this.Controls.AddRange(new Control[] {
                lbl1, lbCatalog, lbl2, lbGift, btnAdd, btnRemove,
                lblWeight, btnSortSugar, btnExport, lblFilter, txtMinSugar, txtMaxSugar, btnFilter, grpNewSweet
            });
            var btnDeleteCatalog = new Button
            {
                Text = "Удалить выбранную из каталога",
                Left = 20,
                Top = 412,
                Width = 450,
                Height = 38
            };
            btnDeleteCatalog.Click += (s, e) =>
            {
                if (lbCatalog.SelectedItem is Sweet selected)
                {
                    var confirm = MessageBox.Show(
                        $"Точно удалить «{selected.Name}» из каталога?",
                        "Подтверждение удаления",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (confirm == DialogResult.Yes)
                    {
                        _giftService.DeleteCatalogSweet(selected);
                        LoadCatalogData();
                    }
                }
                else
                {
                    MessageBox.Show("Сначала выберите сладость в каталоге слева.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
            this.Controls.AddRange(new Control[] {
                lbl1, lbCatalog, lbl2, lbGift, btnAdd, btnRemove,
                lblWeight, btnSortSugar, btnExport, lblFilter, txtMinSugar, txtMaxSugar, btnFilter, btnDeleteCatalog, grpNewSweet
            });

        }

        private void LoadCatalogData()
        {
            lbCatalog.DataSource = null;
            lbCatalog.DataSource = _giftService.GetAvailableSweets();
        }

        private void RefreshGiftList()
        {
            lbGift.DataSource = null;
            lbGift.DataSource = _giftService.CurrentGift.ToList();
            lblWeight.Text = $"Общий вес подарка: {_giftService.GetTotalWeight()} г";
        }
    }
}
