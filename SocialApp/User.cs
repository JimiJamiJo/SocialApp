using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace SocialApp
{
    public class User
    {
        public string Username { get; private set; }
       public List<string> Friends { get; private set; }


        public User(string Username) 
        { 
            this.Username = Username;
            this.Friends = new List<string>();
        }

        public User() 
        {
            this.Username = "unknown";
            this.Friends = new List<string>();
        }

        public bool AddFriend(string Username)
        {
            foreach(string name in Friends)
            {
                if (name == Username)
                {
                    Console.WriteLine("The username: " + Username + " isnt sucsessfuly added!");
                    return false;
                }
            }

            Console.WriteLine("Your new friend: " + Username + " is sucsessfuly added!");
            return true;
        }

        public bool RemoveFriend(string Username)
        {
            foreach (string name in Friends)
            {
                if(name == Username)
                {
                    Friends.Remove(name);
                    Console.WriteLine("The friend " + Username + " is sucsessfuly removed!");
                    return true;
                }
            }

            Console.WriteLine("The friend " + Username + " isnt sucsessfuly removed!");
            return false;
        }

        public void printFriends()
        {
            Console.WriteLine(Friends.ToList());
        }


        public Dictionary<string, List<string>> GetFriendsOfFriends(Dictionary<string, User> network)
        {
            Dictionary<string, List<string>> dic = new Dictionary<string, List<string>>();

            foreach (string name in Friends)
            {
                if (network.ContainsKey(name))
                {
                    dic.Add(name, network[name].Friends);
                }
            }

            return dic;
        }
    }
}
