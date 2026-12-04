using System;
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
            this.ClientSize = new System.Drawing.Size(1120, 520);
            this.StartPosition = FormStartPosition.CenterScreen;

            var lbl1 = new Label { Text = "Каталог сладостей (из XML):", Left = 20, Top = 15, AutoSize = true };
            lbCatalog.SetBounds(20, 45, 450, 320);
            lbCatalog.HorizontalScrollbar = true;

            var lbl2 = new Label { Text = "Состав новогоднего подарка:", Left = 630, Top = 15, AutoSize = true };
            lbGift.SetBounds(630, 45, 450, 320);
            lbGift.HorizontalScrollbar = true;

            var btnAdd = new Button { Text = "Добавить ->", Left = 485, Top = 140, Width = 130, Height = 40 };
            btnAdd.Click += (s, e) =>
            {
                if (lbCatalog.SelectedItem is Sweet selected)
                {
                    _giftService.AddSweetToGift(selected);
                    RefreshGiftList();
                }
            };

            var btnRemove = new Button { Text = "<- Убрать", Left = 485, Top = 195, Width = 130, Height = 40 };
            btnRemove.Click += (s, e) =>
            {
                if (lbGift.SelectedItem is Sweet selected)
                {
                    _giftService.RemoveSweetFromGift(selected);
                    RefreshGiftList();
                }
            };

            lblWeight.SetBounds(630, 380, 450, 30);
            lblWeight.Text = "Общий вес подарка: 0 г";

            var btnSortSugar = new Button { Text = "Сортировать по сахару", Left = 630, Top = 420, Width = 220, Height = 40 };
            btnSortSugar.Click += (s, e) => { _giftService.SortGiftBySugar(); RefreshGiftList(); };

            var btnExport = new Button { Text = "Сохранить в XML", Left = 860, Top = 420, Width = 220, Height = 40 };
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

            var lblFilter = new Label { Text = "Сахар от / до (г):", Left = 20, Top = 390, AutoSize = true };
            txtMinSugar.SetBounds(175, 387, 55, 30);
            txtMaxSugar.SetBounds(240, 387, 55, 30);

            var btnFilter = new Button { Text = "Найти в подарке", Left = 310, Top = 383, Width = 160, Height = 38 };
            btnFilter.Click += (s, e) =>
            {
                if (double.TryParse(txtMinSugar.Text, out double min) && double.TryParse(txtMaxSugar.Text, out double max))
                {
                    var found = _giftService.FilterBySugar(min, max);
                    string msg = found.Any() ? string.Join("\n", found) : "Подходящих конфет не найдено.";
                    MessageBox.Show(msg, $"Конфеты с сахаром от {min}г до {max}г");
                }
            };

            this.Controls.AddRange(new Control[] {
                lbl1, lbCatalog, lbl2, lbGift, btnAdd, btnRemove,
                lblWeight, btnSortSugar, btnExport, lblFilter, txtMinSugar, txtMaxSugar, btnFilter
            });
        }


        private void LoadCatalogData()
        {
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
