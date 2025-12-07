using System;
using NUnit.Framework;

namespace Lab2
{
    public class ArrayOperations
    {
        public static int FindMinValue(int[] array)
        {
            if (array == null)
                throw new ArgumentException("Массив не может быть null");

            if (array.Length == 0)
                throw new ArgumentException("Массив не может быть пустым");

            int min = array[0];
            for (int i = 1; i < array.Length; i++)
            {
                if (array[i] < min)
                    min = array[i];
            }
            return min;
        }
    }

    [TestFixture]
    public class ArrayOperationsTests
    {
        [Test]
        public void FindMinValue_WithPositiveNumbers_ReturnsSmallest()
        {
            int[] array = { 5, 3, 8, 1, 9 };
            int result = ArrayOperations.FindMinValue(array);
            Assert.AreEqual(1, result);
        }

        [Test]
        public void FindMinValue_WithNegativeNumbers_ReturnsSmallest()
        {
            int[] array = { -5, -3, -8, -1, -9 };
            int result = ArrayOperations.FindMinValue(array);
            Assert.AreEqual(-9, result);
        }

        [Test]
        public void FindMinValue_WithMixedNumbers_ReturnsSmallest()
        {
            int[] array = { -5, 0, 8, -10, 3 };
            int result = ArrayOperations.FindMinValue(array);
            Assert.AreEqual(-10, result);
        }

        [Test]
        public void FindMinValue_WithSingleElement_ReturnsThatElement()
        {
            int[] array = { 42 };
            int result = ArrayOperations.FindMinValue(array);
            Assert.AreEqual(42, result);
        }

        [Test]
        public void FindMinValue_WithEmptyArray_ThrowsException()
        {
            int[] array = { };
            Assert.Throws<ArgumentException>(() => ArrayOperations.FindMinValue(array));
        }

        [Test]
        public void FindMinValue_WithNullArray_ThrowsException()
        {
            int[] array = null;
            Assert.Throws<ArgumentException>(() => ArrayOperations.FindMinValue(array));
        }
    }
}