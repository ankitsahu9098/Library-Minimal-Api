using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryApi.Core.Dtos
{
    public sealed class MemberDto(int Id, string Name, string MemberType)
    { 
        public int Id { get;  } = Id;
        public string Name { get; } = Name;
        public string MemberType { get;}= MemberType;

    }
}
