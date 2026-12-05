namespace BTreeDbms
{
    public class BTreeNode
    {
        // Записи вузла, завжди відсортовані за зростанням ключа.
        public List<Record> Records { get; } = new List<Record>();

        // Нащадки вузла. У листка список порожній.
        // Children[0] - ключі менші за K1,
        // Children[i] - ключі між Ki та K(i+1),
        // Children[n] - ключі більші за Kn.
        public List<BTreeNode> Children { get; } = new List<BTreeNode>();

        // Листок - це вузол без нащадків.
        public bool IsLeaf
        {
            get { return Children.Count == 0; }
        }

        public int KeyCount
        {
            get { return Records.Count; }
        }
    }
}
