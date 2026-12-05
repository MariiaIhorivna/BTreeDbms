namespace BTreeDbms
{
    public class TreeSearchResult
    {
        // Знайдений запис або null, якщо ключа немає.
        public Record Record;

        // Вузол, у якому знайдено запис (null, якщо не знайдено).
        public BTreeNode Node;

        // Загальна кількість порівнянь ключів (сума по всіх переглянутих вузлах).
        public int Comparisons;

        // Шлях від кореня до вузла, на якому пошук завершився (для підсвічування в інтерфейсі).
        public List<BTreeNode> Path = new List<BTreeNode>();
    }

    public class BTree
    {
        public const int T = 25;

        public const int MaxKeys = 2 * T - 1;

        public const int MinKeys = T - 1;

        public BTreeNode Root { get; private set; }

        // Кількість записів у дереві.
        public int Count { get; private set; }

        public BTree()
        {
            Root = new BTreeNode();
            Count = 0;
        }

        // Видаляє всі записи.
        public void Clear()
        {
            Root = new BTreeNode();
            Count = 0;
        }

        // Використовується при завантаженні дерева з файлу.
        public void SetRoot(BTreeNode root, int count)
        {
            Root = root;
            Count = count;
        }

        // ===================== ПОШУК =====================

        /// <summary>
        /// Пошук запису за ключем.
        /// Якщо ключ є у вузлі - знайдено. Інакше визначаємо інтервал і спускаємось
        /// до відповідного нащадка. Повторюємо, поки не дійдемо до листка.
        /// </summary>
        public TreeSearchResult Search(int key)
        {
            TreeSearchResult result = new TreeSearchResult();
            BTreeNode current = Root;

            // Критерій зупинки: знайшли ключ або пройшли листок (current стає null).
            while (current != null)
            {
                result.Path.Add(current);

                NodeSearchResult inNode = SharSearch.Search(current.Records, key);
                result.Comparisons += inNode.Comparisons;

                if (inNode.Found)
                {
                    result.Record = current.Records[inNode.Index];
                    result.Node = current;
                    return result;
                }

                if (current.IsLeaf)
                {
                    current = null; // дійшли до листка - ключа в дереві немає
                }
                else
                {
                    current = current.Children[inNode.Index];
                }
            }

            return result;
        }

        // ===================== ДОДАВАННЯ =====================

        /// <summary>
        /// Додавання запису. Повертає false, якщо такий ключ уже існує (ключі унікальні).
        /// </summary>
        public bool Insert(Record record)
        {
            // Додаємо ключ до дерева нащадків кореня R.
            bool inserted = InsertIntoSubtree(Root, record);
            if (!inserted)
            {
                return false;
            }

            if (Root.KeyCount > MaxKeys)
            {
                BTreeNode newRoot = new BTreeNode();
                newRoot.Children.Add(Root);
                SplitChild(newRoot, 0);
                Root = newRoot;
            }

            Count++;
            return true;
        }

        private bool InsertIntoSubtree(BTreeNode x, Record record)
        {
            NodeSearchResult inNode = SharSearch.Search(x.Records, record.Key);

            if (inNode.Found)
            {
                return false; // такий ключ уже є
            }

            if (x.IsLeaf)
            {
                // Index - це позиція, де ключ має стояти, щоб порядок не порушився.
                x.Records.Insert(inNode.Index, record);
                return true;
            }

            int childIndex = inNode.Index;
            BTreeNode y = x.Children[childIndex];

            bool inserted = InsertIntoSubtree(y, record);


            if (inserted && y.KeyCount > MaxKeys)
            {
                SplitChild(x, childIndex);
            }

            return inserted;
        }

        /// <summary>
        /// Розщеплення повного нащадка y = parent.Children[childIndex] на два вузли.
        /// y1 (це сам y) отримує перші t-1 ключів і перші t нащадків,
        /// y2 (новий вузол) - решту ключів і решту нащадків,
        /// медіанний ключ піднімається у батька між y1 та y2.
        /// </summary>
        private void SplitChild(BTreeNode parent, int childIndex)
        {
            BTreeNode y = parent.Children[childIndex];
            BTreeNode y2 = new BTreeNode();
            bool yIsLeaf = y.IsLeaf;

            int medianIndex = T - 1; // перші t-1 ключів (індекси 0..t-2) лишаються в y1
            Record median = y.Records[medianIndex];

            // Ключі після медіани переходять у y2.
            for (int j = medianIndex + 1; j < y.KeyCount; j++)
            {
                y2.Records.Add(y.Records[j]);
            }
            y.Records.RemoveRange(medianIndex, y.KeyCount - medianIndex);

            // Нащадки з індексу t і далі переходять у y2 (у y1 лишаються перші t).
            if (!yIsLeaf)
            {
                for (int j = T; j < y.Children.Count; j++)
                {
                    y2.Children.Add(y.Children[j]);
                }
                y.Children.RemoveRange(T, y.Children.Count - T);
            }

            // Медіана йде в батька, а посилання на y замінюється посиланнями на y1 і y2.
            parent.Records.Insert(childIndex, median);
            parent.Children.Insert(childIndex + 1, y2);
        }

        // ===================== РЕДАГУВАННЯ =====================

        /// <summary>
        /// Редагування: знаходимо запис за ключем і замінюємо його дані.
        /// Ключ не змінюється, тому структура дерева залишається такою ж.
        /// </summary>
        public TreeSearchResult Edit(int key, string newData)
        {
            TreeSearchResult result = Search(key);
            if (result.Record != null)
            {
                result.Record.SetData(newData);
            }
            return result;
        }

        // ===================== ВИДАЛЕННЯ =====================

        /// <summary>
        /// Видалення запису за ключем. Повертає false, якщо ключа немає.
        /// </summary>
        public bool Delete(int key)
        {
            if (Count == 0)
            {
                return false;
            }

            bool deleted = DeleteFromSubtree(Root, key);

            // Після злиття корінь може залишитись без ключів.
            // Тоді його єдиний нащадок стає новим коренем (висота дерева зменшується на 1).
            if (Root.KeyCount == 0 && !Root.IsLeaf)
            {
                Root = Root.Children[0];
            }

            if (deleted)
            {
                Count--;
            }

            return deleted;
        }

        /// <summary>
        /// Видаляє ключ з дерева нащадків вузла x.
        /// Перед спуском у нащадка гарантуємо, що в ньому щонайменше t ключів,
        /// тому видалення виконується за один спадний прохід.
        /// </summary>
        private bool DeleteFromSubtree(BTreeNode x, int key)
        {
            NodeSearchResult inNode = SharSearch.Search(x.Records, key);

            if (inNode.Found)
            {
                int i = inNode.Index;

                // Випадок 1: ключ у листку - просто видаляємо його.
                if (x.IsLeaf)
                {
                    x.Records.RemoveAt(i);
                    return true;
                }

                BTreeNode y = x.Children[i];     // нащадок, що передує ключу k
                BTreeNode z = x.Children[i + 1]; // нащадок, що слідує за ключем k

                // Випадок 2а: у y не менше t ключів - замінюємо k попередником k'
                // (найбільшим ключем піддерева y) і рекурсивно видаляємо k' з y.
                if (y.KeyCount >= T)
                {
                    Record predecessor = GetMaxRecord(y);
                    x.Records[i] = predecessor;
                    return DeleteFromSubtree(y, predecessor.Key);
                }

                // Випадок 2б: у z не менше t ключів - замінюємо k наступником k'
                // (найменшим ключем піддерева z) і рекурсивно видаляємо k' з z.
                if (z.KeyCount >= T)
                {
                    Record successor = GetMinRecord(z);
                    x.Records[i] = successor;
                    return DeleteFromSubtree(z, successor.Key);
                }

                // Випадок 2в: у y і z по t-1 ключів - вносимо k і всі ключі z в y
                // (y отримує 2t-1 ключів), z видаляємо, потім рекурсивно видаляємо k з y.
                MergeChildren(x, i);
                return DeleteFromSubtree(y, key);
            }

            // Ключа у вузлі немає.
            if (x.IsLeaf)
            {
                return false; // дійшли до листка - ключа в дереві немає
            }

            // Випадок 3: x.c[i] - корінь піддерева, яке має містити ключ.
            int childIndex = inNode.Index;
            BTreeNode child = x.Children[childIndex];

            if (child.KeyCount < T) // тобто в нащадку лише t-1 ключів
            {
                BTreeNode leftSibling = null;
                BTreeNode rightSibling = null;

                if (childIndex > 0)
                {
                    leftSibling = x.Children[childIndex - 1];
                }
                if (childIndex < x.Children.Count - 1)
                {
                    rightSibling = x.Children[childIndex + 1];
                }

                if (leftSibling != null && leftSibling.KeyCount >= T)
                {
                    // Випадок 3а (лівий сусід має щонайменше t ключів).
                    BorrowFromLeft(x, childIndex);
                }
                else if (rightSibling != null && rightSibling.KeyCount >= T)
                {
                    // Випадок 3а (правий сусід має щонайменше t ключів).
                    BorrowFromRight(x, childIndex);
                }
                else if (rightSibling != null)
                {
                    // Випадок 3б: зливаємо нащадка з правим сусідом,
                    // ключ-роздільник з x опускається вниз і стає медіаною.
                    MergeChildren(x, childIndex);
                }
                else
                {
                    // Випадок 3б: правого сусіда немає - зливаємо з лівим.
                    MergeChildren(x, childIndex - 1);
                    child = leftSibling;
                }
            }

            return DeleteFromSubtree(child, key);
        }

        /// <summary>
        /// Випадок 3а з лівим сусідом: ключ-роздільник з x переходить на початок child,
        /// на його місце стає крайній (найбільший) ключ лівого сусіда,
        /// крайній правий нащадок сусіда переходить у child.
        /// </summary>
        private void BorrowFromLeft(BTreeNode x, int childIndex)
        {
            BTreeNode child = x.Children[childIndex];
            BTreeNode left = x.Children[childIndex - 1];
            int lastKey = left.KeyCount - 1;

            child.Records.Insert(0, x.Records[childIndex - 1]);
            x.Records[childIndex - 1] = left.Records[lastKey];
            left.Records.RemoveAt(lastKey);

            if (!left.IsLeaf)
            {
                int lastChild = left.Children.Count - 1;
                child.Children.Insert(0, left.Children[lastChild]);
                left.Children.RemoveAt(lastChild);
            }
        }

        /// <summary>
        /// Випадок 3а з правим сусідом: ключ-роздільник з x переходить у кінець child,
        /// на його місце стає крайній (найменший) ключ правого сусіда,
        /// крайній лівий нащадок сусіда переходить у child.
        /// </summary>
        private void BorrowFromRight(BTreeNode x, int childIndex)
        {
            BTreeNode child = x.Children[childIndex];
            BTreeNode right = x.Children[childIndex + 1];

            child.Records.Add(x.Records[childIndex]);
            x.Records[childIndex] = right.Records[0];
            right.Records.RemoveAt(0);

            if (!right.IsLeaf)
            {
                child.Children.Add(right.Children[0]);
                right.Children.RemoveAt(0);
            }
        }

        /// <summary>
        /// Злиття: left = x.Children[index], right = x.Children[index + 1].
        /// У left переносимо ключ-роздільник x.Records[index], усі ключі та нащадків right.
        /// З x видаляються роздільник і посилання на right.
        /// </summary>
        private void MergeChildren(BTreeNode x, int index)
        {
            BTreeNode left = x.Children[index];
            BTreeNode right = x.Children[index + 1];

            left.Records.Add(x.Records[index]);
            left.Records.AddRange(right.Records);
            left.Children.AddRange(right.Children);

            x.Records.RemoveAt(index);
            x.Children.RemoveAt(index + 1);
        }

        // Найбільший запис піддерева: ідемо по крайніх правих нащадках до листка.
        private Record GetMaxRecord(BTreeNode node)
        {
            BTreeNode current = node;
            while (!current.IsLeaf)
            {
                current = current.Children[current.Children.Count - 1];
            }
            return current.Records[current.KeyCount - 1];
        }

        // Найменший запис піддерева: ідемо по крайніх лівих нащадках до листка.
        private Record GetMinRecord(BTreeNode node)
        {
            BTreeNode current = node;
            while (!current.IsLeaf)
            {
                current = current.Children[0];
            }
            return current.Records[0];
        }

        // ===================== ДОПОМІЖНІ МЕТОДИ =====================

        // Висота дерева = кількість ребер від кореня до листка (у порожнього дерева 0).
        public int GetHeight()
        {
            if (Count == 0)
            {
                return 0;
            }

            int height = 0;
            BTreeNode current = Root;
            while (!current.IsLeaf)
            {
                current = current.Children[0];
                height++;
            }
            return height;
        }

        // Загальна кількість вузлів дерева.
        public int GetNodeCount()
        {
            if (Count == 0)
            {
                return 0;
            }
            return CountNodes(Root);
        }

        private int CountNodes(BTreeNode node)
        {
            int count = 1;
            foreach (BTreeNode child in node.Children)
            {
                count += CountNodes(child);
            }
            return count;
        }

        // Усі записи у порядку зростання ключів (обхід дерева зліва направо).
        public List<Record> GetAllRecords()
        {
            List<Record> list = new List<Record>();
            if (Count > 0)
            {
                CollectRecords(Root, list);
            }
            return list;
        }

        private void CollectRecords(BTreeNode node, List<Record> list)
        {
            for (int i = 0; i < node.KeyCount; i++)
            {
                if (!node.IsLeaf)
                {
                    CollectRecords(node.Children[i], list);
                }
                list.Add(node.Records[i]);
            }

            if (!node.IsLeaf)
            {
                CollectRecords(node.Children[node.KeyCount], list);
            }
        }
    }
}
