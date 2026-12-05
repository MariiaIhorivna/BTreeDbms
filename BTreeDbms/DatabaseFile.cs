using System.Text;

namespace BTreeDbms
{
    /// <summary>
    /// Збереження B-дерева у текстовий файл на диску (ПЗП) і завантаження з нього.
    ///
    /// Дерево записується вузол за вузлом (як сторінки пам'яті), у порядку
    /// "спочатку вузол, потім його нащадки зліва направо", тому після
    /// перезапуску програми структура дерева відновлюється точно такою ж.
    ///
    /// Формат файлу:
    ///   BTREE 25 10000            - заголовок: t і кількість записів
    ///   NODE 24 25                - вузол: кількість ключів і кількість нащадків
    ///   123;дані (20 символів)    - записи вузла "ключ;дані"
    ///   ...                       - далі так само записані всі нащадки цього вузла
    /// </summary>
    public static class DatabaseFile
    {
        public static void Save(BTree tree, string path)
        {
            using (StreamWriter writer = new StreamWriter(path, false, Encoding.UTF8))
            {
                writer.WriteLine("BTREE " + BTree.T + " " + tree.Count);
                if (tree.Count > 0)
                {
                    WriteNode(writer, tree.Root);
                }
            }
        }

        private static void WriteNode(StreamWriter writer, BTreeNode node)
        {
            writer.WriteLine("NODE " + node.KeyCount + " " + node.Children.Count);

            foreach (Record record in node.Records)
            {
                // Дані вже мають фіксовану довжину Record.DataLength.
                writer.WriteLine(record.Key + ";" + record.Data);
            }

            foreach (BTreeNode child in node.Children)
            {
                WriteNode(writer, child);
            }
        }

        /// <summary>
        /// Завантажує дерево з файлу. Якщо файлу немає - повертає порожнє дерево.
        /// Якщо файл пошкоджений - кидає виняток (його обробляє форма).
        /// </summary>
        public static BTree Load(string path)
        {
            BTree tree = new BTree();
            if (!File.Exists(path))
            {
                return tree;
            }

            using (StreamReader reader = new StreamReader(path, Encoding.UTF8))
            {
                string header = reader.ReadLine();
                if (header == null)
                {
                    return tree; // порожній файл
                }

                string[] headerParts = header.Split(' ');
                if (headerParts.Length != 3 || headerParts[0] != "BTREE")
                {
                    throw new FormatException("Невірний заголовок файлу бази даних.");
                }

                if (int.Parse(headerParts[1]) != BTree.T)
                {
                    throw new FormatException("Файл створено для іншого параметра t.");
                }

                int count = int.Parse(headerParts[2]);
                if (count == 0)
                {
                    return tree;
                }

                int readCount = 0;
                BTreeNode root = ReadNode(reader, ref readCount);

                if (readCount != count)
                {
                    throw new FormatException("Кількість записів у файлі не збігається із заголовком.");
                }

                tree.SetRoot(root, count);
            }

            return tree;
        }

        private static BTreeNode ReadNode(StreamReader reader, ref int readCount)
        {
            string line = reader.ReadLine();
            if (line == null || !line.StartsWith("NODE "))
            {
                throw new FormatException("Очікувався рядок NODE.");
            }

            string[] parts = line.Split(' ');
            int keyCount = int.Parse(parts[1]);
            int childCount = int.Parse(parts[2]);

            // У нелисткового вузла нащадків має бути рівно на 1 більше, ніж ключів.
            if (keyCount < 1 || keyCount > BTree.MaxKeys || (childCount != 0 && childCount != keyCount + 1))
            {
                throw new FormatException("Невірна кількість ключів або нащадків у вузлі.");
            }

            BTreeNode node = new BTreeNode();

            for (int i = 0; i < keyCount; i++)
            {
                string recordLine = reader.ReadLine();
                if (recordLine == null)
                {
                    throw new FormatException("Файл обірвався посеред вузла.");
                }

                // Ділимо тільки по першому ';' - у даних цей символ теж може трапитись.
                int separator = recordLine.IndexOf(';');
                if (separator < 0)
                {
                    throw new FormatException("Невірний формат запису: " + recordLine);
                }

                int key = int.Parse(recordLine.Substring(0, separator));
                string data = recordLine.Substring(separator + 1);
                node.Records.Add(new Record(key, data));
                readCount++;
            }

            for (int i = 0; i < childCount; i++)
            {
                node.Children.Add(ReadNode(reader, ref readCount));
            }

            return node;
        }
    }
}
