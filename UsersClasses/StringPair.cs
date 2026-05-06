using System;

namespace PK16.UsersClasses
{
    public class StringPair
    {
        private string _emailAdress { get; set; }
        private string _name { get; set; }

        public string EmailAdress
        {
            get { return _emailAdress; }
            set
            {
                _emailAdress = String.IsNullOrWhiteSpace(value) ?
                    throw new ArgumentNullException(nameof(_emailAdress)) :
                    value;
            }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                _name = String.IsNullOrWhiteSpace(value) ?
                    throw new ArgumentNullException(nameof(_name)) :
                    value;
            }
        }

        public StringPair(string emailAdress, string name)
        {
            EmailAdress = emailAdress;

            Name = name;
        }
    }
}
