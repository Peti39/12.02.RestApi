using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _12._02.RestApi
{
	public class Person
	{
		public int id { get; set; }
		public string name { get; set; }
		public string email { get; set; }
		public string password { get; set; }
		public bool admin { get; set; }
	}
}
