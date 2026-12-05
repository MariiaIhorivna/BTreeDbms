namespace BTreeDbms
{
    public class Record
    {
        // Фіксована довжина рядка даних (за умовою достатньо одного рядка фіксованої довжини).
        public const int DataLength = 20;

        public int Key { get; }

        // Дані завжди зберігаються рівно DataLength символів (доповнені пробілами справа).
        public string Data { get; private set; }

        public Record(int key, string data)
        {
            Key = key;
            Data = MakeFixedLength(data);
        }

        // Зміна даних запису (використовується під час редагування).
        public void SetData(string newData)
        {
            Data = MakeFixedLength(newData);
        }

        // Дані без пробілів у кінці - для показу користувачу.
        public string GetDataText()
        {
            return Data.TrimEnd();
        }

        // Обрізає задовгий рядок або доповнює короткий пробілами до DataLength символів.
        public static string MakeFixedLength(string text)
        {
            if (text == null)
            {
                text = "";
            }

            if (text.Length > DataLength)
            {
                text = text.Substring(0, DataLength);
            }

            return text.PadRight(DataLength);
        }

        public override string ToString()
        {
            return Key + ": " + GetDataText();
        }
    }
}
