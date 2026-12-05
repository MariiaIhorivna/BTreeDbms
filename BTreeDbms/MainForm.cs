using System.Text;

namespace BTreeDbms
{
    /// <summary>
    /// Головне вікно СУБД: введення запису, операції пошуку / додавання /
    /// редагування / видалення, відображення структури B-дерева,
    /// заповнення випадковими записами і тест із 25 пошуків.
    /// </summary>
    public partial class MainForm : Form
    {
        // Ключі випадкових записів беруться з діапазону [1; MaxRandomKey].
        private const int MaxRandomKey = 99999;

        // Скільки пошуків виконується в тесті для таблиці 3.1.
        private const int TestSearchCount = 25;

        // Літери для генерації випадкових даних.
        private const string Letters = "абвгдеєжзиіїйклмнопрстуфхцчшщюя";

        private BTree tree = new BTree();
        private readonly Random random = new Random();

        // Файл бази даних лежить поруч з .exe (у папці bin\Debug\net8.0-windows).
        private readonly string dataFilePath = Path.Combine(AppContext.BaseDirectory, "btree_database.txt");

        // Відповідність "вузол B-дерева -> елемент TreeView" (щоб підсвітити шлях пошуку).
        private readonly Dictionary<BTreeNode, TreeNode> nodeMap = new Dictionary<BTreeNode, TreeNode>();

        // Елементи TreeView, підсвічені під час останнього пошуку.
        private readonly List<TreeNode> highlighted = new List<TreeNode>();

        // Середнє значення з останнього тесту (для копіювання таблиці).
        private double lastAverage = 0;

        public MainForm()
        {
            InitializeComponent();
        }

        // ===================== ЗАПУСК =====================

