using Microsoft.VisualStudio.TestTools.UnitTesting;
using CSharp.Activity.Collections;
using CSharp.Activity.CoreUtilities;
using System;
using System.IO;

namespace Activity8.Tests
{
    [TestClass]
    public class Activity8Tests
    {
        private CustomerInfo customer1;
        private CustomerInfo customer2;
        private CustomerInfoCollection collection;

        [TestInitialize]
        public void Setup()
        {
            customer1 = new CustomerInfo(
                1,
                "John",
                "Riga",
                "john@gmail.com"
            );

            customer2 = new CustomerInfo(
                2,
                "Anna",
                "Jelgava",
                "anna@gmail.com"
            );

            collection = new CustomerInfoCollection();
        }


        // CustomerInfo tests

        [TestMethod]
        public void CustomerInfo_Constructor_SetsProperties()
        {
            Assert.AreEqual(1, customer1.ID);
            Assert.AreEqual("John", customer1.Name);
            Assert.AreEqual("Riga", customer1.Address);
            Assert.AreEqual("john@gmail.com", customer1.Email);
        }


        // Add tests

        [TestMethod]
        public void Add_Customer_ReturnsCorrectIndex()
        {
            int result = collection.Add(customer1);

            Assert.AreEqual(0, result);
        }

        [TestMethod]
        public void Add_MultipleCustomers_ReturnsCorrectIndexes()
        {
            Assert.AreEqual(0, collection.Add(customer1));
            Assert.AreEqual(1, collection.Add(customer2));
        }

        [TestMethod]
        public void Add_DuplicateCustomer_ReturnsMinusOne()
        {
            collection.Add(customer1);

            int result = collection.Add(customer1);

            Assert.AreEqual(-1, result);
        }

        [TestMethod]
        public void Add_Null_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(
                () => collection.Add(null)
            );
        }


        // Contains tests

        [TestMethod]
        public void Contains_ExistingCustomer_ReturnsTrue()
        {
            collection.Add(customer1);

            Assert.IsTrue(collection.Contains(customer1));
        }

        [TestMethod]
        public void Contains_NonExistingCustomer_ReturnsFalse()
        {
            Assert.IsFalse(collection.Contains(customer1));
        }

        [TestMethod]
        public void Contains_Null_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(
                () => collection.Contains(null)
            );
        }


        // IndexOf tests

        [TestMethod]
        public void IndexOf_ExistingCustomer_ReturnsCorrectIndex()
        {
            collection.Add(customer1);
            collection.Add(customer2);

            Assert.AreEqual(1, collection.IndexOf(customer2));
        }

        [TestMethod]
        public void IndexOf_NonExistingCustomer_ReturnsMinusOne()
        {
            Assert.AreEqual(-1, collection.IndexOf(customer1));
        }

        [TestMethod]
        public void IndexOf_Null_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(
                () => collection.IndexOf(null)
            );
        }


        // Insert tests

        [TestMethod]
        public void Insert_Customer_AtCorrectIndex()
        {
            collection.Add(customer1);
            collection.Add(customer2);

            CustomerInfo customer3 = new CustomerInfo(
                3,
                "Peter",
                "Liepaja",
                "peter@gmail.com"
            );

            collection.Insert(1, customer3);

            Assert.AreSame(customer3, collection[1]);
            Assert.AreSame(customer2, collection[2]);
        }

        [TestMethod]
        public void Insert_DuplicateCustomer_DoesNothing()
        {
            collection.Add(customer1);

            collection.Insert(0, customer1);

            Assert.AreEqual(0, collection.IndexOf(customer1));
        }

        [TestMethod]
        public void Insert_Null_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(
                () => collection.Insert(0, null)
            );
        }

        [TestMethod]
        public void Insert_NegativeIndex_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => collection.Insert(-1, customer1)
            );
        }


        // Remove tests

        [TestMethod]
        public void Remove_ExistingCustomer_RemovesCustomer()
        {
            collection.Add(customer1);

            collection.Remove(customer1);

            Assert.IsFalse(collection.Contains(customer1));
        }

        [TestMethod]
        public void Remove_NonExistingCustomer_DoesNotThrow()
        {
            collection.Remove(customer1);

            Assert.IsFalse(collection.Contains(customer1));
        }

        [TestMethod]
        public void Remove_Null_ThrowsArgumentNullException()
        {
            Assert.ThrowsException<ArgumentNullException>(
                () => collection.Remove(null)
            );
        }


        // Indexer tests

        [TestMethod]
        public void Indexer_Get_ReturnsCorrectCustomer()
        {
            collection.Add(customer1);

            Assert.AreSame(customer1, collection[0]);
        }

        [TestMethod]
        public void Indexer_Get_NegativeIndex_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => collection[-1]
            );
        }

        [TestMethod]
        public void Indexer_Get_IndexTooLarge_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => collection[0]
            );
        }

        [TestMethod]
        public void Indexer_Set_ReplacesCustomer()
        {
            collection.Add(customer1);

            collection[0] = customer2;

            Assert.AreSame(customer2, collection[0]);
        }

        [TestMethod]
        public void Indexer_Set_Null_ThrowsArgumentNullException()
        {
            collection.Add(customer1);

            Assert.ThrowsException<ArgumentNullException>(
                () => collection[0] = null
            );
        }

        [TestMethod]
        public void Indexer_Set_InvalidIndex_ThrowsArgumentOutOfRangeException()
        {
            Assert.ThrowsException<ArgumentOutOfRangeException>(
                () => collection[0] = customer1
            );
        }

        [TestMethod]
        public void Indexer_Set_DuplicateCustomer_DoesNotReplace()
        {
            collection.Add(customer1);
            collection.Add(customer2);

            collection[0] = customer2;

            Assert.AreSame(customer1, collection[0]);
        }


        // FileHandling tests

        [TestMethod]
        public void FileHandling_WriteAndRead_ReturnsCorrectContent()
        {
            string filePath = "test_customer_file.txt";
            string content = "Customer information test";

            FileHandling file = new FileHandling(filePath);

            file.WriteToDisk(content);

            string result = file.ReadFromDisk();

            Assert.AreEqual(content, result);

            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }
        }
    }
}