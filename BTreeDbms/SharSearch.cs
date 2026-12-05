namespace BTreeDbms
{
    public class NodeSearchResult
    {
        // true - ключ знайдено у вузлі.
        public bool Found;

        // Якщо Found = true  - індекс знайденого запису у списку Records (з 0).
        // Якщо Found = false - номер нащадка, в якого треба спускатися далі,
        //                      і водночас позиція, куди вставляти ключ у листку.
        public int Index;

        // Скільки разів шуканий ключ порівнювався з ключами вузла.
        public int Comparisons;
    }

    public static class SharSearch
    {
        public static NodeSearchResult Search(List<Record> records, int key)
        {
            NodeSearchResult result = new NodeSearchResult();
            int n = records.Count;

            // Порожній вузол (буває лише у порожнього дерева) - порівнювати нема з чим.
            if (n == 0)
            {
                result.Found = false;
                result.Index = 0;
                return result;
            }

            // Крок 1: найбільший степінь двійки, що не перевищує n: power = 2^k <= n.
            int power = 1;
            while (power * 2 <= n)
            {
                power = power * 2;
            }

            int i = power;          
            int step;               // поточний крок однорідного пошуку
            bool goRight;           // напрям наступного кроку: true - вправо (K > Ki)

            result.Comparisons++;
            int current = records[i - 1].Key;

            if (key == current)
            {
                result.Found = true;
                result.Index = i - 1;
                return result;
            }

            if (key < current)
            {
                // Крок 2: шукаємо серед K1..K(2^k - 1), кроки 2^(k-1), ..., 1.
                step = power / 2;
                goRight = false;
            }
            else
            {
                // Крок 3: rest = N - 2^k + 1; шукаємо найменше 2^l >= rest, тобто l = ⌈log2(rest)⌉.
                int rest = n - power + 1;
                int powerL = 1;
                while (powerL < rest)
                {
                    powerL = powerL * 2;
                }

                // Переносимо позицію в i = N + 1 - 2^l 
                i = n + 1 - powerL;
                step = powerL / 2;
                goRight = true;
            }

            // Крок 4: однорідний пошук. Крок щоразу ділиться на 2,
            // тому цикл гарантовано завершиться (не більше ніж log2(n) + 1 ітерацій).
            while (step > 0)
            {
                if (goRight)
                {
                    i = i + step;
                }
                else
                {
                    i = i - step;
                }

                step = step / 2;

                result.Comparisons++;
                current = records[i - 1].Key;

                if (key == current)
                {
                    result.Found = true;
                    result.Index = i - 1;
                    return result;
                }

                goRight = key > current;
            }

            // Ключа у вузлі немає. Останнє порівняння показує, де він мав би бути:
            // якщо K > Ki - між Ki та K(i+1), тобто нащадок з індексом i;
            // якщо K < Ki - між K(i-1) та Ki, тобто нащадок з індексом i - 1.
            result.Found = false;
            if (goRight)
            {
                result.Index = i;
            }
            else
            {
                result.Index = i - 1;
            }

            return result;
        }
    }
}