        private void MainForm_Load(object sender, EventArgs e)
        {
            // Під час запуску читаємо базу з диска (якщо файлу ще немає - база порожня).
            try
            {
                tree = DatabaseFile.Load(dataFilePath);
                AddLog("Базу завантажено з файлу: " + tree.Count + " записів.");
            }
            catch (Exception ex)
            {
                tree = new BTree();
                MessageBox.Show("Не вдалося прочитати файл бази даних:\n" + ex.Message +
                                "\nБуде створено порожню базу.", "Помилка",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            RefreshTreeView();
            UpdateStatus();
        }

        // ===================== ОПЕРАЦІЇ ІЗ ЗАПИСОМ =====================

        private void btnSearch_Click(object sender, EventArgs e)
        {
            int key;
            if (!TryReadKey(out key))
            {
                return;
            }

            TreeSearchResult result = tree.Search(key);

            if (result.Record != null)
            {
                txtData.Text = result.Record.GetDataText();
                ShowResult("Запис знайдено.\n" +
                           "Ключ: " + key + "\n" +
                           "Дані: " + result.Record.GetDataText() + "\n" +
                           "Число порівнянь: " + result.Comparisons + "\n" +
                           "Переглянуто вузлів: " + result.Path.Count);
                AddLog("Пошук " + key + ": знайдено, порівнянь = " + result.Comparisons +
                       ", вузлів = " + result.Path.Count);
            }
            else
            {
                ShowResult("Запис з ключем " + key + " не знайдено.\n" +
                           "Число порівнянь: " + result.Comparisons + "\n" +
                           "Переглянуто вузлів: " + result.Path.Count);
                AddLog("Пошук " + key + ": не знайдено, порівнянь = " + result.Comparisons);
            }

            HighlightSearchPath(result);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            int key;
            string data;
            if (!TryReadKey(out key) || !TryReadData(out data))
            {
                return;
            }

            bool added = tree.Insert(new Record(key, data));
            if (!added)
            {
                ShowResult("Запис з ключем " + key + " уже існує.\nКлючі мають бути унікальними.");
                AddLog("Додавання " + key + ": відмовлено, ключ уже існує");
                return;
            }

            SaveDatabase();
            RefreshTreeView();
            UpdateStatus();

            ShowResult("Запис додано.\nКлюч: " + key + "\nДані: " + data +
                       "\nВисота дерева: " + tree.GetHeight());
            AddLog("Додано запис " + key + " (" + data + ")");

            // Показуємо, у який вузол потрапив новий запис.
            HighlightSearchPath(tree.Search(key));
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int key;
            string data;
            if (!TryReadKey(out key) || !TryReadData(out data))
            {
                return;
            }

            TreeSearchResult result = tree.Edit(key, data);
            if (result.Record == null)
            {
                ShowResult("Запис з ключем " + key + " не знайдено, редагувати нічого.");
                AddLog("Редагування " + key + ": ключ не знайдено");
                return;
            }

            SaveDatabase();
            RefreshTreeView();

            ShowResult("Запис змінено.\nКлюч: " + key + "\nНові дані: " + data +
                       "\nЧисло порівнянь при пошуку: " + result.Comparisons);
            AddLog("Відредаговано запис " + key + " -> " + data);

            HighlightSearchPath(tree.Search(key));
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int key;
            if (!TryReadKey(out key))
            {
                return;
            }

            DialogResult answer = MessageBox.Show("Видалити запис з ключем " + key + "?",
                "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            bool deleted = tree.Delete(key);
            if (!deleted)
            {
                ShowResult("Запис з ключем " + key + " не знайдено.");
                AddLog("Видалення " + key + ": ключ не знайдено");
                return;
            }

            SaveDatabase();
            RefreshTreeView();
            UpdateStatus();

            txtData.Text = "";
            ShowResult("Запис з ключем " + key + " видалено.\nЗаписів у базі: " + tree.Count +
                       "\nВисота дерева: " + tree.GetHeight());
            AddLog("Видалено запис " + key);
        }

        // ===================== РОБОТА З УСІЄЮ БАЗОЮ =====================

        private void btnFillRandom_Click(object sender, EventArgs e)
        {
            int count = (int)numCount.Value;

            if (tree.Count > 0)
            {
                DialogResult answer = MessageBox.Show("Поточну базу буде очищено і заповнено " + count +
                    " випадковими записами. Продовжити?", "Підтвердження",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (answer != DialogResult.Yes)
                {
                    return;
                }
            }

            Cursor = Cursors.WaitCursor;
            tree.Clear();

            // Insert поверне false, якщо такий ключ уже є, тому крутимо цикл,
            // поки не наберемо потрібну кількість. Обмеження кількості спроб
            // гарантує, що цикл не стане нескінченним.
            int attempts = 0;
            int maxAttempts = count * 100;
            while (tree.Count < count && attempts < maxAttempts)
            {
                int key = random.Next(1, MaxRandomKey + 1);
                tree.Insert(new Record(key, GenerateRandomData()));
                attempts++;
            }

            SaveDatabase();
            RefreshTreeView();
            UpdateStatus();
            Cursor = Cursors.Default;

            ShowResult("Базу заповнено: " + tree.Count + " записів.\n" +
                       "Висота дерева: " + tree.GetHeight() + "\n" +
                       "Вузлів: " + tree.GetNodeCount());
            AddLog("Базу заповнено випадковими записами: " + tree.Count);
        }

        private void btnTest_Click(object sender, EventArgs e)
        {
            if (tree.Count == 0)
            {
                MessageBox.Show("База порожня. Спочатку заповніть її записами.", "Тест",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            List<Record> all = tree.GetAllRecords();
            int testCount = Math.Min(TestSearchCount, all.Count);

            // Вибираємо testCount РІЗНИХ випадкових записів:
            // на кожному кроці i міняємо all[i] з випадковим елементом справа від нього.
            for (int i = 0; i < testCount; i++)
            {
                int j = random.Next(i, all.Count);
                Record temp = all[i];
                all[i] = all[j];
                all[j] = temp;
            }

            gridTest.Rows.Clear();
            int totalComparisons = 0;

            for (int i = 0; i < testCount; i++)
            {
                TreeSearchResult result = tree.Search(all[i].Key);
                totalComparisons += result.Comparisons;
                gridTest.Rows.Add(i + 1, all[i].Key, result.Comparisons, result.Path.Count);
            }

            lastAverage = (double)totalComparisons / testCount;
            lblAverage.Text = "Середнє число порівнянь: " + lastAverage.ToString("F2") +
                              "   (записів: " + tree.Count + ", висота дерева: " + tree.GetHeight() + ")";

            AddLog("Тест із " + testCount + " пошуків: середнє число порівнянь = " + lastAverage.ToString("F2"));
            tabMain.SelectedTab = tabTest;
        }

        private void btnCopyTable_Click(object sender, EventArgs e)
        {
            if (gridTest.Rows.Count == 0)
            {
                MessageBox.Show("Таблиця порожня. Спочатку виконайте тест.", "Копіювання",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // Колонки розділені табуляцією - так таблицю зручно вставити у Word чи Excel.
            StringBuilder text = new StringBuilder();
            text.AppendLine("Номер спроби пошуку\tЧисло порівнянь");
            foreach (DataGridViewRow row in gridTest.Rows)
            {
                text.AppendLine(row.Cells[0].Value + "\t" + row.Cells[2].Value);
            }
            text.AppendLine("Середнє\t" + lastAverage.ToString("F2"));

            Clipboard.SetText(text.ToString());
            MessageBox.Show("Таблицю скопійовано в буфер обміну.", "Копіювання",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            DialogResult answer = MessageBox.Show("Видалити всі записи з бази?", "Підтвердження",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (answer != DialogResult.Yes)
            {
                return;
            }

            tree.Clear();
            SaveDatabase();
            RefreshTreeView();
            UpdateStatus();
            ShowResult("Базу очищено.");
            AddLog("Базу очищено");
        }

        private void btnExpandAll_Click(object sender, EventArgs e)
        {
            treeView.BeginUpdate();
            treeView.ExpandAll();
            treeView.EndUpdate();
        }

        private void btnCollapseAll_Click(object sender, EventArgs e)
        {
            treeView.CollapseAll();
        }

        // ===================== ВІДОБРАЖЕННЯ ДЕРЕВА =====================

        /// <summary>
        /// Повністю перебудовує TreeView за поточним B-деревом.
        /// </summary>
        private void RefreshTreeView()
        {
            treeView.BeginUpdate();
            treeView.Nodes.Clear();
            nodeMap.Clear();
            highlighted.Clear();

            if (tree.Count == 0)
            {
                treeView.Nodes.Add("(дерево порожнє)");
            }
            else
            {
                TreeNode rootItem = CreateTreeItem(tree.Root, 0, "Корінь");
                treeView.Nodes.Add(rootItem);
                rootItem.Expand();
            }

            treeView.EndUpdate();
        }

        /// <summary>
        /// Створює елемент TreeView для вузла B-дерева (рекурсивно - разом з нащадками).
        /// Вузол показано як упорядкований список, у якому чергуються
        /// посилання на нащадків і ключі: C1, K1, C2, K2, ..., Kn, C(n+1).
        /// </summary>
        private TreeNode CreateTreeItem(BTreeNode node, int level, string title)
        {
            string text = title + " | рівень " + level + " | ключів: " + node.KeyCount +
                          " | від " + node.Records[0].Key + " до " + node.Records[node.KeyCount - 1].Key;
            if (node.IsLeaf)
            {
                text += " | листок";
            }

            TreeNode item = new TreeNode(text);
            item.Tag = node;
            nodeMap[node] = item;

            for (int i = 0; i < node.KeyCount; i++)
            {
                if (!node.IsLeaf)
                {
                    item.Nodes.Add(CreateTreeItem(node.Children[i], level + 1, "Нащадок C" + (i + 1)));
                }

                Record record = node.Records[i];
                TreeNode keyItem = new TreeNode("K" + (i + 1) + " = " + record.Key + "   (" + record.GetDataText() + ")");
                keyItem.Tag = record;
                keyItem.ForeColor = Color.DarkBlue;
                item.Nodes.Add(keyItem);
            }

            if (!node.IsLeaf)
            {
                item.Nodes.Add(CreateTreeItem(node.Children[node.KeyCount], level + 1, "Нащадок C" + (node.KeyCount + 1)));
            }

            return item;
        }

        /// <summary>
        /// Підсвічує шлях пошуку: переглянуті вузли - жовтим, знайдений ключ - зеленим.
        /// </summary>
        private void HighlightSearchPath(TreeSearchResult result)
        {
            // Знімаємо підсвічування попереднього пошуку.
            foreach (TreeNode old in highlighted)
            {
                old.BackColor = Color.Empty;
            }
            highlighted.Clear();

            treeView.BeginUpdate();
            treeView.CollapseAll();

            TreeNode lastItem = null;
            foreach (BTreeNode node in result.Path)
            {
                TreeNode item;
                if (nodeMap.TryGetValue(node, out item))
                {
                    item.BackColor = Color.Khaki;
                    item.Expand();
                    highlighted.Add(item);
                    lastItem = item;
                }
            }

            // Якщо запис знайдено - шукаємо серед дочірніх елементів рядок з цим ключем.
            if (result.Record != null && lastItem != null)
            {
                foreach (TreeNode child in lastItem.Nodes)
                {
                    if (child.Tag == result.Record)
                    {
                        child.BackColor = Color.LightGreen;
                        highlighted.Add(child);
                        lastItem = child;
                        break;
                    }
                }
            }

            treeView.EndUpdate();

            if (lastItem != null)
            {
                treeView.SelectedNode = lastItem;
                lastItem.EnsureVisible();
            }

            tabMain.SelectedTab = tabTree;
        }

        // ===================== ДОПОМІЖНІ МЕТОДИ =====================

        // Зчитує ключ з поля вводу. Повертає false, якщо введено не ціле число.
        private bool TryReadKey(out int key)
        {
            if (!int.TryParse(txtKey.Text.Trim(), out key))
            {
                MessageBox.Show("Ключ має бути цілим числом (від " + int.MinValue + " до " + int.MaxValue + ").",
                                "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtKey.Focus();
                return false;
            }
            return true;
        }

        // Зчитує дані з поля вводу. Порожні дані не допускаються.
        private bool TryReadData(out string data)
        {
            data = txtData.Text.Trim();
            if (data.Length == 0)
            {
                MessageBox.Show("Введіть дані запису (до " + Record.DataLength + " символів).",
                                "Помилка вводу", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtData.Focus();
                return false;
            }
            return true;
        }

        // Записує всю базу у файл на диску після кожної зміни.
        private void SaveDatabase()
        {
            try
            {
                DatabaseFile.Save(tree, dataFilePath);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося зберегти базу у файл:\n" + ex.Message, "Помилка",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Випадковий рядок з літер довжиною від 5 до 12 символів.
        private string GenerateRandomData()
        {
            int length = random.Next(5, 13);
            StringBuilder text = new StringBuilder();
            for (int i = 0; i < length; i++)
            {
                text.Append(Letters[random.Next(Letters.Length)]);
            }
            return text.ToString();
        }

        private void UpdateStatus()
        {
            lblStatus.Text = "Записів: " + tree.Count +
                             "   |   Висота: " + tree.GetHeight() +
                             "   |   Вузлів: " + tree.GetNodeCount() +
                             "   |   t = " + BTree.T + " (у вузлі " + BTree.MinKeys + "…" + BTree.MaxKeys + " ключів)" +
                             "   |   Файл: " + dataFilePath;
        }

        private void ShowResult(string text)
        {
            lblResult.Text = text;
        }

        private void AddLog(string text)
        {
            lstLog.Items.Insert(0, DateTime.Now.ToString("HH:mm:ss") + "   " + text);
        }
    }
}
