using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using System.Threading.Tasks;


namespace OOP_02
{
    internal class ToDoList
    {
        private string[] _tasks;
        private int _count = 0;

        public ToDoList(int capacity)
        {
            _tasks = new string[capacity];
        }
        public int Count => _count;
        public string? this[int index]
        {
            get
            {
                if (index >= 0 && index < _tasks.Length)
                    return _tasks[index]; // Return the task at the specified index if it's within bounds
                return null; // Return null if the index is out of bounds
            }
            set
            {
                if (index >= 0 && index < _tasks.Length)
                {
                    if (_tasks[index] == null) // If the task is being added for the first time, increment the count
                        _count++;
                    _tasks[index] = value!; // then set the task
                }
            }
        }
    }
}
