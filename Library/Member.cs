using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library
{
    class Member
    {
        private int memberID;
        private string name;
        private string address;
        private int phone;

        public int MemberID
        {
            get { return memberID; }
            set { memberID = value; }

        }

        public string Name { get { return name; } set { name = value; } }

        public string Address { get { return address; } set { address = value; } }

        public int Phone { get { return phone; } set { phone = value; } }

        public Member(int memberID, string name, string address, int phone)
        {
            this.MemberID = memberID;
            this.Name = name;
            this.Address = address;
            this.Phone = phone;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Member ID: {memberID}");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Address: {address}");
            Console.WriteLine($"Phone: {phone}");
            Console.WriteLine();
        }
    }
}
