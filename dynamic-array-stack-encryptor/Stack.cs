using System.Reflection;
using CasDotnetSdk.PasswordHashers;
using CasDotnetSdk.Symmetric;

namespace DynamicArrayStackEncryptor
{
    public class Stack
    {
        private DynamicArray _dynamicArray;
        private DynamicArray _nonces;
        private AESWrapper _aesWrapper;
        private byte[] _aesKey;

        public Stack(byte[] aesKey)
        {
            _dynamicArray = new DynamicArray();
            _nonces = new DynamicArray();
            _aesWrapper = new AESWrapper();
            _aesKey = aesKey;
        }

        public void Push(byte[] value)
        {
            byte[] nonce = _aesWrapper.GenerateAESNonce();
            byte[] encryptedValue = _aesWrapper.Aes256Encrypt(nonce, _aesKey, value);
            _dynamicArray.Add(encryptedValue);
            _nonces.Add(nonce);
        }

        public byte[] Pop()
        {
            if (_dynamicArray.Size() == 0)
            {
                throw new InvalidOperationException("Stack is empty");
            }
            byte[] encryptedValue = _dynamicArray.Get(_dynamicArray.Size() - 1);
            byte[] nonce = _nonces.Get(_nonces.Size() - 1);
            _dynamicArray.RemoveAt(_dynamicArray.Size() - 1);
            _nonces.RemoveAt(_nonces.Size() - 1);
            byte[] value = _aesWrapper.Aes256Decrypt(nonce, _aesKey, encryptedValue);
            return value;
        }

        public int Size()
        {
            return _dynamicArray.Size();
        }
    }
}