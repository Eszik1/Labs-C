using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace lab5
{
    public sealed class MainForm : Form
    {
        private static readonly Color ColorOlive = Color.FromArgb(53, 64, 36);
        private static readonly Color ColorSage = Color.FromArgb(136, 144, 99);
        private static readonly Color ColorSand = Color.FromArgb(207, 187, 153);
        private static readonly Color ColorSurface = Color.FromArgb(247, 243, 234);
        private static readonly Color ColorLightText = Color.FromArgb(248, 245, 238);

        private readonly IRationService _service;

        private readonly ListBox _lstIngredients = CreateListBox();
        private readonly ComboBox _cmbType = CreateComboBox();
        private readonly TextBox _txtName = CreateTextBox("Название ингредиента");
        private readonly TextBox _txtWeight = CreateTextBox("Вес (г)");
        private readonly TextBox _txtKcal = CreateTextBox("Ккал на 100 г");
        private readonly TextBox _txtColor = CreateTextBox("Цвет (для овоща)");
        private readonly ComboBox _cmbCategory = CreateComboBox();

        private readonly ListBox _lstSalads = CreateListBox();
        private readonly TextBox _txtSaladName = CreateTextBox("Название салата");
        private readonly ListBox _lstSaladIngredients = CreateListBox();
        private readonly ComboBox _cmbSort = CreateComboBox();
        private readonly TextBox _txtMinKcal = CreateTextBox("Мин. ккал");
        private readonly TextBox _txtMaxKcal = CreateTextBox("Макс. ккал");
        private readonly RichTextBox _rtbSummary = new()
        {
            ReadOnly = true,
            Dock = DockStyle.Fill,
            BorderStyle = BorderStyle.None,
            BackColor = ColorSurface,
            ForeColor = ColorOlive
        };

        private sealed class SortOption
        {
            public SortParameter Value { get; }
            public string Label { get; }

            public SortOption(SortParameter value, string label)
            {
                Value = value;
                Label = label;
            }

            public override string ToString() => Label;
        }

        public MainForm(IRationService service)
        {
            _service = service;
            Text = "Конструктор салатов";
            Size = new Size(1160, 720);
            MinimumSize = new Size(960, 640);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = ColorSand;
            ForeColor = ColorOlive;
            DoubleBuffered = true;

            BuildLayout();
            BindControls();
            RefreshLists();
        }

        private void BuildLayout()
        {
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = 52,
                BackColor = ColorOlive,
                Padding = new Padding(20, 0, 20, 0)
            };

            var lblHeader = new Label
            {
                Text = "Конструктор салатов — учёт ингредиентов и калорийности",
                ForeColor = ColorLightText,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            header.Controls.Add(lblHeader);

            var grid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Padding = new Padding(14),
                BackColor = ColorSand
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32));
            grid.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            grid.Controls.Add(BuildIngredientsCard(), 0, 0);
            grid.Controls.Add(BuildSaladsCard(), 1, 0);
            grid.Controls.Add(BuildSummaryCard(), 2, 0);

            Controls.Add(grid);
            Controls.Add(header);
        }

        private Panel BuildIngredientsCard()
        {
            (Panel card, Panel body) = CreateCard("1. Ингредиенты");

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            var btnAdd = CreateButton("Добавить ингредиент", ColorOlive, ColorLightText, (_, _) => OnAddIngredient());
            var btnEdit = CreateButton("Редактировать", ColorSage, ColorLightText, (_, _) => OnEditIngredient());
            var btnDel = CreateButton("Удалить", ColorSage, ColorLightText, (_, _) => OnRemoveIngredient());
            var btnSave = CreateButton("Сохранить", ColorSand, ColorOlive, (_, _) =>
            {
                _service.SaveIngredients();
                _rtbSummary.Text = "Ингредиенты сохранены в файл.";
            });
            var btnLoad = CreateButton("Загрузить", ColorSand, ColorOlive, (_, _) =>
            {
                _service.LoadIngredients();
                RefreshLists();
                _rtbSummary.Text = "Ингредиенты загружены из файла.";
            });

            layout.Controls.Add(_lstIngredients, 0, 0);
            layout.Controls.Add(_cmbType, 0, 1);
            layout.Controls.Add(_txtName, 0, 2);
            layout.Controls.Add(CreateRow(50, 50, _txtWeight, _txtKcal), 0, 3);
            layout.Controls.Add(_txtColor, 0, 4);
            layout.Controls.Add(_cmbCategory, 0, 5);
            layout.Controls.Add(btnAdd, 0, 6);
            layout.Controls.Add(CreateRow(50, 50, btnEdit, btnDel), 0, 7);
            layout.Controls.Add(CreateRow(50, 50, btnSave, btnLoad), 0, 8);

            body.Controls.Add(layout);
            return card;
        }

        private Panel BuildSaladsCard()
        {
            (Panel card, Panel body) = CreateCard("2. Салаты");

            var layout = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 8
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 42));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40));

            var btnCreate = CreateButton("Создать салат", ColorOlive, ColorLightText, (_, _) => OnCreateSalad());
            var btnSample = CreateButton("Готовый салат", ColorSage, ColorLightText, (_, _) =>
            {
                _service.CreateSampleSaladWithBuilder();
                RefreshLists();
            });
            var btnAddToSalad = CreateButton("Добавить в салат", ColorOlive, ColorLightText, (_, _) => OnAddToSalad());
            var btnRemoveFromSalad = CreateButton("Убрать из салата", ColorSage, ColorLightText, (_, _) => OnRemoveFromSalad());
            var btnSort = CreateButton("Сортировать овощи", ColorSage, ColorLightText, (_, _) => OnSortVegetables());
            var btnFind = CreateButton("Найти овощи", ColorOlive, ColorLightText, (_, _) => OnFindVegetables());
            var btnSave = CreateButton("Сохранить", ColorSand, ColorOlive, (_, _) =>
            {
                _service.SaveSalads();
                _rtbSummary.Text = "Салаты сохранены в файл.";
            });
            var btnLoad = CreateButton("Загрузить", ColorSand, ColorOlive, (_, _) =>
            {
                _service.LoadSalads();
                RefreshLists();
                _rtbSummary.Text = "Салаты загружены из файла.";
            });

            var searchRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 1,
                Margin = Padding.Empty
            };
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26));
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26));
            searchRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48));
            searchRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
            _txtMinKcal.Margin = new Padding(0, 5, 6, 3);
            _txtMaxKcal.Margin = new Padding(0, 5, 6, 3);
            btnFind.Margin = new Padding(0, 3, 0, 3);
            searchRow.Controls.Add(_txtMinKcal, 0, 0);
            searchRow.Controls.Add(_txtMaxKcal, 1, 0);
            searchRow.Controls.Add(btnFind, 2, 0);

            layout.Controls.Add(_lstSalads, 0, 0);
            layout.Controls.Add(_txtSaladName, 0, 1);
            layout.Controls.Add(CreateRow(50, 50, btnCreate, btnSample), 0, 2);
            layout.Controls.Add(CreateRow(50, 50, btnAddToSalad, btnRemoveFromSalad), 0, 3);
            layout.Controls.Add(_lstSaladIngredients, 0, 4);
            layout.Controls.Add(CreateRow(54, 46, _cmbSort, btnSort), 0, 5);
            layout.Controls.Add(searchRow, 0, 6);
            layout.Controls.Add(CreateRow(50, 50, btnSave, btnLoad), 0, 7);

            body.Controls.Add(layout);
            return card;
        }

        private Panel BuildSummaryCard()
        {
            (Panel card, Panel body) = CreateCard("3. Калорийность и поиск");
            body.Controls.Add(_rtbSummary);
            return card;
        }

        private static (Panel Card, Panel Body) CreateCard(string title)
        {
            var card = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = ColorSurface,
                Margin = new Padding(8)
            };

            var accent = new Panel
            {
                Dock = DockStyle.Top,
                Height = 5,
                BackColor = ColorSage
            };

            var lblTitle = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 34,
                ForeColor = ColorOlive,
                Padding = new Padding(14, 8, 14, 0),
                TextAlign = ContentAlignment.MiddleLeft
            };

            var body = new Panel
            {
                Dock = DockStyle.Fill,
                Padding = new Padding(14, 6, 14, 14),
                BackColor = ColorSurface
            };

            card.Controls.Add(body);
            card.Controls.Add(lblTitle);
            card.Controls.Add(accent);
            return (card, body);
        }

        private static ListBox CreateListBox() => new()
        {
            Dock = DockStyle.Fill,
            IntegralHeight = false,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            ForeColor = ColorOlive,
            Margin = new Padding(0, 0, 0, 6)
        };

        private static ComboBox CreateComboBox() => new()
        {
            Dock = DockStyle.Fill,
            DropDownStyle = ComboBoxStyle.DropDownList,
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.White,
            ForeColor = ColorOlive,
            Margin = new Padding(0, 4, 0, 4)
        };

        private static TextBox CreateTextBox(string placeholder) => new()
        {
            Dock = DockStyle.Fill,
            PlaceholderText = placeholder,
            BorderStyle = BorderStyle.FixedSingle,
            BackColor = Color.White,
            ForeColor = ColorOlive,
            Margin = new Padding(0, 4, 0, 4)
        };

        private static Button CreateButton(string text, Color backColor, Color foreColor, EventHandler onClick)
        {
            var btn = new Button
            {
                Text = text,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                BackColor = backColor,
                ForeColor = foreColor,
                Cursor = Cursors.Hand,
                Margin = new Padding(0, 3, 0, 3)
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(backColor, 0.12f);
            btn.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(backColor, 0.12f);
            btn.Click += onClick;
            return btn;
        }

        private static TableLayoutPanel CreateRow(float leftPercent, float rightPercent, Control left, Control right)
        {
            var row = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                Margin = Padding.Empty
            };
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, leftPercent));
            row.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, rightPercent));
            row.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

            left.Margin = new Padding(0, 3, 4, 3);
            right.Margin = new Padding(4, 3, 0, 3);

            row.Controls.Add(left, 0, 0);
            row.Controls.Add(right, 1, 0);
            return row;
        }

        private void BindControls()
        {
            _cmbType.Items.AddRange(new object[] { "Овощ", "Прочий" });
            _cmbType.SelectedIndex = 0;

            _cmbCategory.DataSource = Enum.GetValues(typeof(IngredientCategory));
            _cmbSort.Items.AddRange(new object[]
            {
                new SortOption(SortParameter.TotalCalories, "По общей калорийности"),
                new SortOption(SortParameter.CaloriesPer100g, "По калорийности на 100 г"),
                new SortOption(SortParameter.Weight, "По весу")
            });
            _cmbSort.SelectedIndex = 0;

            _lstSalads.SelectedIndexChanged += (_, _) => RefreshSaladDetails();
        }

        private void RefreshLists()
        {
            int ingIndex = _lstIngredients.SelectedIndex;
            _lstIngredients.DataSource = null;
            _lstIngredients.DataSource = _service.Ingredients.ToList();
            if (ingIndex >= 0 && ingIndex < _lstIngredients.Items.Count)
                _lstIngredients.SelectedIndex = ingIndex;

            int saladIndex = _lstSalads.SelectedIndex;
            _lstSalads.DataSource = null;
            _lstSalads.DataSource = _service.Salads.ToList();
            if (saladIndex >= 0 && saladIndex < _lstSalads.Items.Count)
                _lstSalads.SelectedIndex = saladIndex;
            else if (_lstSalads.Items.Count > 0)
                _lstSalads.SelectedIndex = 0;

            RefreshSaladDetails();
        }

        private void RefreshSaladDetails()
        {
            _lstSaladIngredients.Items.Clear();
            if (_lstSalads.SelectedItem is not Salad salad)
            {
                _rtbSummary.Clear();
                return;
            }

            foreach (Ingredient item in salad.Ingredients)
                _lstSaladIngredients.Items.Add(item);

            _rtbSummary.Text =
                $"Салат: {salad.Name}\n" +
                $"Общий вес: {salad.TotalWeight:F1} г\n" +
                $"Общая калорийность: {salad.TotalCalories:F1} ккал";
        }

        private static double? ParseOptionalDouble(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw))
                return null;

            string normalized = raw.Trim().Replace(',', '.');
            if (!double.TryParse(normalized, NumberStyles.Float, CultureInfo.InvariantCulture, out double result))
                throw new FormatException("Некорректный формат числа.");

            return result;
        }

        private void OnAddIngredient()
        {
            try
            {
                double weight = ParseOptionalDouble(_txtWeight.Text) ?? throw new ArgumentException("Укажите вес.");
                double kcal = ParseOptionalDouble(_txtKcal.Text) ?? throw new ArgumentException("Укажите калорийность на 100 г.");

                Ingredient ingredient = _cmbType.SelectedIndex == 0
                    ? new Vegetable(_txtName.Text.Trim(), weight, kcal, _txtColor.Text.Trim())
                    : new OtherIngredient(_txtName.Text.Trim(), weight, kcal, (IngredientCategory)_cmbCategory.SelectedItem!);

                _service.AddIngredient(ingredient);
                RefreshLists();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnEditIngredient()
        {
            try
            {
                _service.EditIngredient(
                    _lstIngredients.SelectedIndex,
                    _txtName.Text,
                    ParseOptionalDouble(_txtWeight.Text),
                    ParseOptionalDouble(_txtKcal.Text),
                    _txtColor.Text,
                    (IngredientCategory)_cmbCategory.SelectedItem!);

                RefreshLists();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnRemoveIngredient()
        {
            try
            {
                _service.RemoveIngredient(_lstIngredients.SelectedIndex);
                RefreshLists();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnCreateSalad()
        {
            try
            {
                _service.CreateSalad(_txtSaladName.Text);
                _txtSaladName.Clear();
                RefreshLists();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка валидации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnAddToSalad()
        {
            try
            {
                _service.AddIngredientToSalad(_lstSalads.SelectedIndex, _lstIngredients.SelectedIndex);
                RefreshSaladDetails();
                RefreshLists();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnRemoveFromSalad()
        {
            try
            {
                _service.RemoveIngredientFromSalad(_lstSalads.SelectedIndex, _lstSaladIngredients.SelectedIndex);
                RefreshSaladDetails();
                RefreshLists();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnSortVegetables()
        {
            try
            {
                if (_cmbSort.SelectedItem is SortOption option)
                {
                    _service.SortSaladVegetables(_lstSalads.SelectedIndex, option.Value);
                    RefreshSaladDetails();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void OnFindVegetables()
        {
            try
            {
                double min = ParseOptionalDouble(_txtMinKcal.Text) ?? 0;
                double max = ParseOptionalDouble(_txtMaxKcal.Text) ?? double.MaxValue;
                List<Vegetable> found = _service.FindVegetablesByCalories(_lstSalads.SelectedIndex, min, max);

                var sb = new StringBuilder();
                sb.AppendLine($"Найденные овощи ({found.Count}):");
                foreach (Vegetable veg in found)
                    sb.AppendLine($"• {veg}");

                _rtbSummary.Text = sb.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}