using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace practicalwork7
{
    internal class Product
    {
        public string Name;
        public string Material;
        public int Series;
        public string Quality;

        public Product(string name, string material, int series, string quality)
        {
            Name = name;
            Material = material;
            Series = series;
            Quality = quality;
        }

        public string ToString()
        {
            return Name + " | Материал: " + Material + " | Серия: " + Series + " | Качество: " + Quality;
        }
    }
}



public class DynamicContainer<T>
{
    private T[] data;
    private int size;
    private int capacity;


    public int Count
    {
        get { return size; }
    }

    public int Capacity
    {
        get { return capacity; }
    }
    public DynamicContainer()
    {
        capacity = 4;
        data = new T[capacity];
        size = 0;
    }

    public DynamicContainer(int initialCapacity)
    {
        if (initialCapacity < 0)
            throw new ArgumentException("Ёмкость не может быть отрицательной");

        capacity = initialCapacity;
        data = new T[capacity];
        size = 0;
    }
    private void MoreCapacity()
    {
        if (size < capacity)
            return;

        int newCapacity;
        if (capacity == 0)
            newCapacity = 4;
        else
            newCapacity = capacity * 2;

        Array.Resize(ref data, newCapacity);
        capacity = newCapacity;
    }
    public void Add(T item)
    {
        MoreCapacity();
        data[size] = item;
        size++;
    }

    public T this[int index]
    {
        get
        {
            if (index < 0 || index >= size)
            {
                throw new ArgumentOutOfRangeException("Ошибка: индекс " + index + " вне диапазона [0, " + (size - 1) + "]");
            }
            return data[index];
        }
        set
        {
            if (index < 0 || index >= size)
            {
                throw new ArgumentOutOfRangeException("Ошибка: индекс " + index + " вне диапазона [0, " + (size - 1) + "]");
            }
            data[index] = value;
        }
    }

    public void RemoveAt(int index)
    {
        if (index < 0 || index >= size)
        {
            throw new ArgumentOutOfRangeException("Ошибка: индекс " + index + " вне диапазона [0, " + (size - 1) + "]");
        }
        for (int i = index; i < size - 1; i++)
        {
            data[i] = data[i + 1];
        }

        data[size - 1] = default(T);
        size--;
    }

    public void Insert(int index, T item)
    {
        if (index < 0 || index > size)
        {
            throw new ArgumentOutOfRangeException("Ошибка: индекс " + index + " вне диапазона [0, " + size + "]");
        }

        MoreCapacity();

        for (int i = size; i > index; i--)
        {
            data[i] = data[i - 1];
        }

        data[index] = item;
        size++;
    }

    public void All()
    {
        Console.WriteLine("\n--- Содержимое контейнера (" + size + " шт.) ---");
        for (int i = 0; i < size; i++)
        {
            Console.WriteLine("  [" + i + "] " + data[i]);
        }
        Console.WriteLine("----------------------------------------");
    }
}
