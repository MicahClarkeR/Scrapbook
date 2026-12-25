using System;
using System.Collections.Generic;
using System.Text;

namespace Scrapbook.Core.Mathematics
{
    public abstract class TypeRecord
    {

    }

    public class TypeVector<T>
    {
        public T X { get; set; }

        public TypeVector()
        {
            X = default;
        }

        public TypeVector(T x)
        {
            X = x;
        }
    }
    public class TypeVector<T1, T2>
    {
        public T1 X { get; set; }
        public T2 Y { get; set; }

        public TypeVector()
        {
            X = default;
            Y = default;
        }

        public TypeVector(T1 x, T2 y)
        {
            X = x;
            Y= y;
        }
    }
    public class TypeVector<T1, T2, T3>
    {
        public T1 X { get; set; }
        public T2 Y { get; set; }
        public T3 Z { get; set; }

        public TypeVector()
        {
            X = default;
            Y = default;
            Z = default;
        }

        public TypeVector(T1 x, T2 y, T3 z)
        {
            X = x;
            Y = y;
            Z = z;
        }
    }
}
