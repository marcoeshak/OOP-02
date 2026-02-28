using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using System.Linq;

namespace OOP_02
{
    internal class BankAccount
    {
        //public static int TotalAccounts = 0;
        //public static decimal TotalBalance = 0;
        private int AccountNumber;
        private decimal _balance;
        private string _name;

        public static decimal TotalBalance { get; private set; }
        public static decimal TotalAccounts { get; private set; }
        public BankAccount(int accountNumber, decimal balance, string name, int pin)
        {
            AccountNumber = accountNumber;
            _balance = balance;
            _name = name;
            Pin = pin;
            TotalAccounts++;
            TotalBalance += balance;
        }
        public override string ToString()
        {
            return $"{AccountNumber} : {_name} : {_balance}";
        }

        #region Properties
        #region Read/Write Property

        //public int AccountNum
        //{
        //	get { return AccountNumber; }
        //	set { AccountNumber = value; }
        //}


        #endregion

        #region Read-Only Property 
        //public int AccountNum
        //{
        //	get { return AccountNumber; }
        //}

        #endregion

        #region Write-Only Property
        public int AccountNum
        {
            set { AccountNumber = value; }
        }
        #endregion

        #region Auto-Implemented Property [automatic Property]
        public int test { get; set; }

        #endregion

        #region Property with Private Setter

        //public int? Pin { get; private set; }

        //public void ResetPin()
        //{
        //	Pin = null;
        //}

        #endregion

        #region Computed Property
        //public bool HasBalance
        //{
        //	get { return _balance > 0; }
        //}

        #endregion

        #region Expression-Bodied Property
        public bool HasBalance => _balance > 0;

        #endregion

        #region Init-Only Property

        public int? Pin { get; init; }

        //Invalid because Pin is init-only and can only be set during object initialization
        //public void ResetPin()
        //{
        //	Pin = null;
        //}

        #endregion

        #endregion

        #region Applying Encapsulation Using Getter and Setter Methods

        public decimal GetBalance()
        {
            return _balance;
        }

        public void SetBalance(decimal balance)
        {
            if (balance < 0)
            {
                Console.WriteLine("Balance cannot be negative.");
                return;
            }
            _balance = balance;
        }

        #endregion

        #region Applying Encapsulation Using Properties

        public string Name
        {
            get { return _name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 3)
                {
                    Console.WriteLine("Name cannot be empty or Less than 3 char.");
                    return;
                }
                _name = value;
            }
        }

        #endregion


    }
}
