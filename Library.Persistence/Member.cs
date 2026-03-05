using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Persistence
{
    public sealed class Member
    {
        public int Id { get; set; }
        public required string Name { get; set; }
        public required String MemberType { get; set; }
    }
}
