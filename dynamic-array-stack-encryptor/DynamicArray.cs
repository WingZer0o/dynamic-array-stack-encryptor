namespace DynamicArrayStackEncryptor
{
public class DynamicArray
    {
        private byte[][] _array;
        private int _size;

        public DynamicArray()
        {
            _array = new byte[4][];
            _size = 0;
        }

        public void Add(byte[] value)
        {
            if (_size == _array.Length)
            {
                Resize();
            }
            _array[_size] = value;
            _size++;
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= _size)
            {
                throw new IndexOutOfRangeException("Index out of range");
            }
            for (int i = index; i < _size - 1; i++)
            {
                _array[i] = _array[i + 1];
            }
            _array[_size - 1] = null;
            _size--;
        }

        public byte[] Get(int index)
        {
            if (index < 0 || index >= _size)
            {
                throw new IndexOutOfRangeException("Index out of range");
            }
            return _array[index];
        }

        public int Size()
        {
            return _size;
        }

        private void Resize()
        {
            int newSize = _array.Length * 2;
            byte[][] newArray = new byte[newSize][];
            Array.Copy(_array, newArray, _array.Length);
            _array = newArray;
        }
    }
}