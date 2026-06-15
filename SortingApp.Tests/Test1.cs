using Microsoft.VisualStudio.TestTools.UnitTesting;
using Sortowanie;

namespace SortingApp.Tests
{
    [TestClass]
    public class Test1
    {
        [TestMethod]
        public void Test_BubbleSort_Works()
        {
            double[] input = { 5.5, 1.1, 4.4 };
            double[] expected = { 1.1, 4.4, 5.5 };

            SortingAlgorithms.BubbleSort(input);

            CollectionAssert.AreEqual(expected, input);
        }

        [TestMethod]
        public void Test_InsertionSort_Works()
        {
            double[] input = { 5.5, 1.1, 4.4 };
            double[] expected = { 1.1, 4.4, 5.5 };

            double[] result = SortingAlgorithms.InsertionSort(input);

            CollectionAssert.AreEqual(expected, result);
        }
    }
}