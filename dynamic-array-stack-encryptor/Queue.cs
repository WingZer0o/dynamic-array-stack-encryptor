namespace DynamicArrayStackEncryptor
{
    public class Queue
    {
        private DynamicArray _dynammicArray;

        public Queue(byte[] aesKey)
        {
            _dynammicArray = new DynamicArray();
        }

        public void Enqueue(byte[] value)
        {
            _dynammicArray.Add(value);
        }

        public byte[] Dequeue()
        {
            if (_dynammicArray.Size() == 0)
            {
                throw new InvalidOperationException("Queue is empty");
            }
            byte[] value = _dynammicArray.Get(0);
            _dynammicArray.RemoveAt(0);
            return value;
        }
    }
}