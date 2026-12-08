using System;
public class CircularBuffer<T>
{
    private readonly T []_buffer;
    private int _readIndex;
    private int _writeIndex;
    private int _count;
    public CircularBuffer(int capacity)
    {
        _buffer =new T[capacity];
    }
    public T Read()
    {
        if (_count ==0)
        {
            throw new InvalidOperationException("Буфер порожній.");
        }
        T value = _buffer[_readIndex];
        _readIndex = (_readIndex + 1)% _buffer.Length;
        _count--;
        return value;
    }
    public void Write(T value)
    {
        if (_count == _buffer.Length)
        {
            throw new InvalidOperationException("Буфер заповнений.");
        }
        _buffer[_writeIndex] = value;
        _writeIndex = (_writeIndex + 1)%_buffer.Length;
        _count++;
    }
    public void Overwrite(T value)
    {
        if(_count == _buffer.Length)
        {
            _buffer[_writeIndex]= value;
            _writeIndex = (_writeIndex + 1)% _buffer.Length;
            _readIndex = (_readIndex + 1)% _buffer.Length;
        }
        else
        {
            Write(value);
        }
    }
    public void Clear()
    {
        _readIndex = 0;
        _writeIndex = 0;
        _count = 0;
    }
}