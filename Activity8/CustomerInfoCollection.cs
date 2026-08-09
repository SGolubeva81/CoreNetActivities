using System;
using System.Collections.Generic;

namespace CSharp.Activity.Collections
{
    public class CustomerInfoCollection
    {
        private List<CustomerInfo> customerList = new List<CustomerInfo>();

        public int Add(CustomerInfo customerInfo) {
            if (customerInfo == null)
            {
                throw new ArgumentNullException();
            }

            if (customerList.Contains(customerInfo)) return -1;

            customerList.Add(customerInfo);

            return customerList.IndexOf(customerInfo);
        }

        public void Insert(int index, CustomerInfo customerInfo) {
            if (customerInfo == null) { 
                throw new ArgumentNullException();
            }

            if ( index < 0)
            {
                throw new ArgumentOutOfRangeException();
            }

            if (!customerList.Contains(customerInfo)) { 
                customerList.Insert(index, customerInfo);
            }
        }

        public void Remove(CustomerInfo customerInfo) {
            if (customerInfo == null)
            {
                throw new ArgumentNullException();
            }

            customerList.Remove(customerInfo);
        }

        public bool Contains(CustomerInfo customerInfo) {
            if (customerInfo == null)
            {
                throw new ArgumentNullException();
            }

            return customerList.Contains(customerInfo);
        }

        public int IndexOf(CustomerInfo customerInfo) {
            if (customerInfo == null)
            {
                throw new ArgumentNullException();
            }

            if (!customerList.Contains(customerInfo)) return -1;

            return customerList.IndexOf(customerInfo);
        }

        public CustomerInfo this[int index] {
            get
            {
                if (index < 0 || index >= customerList.Count)
                {
                    throw new ArgumentOutOfRangeException();
                }

                return customerList[index];
            }
            set
            {
                if (index < 0 || index >= customerList.Count)
                {
                    throw new ArgumentOutOfRangeException();
                }

                if (value == null)
                {
                    throw new ArgumentNullException();
                }

                if (customerList.Contains(value))
                {
                    return;
                }

                customerList[index] = value;
            }
        }

    }
}
